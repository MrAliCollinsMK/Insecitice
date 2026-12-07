using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Badd;

public class WaspEnemy : Baddie
{
    private enum State { Patrol, Alert, BeamWindup, BeamFiring, Recover, Dead }
    [SerializeField] private State state = State.Patrol;

    [HideInInspector] public bool isMoving;
    [HideInInspector] public bool isFiring;

    [Header("Refs (keep existing inspector wiring)")]
    public Rigidbody projectile;              // still here for inspector compatibility / legacy
    public Transform target;
    public Transform[] waypoints;
    public Transform eyes;

    [Header("Movement / Patrol")]
    public float speed = 10f;
    public float waypointPause = 1.5f;

    [Header("Stats")]
    public int health = 5;

    [Header("Ranges")]
    public float aggroRange = 65f;
    public float disengageRange = 80f;

    // Legacy: kept to avoid inspector churn, but NOT USED in Option A behaviour
    public float shieldDistance = 120f;

    [Header("Beam Timing")]
    public float preAimTime = 1.2f;
    public float lockAimTime = 0.45f;
    public float beamFireTime = 1.4f;
    public float postBeamRecover = 0.4f;

    [Header("Quick Retaliation (rifle hit)")]
    public bool quickRetaliateOnRifleHit = true;
    public float quickPreAimTime = 0.6f;
    public float quickLockAimTime = 0.7f;
    public float quickBeamFireTime = 1.75f;
    public float quickRecover = 1.0f;

    [Header("Line of Sight (Terrain only)")]
    [Tooltip("If true, the wasp will refuse to fire when Terrain blocks line of sight to Honeybee.")]
    public bool blockFiringIfTerrainBlocksLOS = true;

    [Tooltip("How much to offset ray origin upward when eyes is null.")]
    public float losOriginUpOffset = 1.0f;

    [Tooltip("How much to offset the target point upward (aim height).")]
    public float losTargetUpOffset = 1.0f;

    [Header("FX / UI")]
    public GameObject exclamation;
    public GameObject zzz;
    public GameObject scraps;

    public GameObject shield;
    public bool isShieldActive;

    public GameObject crosshairObj;
    public LineRenderer waspLaser;
    public Collider timedWaspCollider;

    public GameObject myCanvas;
    public Image healthRing;

    [Header("Legacy fields kept to avoid inspector churn (unused now)")]
    public WaspEnemyDetector detector;

    [Header("Landing (optional / legacy)")]
    public float airborneY = 18.73f;
    public float landedY = 14.74f;
    public bool isOnLand;

    // internals
    private bool isalive = true;
    private int waypointIndex = 0;
    private float fillAmountRemover;
    private Animation anim;
    private AudioSource msource;
    private Coroutine activeRoutine;

    // aim point locked during beam
    private Vector3 lockedAimPoint;

    public override void SetHealthToOne() => health = 1;

    void Start()
    {
        // audio
        msource = GetComponent<AudioSource>();
        if(msource == null) msource = gameObject.AddComponent<AudioSource>();
        msource.spatialBlend = 1f;

        anim = GetComponent<Animation>();

        // keep your old behaviour
        health *= 2;

        // cache target
        if(target == null)
        {
            var hb = GameObject.FindObjectOfType<NewHoneybeeMovement>();
            if(hb != null) target = hb.transform;
            else
            {
                var p = GameObject.FindGameObjectWithTag("Player");
                if(p != null) target = p.transform;
            }
        }

        // UI setup
        if(healthRing != null)
            fillAmountRemover = (healthRing.fillAmount / Mathf.Max(1, health));
        else
            fillAmountRemover = 0.25f;

        SafeSetActive(myCanvas, false);
        SafeSetActive(crosshairObj, false);

        SetBeamActive(false);
        SetTimedCollider(false);
        SetShield(false);              // default off

        if(exclamation != null) exclamation.SetActive(false);
        if(zzz != null) zzz.SetActive(false);

        // If something auto-plays "landing" by default, force a stable idle/hover immediately.
        PlayFirstAvailable("hover", "Hover", "idle", "Idle");

        EnterState(State.Patrol);
    }

    void Update()
    {
        if(!isalive || amdead || state == State.Dead) return;
        if(target == null) return;

        // Swimming check: wasp should not beam while swimming (matches old behaviour)
        if(NewHoneybeeMovement.isSwimming && state != State.Patrol)
        {
            EnterState(State.Patrol);
            return;
        }

        if(health <= 0)
        {
            Death();
            return;
        }

        float dist = Vector3.Distance(transform.position, target.position);
        bool inAggro = dist <= aggroRange;
        bool beyondDisengage = dist > disengageRange;

        switch(state)
        {
            case State.Patrol:
                if(inAggro) EnterState(State.Alert);
                break;

            case State.Alert:
                if(beyondDisengage)
                {
                    EnterState(State.Patrol);
                }
                else if(dist <= aggroRange)
                {
                    EnterState(State.BeamWindup);
                }
                break;

            case State.BeamWindup:
            case State.BeamFiring:
            case State.Recover:
                // handled by coroutine
                break;
        }
    }

    // ---------- State handling ----------

    private void EnterState(State newState)
    {
        if(state == newState) return;
        state = newState;

        // stop only our own routine (never StopAllCoroutines)
        if(activeRoutine != null)
        {
            StopCoroutine(activeRoutine);
            activeRoutine = null;
        }

        switch(state)
        {
            case State.Patrol:
                isMoving = true;
                isFiring = false;

                // Option A: shield OFF outside windup
                SetShield(false);

                SafeSetActive(myCanvas, false);
                SafeSetActive(crosshairObj, false);
                SetBeamActive(false);
                SetTimedCollider(false);

                PlayFirstAvailable("hover", "Hover", "idle", "Idle");

                activeRoutine = StartCoroutine(PatrolRoutine());
                break;

            case State.Alert:
                isMoving = false;
                isFiring = false;

                // Option A: shield OFF in alert (punishable if you can reach it)
                SetShield(false);

                SafeSetActive(myCanvas, true);
                SafeSetActive(crosshairObj, false);
                SetBeamActive(false);
                SetTimedCollider(false);

                // stay hovering/idle
                if(anim != null)
                {
                    if(!IsAnyPlaying("hover", "Hover", "idle", "Idle"))
                        CrossFadeFirstAvailable(0.2f, "hover", "Hover", "idle", "Idle");
                }
                break;

            case State.BeamWindup:
                isMoving = false;
                isFiring = true;

                SafeSetActive(myCanvas, true);

                // Option A: shield ON during windup only
                SetShield(true);

                activeRoutine = StartCoroutine(BeamRoutine(preAimTime, lockAimTime, beamFireTime, postBeamRecover));
                break;

            case State.Recover:
                // handled in routine
                break;
        }
    }

    private IEnumerator PatrolRoutine()
    {
        while(isalive && !amdead && health > 0 && state == State.Patrol)
        {
            if(waypoints == null || waypoints.Length == 0)
            {
                // No waypoints? Just hover/idle (prevents "freeze" visuals)
                PlayFirstAvailable("hover", "Hover", "idle", "Idle");
                yield return null;
                continue;
            }

            if(waypointIndex >= waypoints.Length) waypointIndex = 0;
            Transform wp = waypoints[waypointIndex];
            waypointIndex++;

            if(wp == null)
            {
                yield return null;
                continue;
            }

            // face waypoint (keep y stable)
            Vector3 look = wp.position;
            look.y = transform.position.y;
            transform.LookAt(look);

            // move toward waypoint
            while(isalive && !amdead && state == State.Patrol && Vector3.Distance(transform.position, wp.position) > 0.05f)
            {
                transform.position = Vector3.MoveTowards(transform.position, wp.position, speed * Time.deltaTime);
                yield return null;
            }

            yield return new WaitForSeconds(waypointPause);
        }
    }

    private IEnumerator BeamRoutine(float preAim, float lockAim, float fireDuration, float postDelay)
    {
        if(target == null)
        {
            SetShield(false);
            EnterState(State.Patrol);
            yield break;
        }

        // Track HB for preAim seconds (crosshair follows)
        if(crosshairObj != null) crosshairObj.SetActive(true);

        // start attack animation (if present)
        CrossFadeFirstAvailable(0.5f, "attack", "Attack");

        float t = 0f;
        while(t < preAim)
        {
            if(!isalive || amdead || health <= 0) yield break;

            float dist = Vector3.Distance(transform.position, target.position);
            if(dist > disengageRange || NewHoneybeeMovement.isSwimming)
            {
                SafeSetActive(crosshairObj, false);
                SetBeamActive(false);
                SetTimedCollider(false);
                SetShield(false);
                EnterState(State.Patrol);
                yield break;
            }

            // Terrain LOS gate: refuse to commit to firing if terrain blocks
            if(blockFiringIfTerrainBlocksLOS && IsTerrainBlockingShot())
            {
                SafeSetActive(crosshairObj, false);
                SetBeamActive(false);
                SetTimedCollider(false);
                SetShield(false);
                EnterState(State.Alert); // stay aggro, just don't shoot through terrain
                yield break;
            }

            transform.LookAt(target);

            if(crosshairObj != null)
                crosshairObj.transform.position = target.position;

            t += Time.deltaTime;
            yield return null;
        }

        // Lock the aim point (player can dodge out)
        lockedAimPoint = (crosshairObj != null) ? crosshairObj.transform.position : target.position;

        // keep attack pose a touch, then short lock delay
        CrossFadeFirstAvailable(0.8f, "attack", "Attack");

        yield return new WaitForSeconds(lockAim);

        // Terrain LOS gate right before firing too
        if(blockFiringIfTerrainBlocksLOS && IsTerrainBlockingShot())
        {
            SafeSetActive(crosshairObj, false);
            SetBeamActive(false);
            SetTimedCollider(false);
            SetShield(false);
            EnterState(State.Alert);
            yield break;
        }

        // If the attack clip ends before beam, fade to hover/idle so it doesn't "dead-pose"
        CrossFadeFirstAvailable(0.15f, "hover", "Hover", "idle", "Idle");

#if !UNITY_EDITOR
        if (msource != null)
        {
            msource.clip = CommonSoundLoader.instance.rifleFire;
            msource.Play();
        }
#endif

        state = State.BeamFiring;

        // Option A: shield OFF during firing = punish window
        SetShield(false);

        // beam on
        SetBeamActive(true);
        if(waspLaser != null)
        {
            if(waspLaser.GetComponent<LaserMoving>() != null)
            {
                LaserMoving m = waspLaser.gameObject.AddComponent<LaserMoving>();
                m.uvAnimationRate = new Vector2(-5, 0);
            }
            waspLaser.SetPosition(0, waspLaser.transform.position);
            waspLaser.SetPosition(1, lockedAimPoint);
        }

        SetTimedCollider(true);

        yield return new WaitForSeconds(fireDuration);

        // beam off
        SetTimedCollider(false);
        SetBeamActive(false);

        SafeSetActive(crosshairObj, false);

        CrossFadeFirstAvailable(0.5f, "hover", "Hover", "idle", "Idle");

        state = State.Recover;
        isFiring = false;

        yield return new WaitForSeconds(postDelay);

        // Option A: shield stays OFF after firing (still punishable)
        SetShield(false);

        float distAfter = Vector3.Distance(transform.position, target.position);
        if(distAfter <= aggroRange && !NewHoneybeeMovement.isSwimming)
            EnterState(State.Alert);
        else
            EnterState(State.Patrol);
    }

    // ---------- Damage / retaliation ----------

    private void TakeDamage(int amount, bool retaliateQuickBeam)
    {
        if(!isalive || amdead) return;

        // Shield blocks damage (Option A: only during windup)
        if(isShieldActive) return;

        SafeSetActive(myCanvas, true);

        var look = (myCanvas != null) ? myCanvas.GetComponent<CanvasLookAt>() : null;
        if(look != null && healthRing != null)
            look.StartCoroutine("RemoveHealth", (healthRing.fillAmount - fillAmountRemover));

#if !UNITY_EDITOR
        if (msource != null)
        {
            msource.clip = CommonSoundLoader.instance.honeybeehurt;
            msource.Play();
        }
#endif

        health -= amount;

        if(health <= 0)
        {
            Death();
            return;
        }

        if(retaliateQuickBeam && !NewHoneybeeMovement.isSwimming)
        {
            // interrupt into quick beam
            if(activeRoutine != null) { StopCoroutine(activeRoutine); activeRoutine = null; }
            state = State.BeamWindup;
            isFiring = true;

            // Option A: shield ON during quick windup too
            SetShield(true);

            activeRoutine = StartCoroutine(BeamRoutine(quickPreAimTime, quickLockAimTime, quickBeamFireTime, quickRecover));
        }
        else
        {
            if(state == State.Patrol) EnterState(State.Alert);
        }
    }

    public void HitBySolarBeam()
    {
        if(amdead) return;
        TakeDamage(health, retaliateQuickBeam: false); // legacy: insta-kill
    }

    public void HitByTripmine()
    {
        if(amdead) return;
        TakeDamage(health, retaliateQuickBeam: false); // legacy: insta-kill
    }

    public void HitByRifle()
    {
        if(amdead) return;
        TakeDamage(health, retaliateQuickBeam: quickRetaliateOnRifleHit);
    }

    void OnTriggerEnter(Collider sp)
    {
        if(!isalive || amdead) return;

        if(sp.CompareTag("Attack") || sp.CompareTag("Tesla"))
        {
            if(!isShieldActive && DamageVFXSingleton.instance != null)
            {
                Collider myCol = GetComponent<Collider>();
                Vector3 hitPoint = myCol != null ? myCol.ClosestPoint(sp.transform.position) : sp.ClosestPoint(transform.position);
                DamageVFXSingleton.instance.PlayDamageFXOnEnemyAtPointOfHit(hitPoint);
            }

            var hb = sp.GetComponent<Honeybomb>();
            if(hb != null) hb.ManualDestroy();
            var chb = sp.GetComponent<ChargedHoneybomb>();
            if(chb != null) chb.ManualDestroy();

            TakeDamage(1, retaliateQuickBeam: false);
        }
    }

    // ---------- Death ----------

    void Death()
    {
        if(!isalive) return;

        base.amdead = true;
        isalive = false;
        state = State.Dead;

        if(activeRoutine != null)
        {
            StopCoroutine(activeRoutine);
            activeRoutine = null;
        }

        StartCoroutine(FinishDeath());
    }

    private IEnumerator FinishDeath()
    {
        SetTimedCollider(false);
        SetBeamActive(false);
        SetShield(false);
        SafeSetActive(crosshairObj, false);

        if(eyes != null) Destroy(eyes.gameObject);

        if(anim != null)
        {
            if(anim["death2"] != null) anim["death2"].wrapMode = WrapMode.Once;
            if(anim["death1"] != null) anim["death1"].wrapMode = WrapMode.Once;

            if(isOnLand && anim.GetClip("death2") != null)
                anim.Play("death2");
            else if(anim.GetClip("death1") != null)
                anim.Play("death1");
        }

        yield return new WaitForEndOfFrame();

        var look = (myCanvas != null) ? myCanvas.GetComponent<CanvasLookAt>() : null;
        if(look != null)
        {
            look.healthRing.fillAmount = 0;
            look.StartCoroutine("Disable");
        }

#if !UNITY_EDITOR
        if (msource != null)
        {
            msource.clip = CommonSoundLoader.instance.insectdead1;
            msource.Play();
        }
#endif

        var rb = GetComponent<Rigidbody>();
        if(rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.constraints = RigidbodyConstraints.None;
        }
    }

    // ---------- LOS (Terrain only) ----------

    private bool IsTerrainBlockingShot()
    {
        if(target == null) return true;

        Vector3 origin = (eyes != null) ? eyes.position : (transform.position + Vector3.up * losOriginUpOffset);
        Vector3 dest = target.position + Vector3.up * losTargetUpOffset;

        Vector3 dir = dest - origin;
        float dist = dir.magnitude;
        if(dist < 0.001f) return false;

        dir /= dist;

        // Raycast everything, but only reject if the first hit is terrain.
        if(Physics.Raycast(origin, dir, out RaycastHit hit, dist, ~0, QueryTriggerInteraction.Ignore))
        {
            if(hit.collider == null) return false;

            if(hit.collider.GetComponent<TerrainCollider>() != null) return true;
            if(hit.collider.GetComponentInParent<Terrain>() != null) return true;
        }

        return false;
    }

    // ---------- Animation helpers (prevents "landing freeze") ----------

    private void PlayFirstAvailable(params string[] clipNames)
    {
        if(anim == null) return;
        for(int i = 0; i < clipNames.Length; i++)
        {
            if(anim.GetClip(clipNames[i]) != null)
            {
                anim.Play(clipNames[i]);
                return;
            }
        }
    }

    private void CrossFadeFirstAvailable(float fadeLength, params string[] clipNames)
    {
        if(anim == null) return;
        for(int i = 0; i < clipNames.Length; i++)
        {
            if(anim.GetClip(clipNames[i]) != null)
            {
                anim.CrossFade(clipNames[i], fadeLength);
                return;
            }
        }
    }

    private bool IsAnyPlaying(params string[] clipNames)
    {
        if(anim == null) return false;
        for(int i = 0; i < clipNames.Length; i++)
        {
            if(anim.IsPlaying(clipNames[i])) return true;
        }
        return false;
    }

    // ---------- Helpers ----------

    private void SetBeamActive(bool on)
    {
        if(waspLaser != null) waspLaser.enabled = on;
    }

    private void SetTimedCollider(bool on)
    {
        if(timedWaspCollider != null) timedWaspCollider.enabled = on;
    }

    private void SetShield(bool on)
    {
        if(shield != null) shield.SetActive(on);
        isShieldActive = on && shield != null;
    }

    private static void SafeSetActive(GameObject go, bool on)
    {
        if(go != null) go.SetActive(on);
    }
}
