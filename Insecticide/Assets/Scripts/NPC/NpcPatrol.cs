using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(NpcVision), typeof(MeshRenderer))]
public sealed class NpcPatrol : MonoBehaviour
{
    private static readonly int MaterialColor = Shader.PropertyToID("_Color");

    [SerializeField] private PatrolRoute route;
    [SerializeField, Min(0f)] private float movementSpeed = 3f;
    [SerializeField] private Color detectedColor = new Color(1f, 0.82f, 0.12f);

    private NpcVision vision;
    private MeshRenderer unitRenderer;
    private MaterialPropertyBlock originalProperties;
    private MaterialPropertyBlock alertProperties;
    private int waypointIndex;

    public bool IsAlert { get; private set; }

    private void Awake()
    {
        vision = GetComponent<NpcVision>();
        unitRenderer = GetComponent<MeshRenderer>();
        originalProperties = new MaterialPropertyBlock();
        alertProperties = new MaterialPropertyBlock();
    }

    private void OnDisable() => SetAlert(false);

    private void Update()
    {
        SetAlert(vision.CanSeeOpponent());
        if (!IsAlert)
            MoveAlongRoute(Time.deltaTime);
    }

    private void MoveAlongRoute(float deltaTime)
    {
        if (route == null || route.Count == 0)
            return;

        Vector3 position = transform.position;
        waypointIndex %= route.Count;
        for (int i = 0; i < route.Count; i++)
        {
            Transform waypoint = route.GetWaypoint(waypointIndex);
            if (waypoint != null)
            {
                Vector3 destination = new Vector3(waypoint.position.x, position.y, waypoint.position.z);
                Vector3 heading = destination - position;
                if (heading.sqrMagnitude > 0.0001f)
                {
                    transform.SetPositionAndRotation(
                        Vector3.MoveTowards(position, destination, movementSpeed * deltaTime),
                        Quaternion.LookRotation(heading));
                    return;
                }
            }

            waypointIndex = (waypointIndex + 1) % route.Count;
        }
    }

    private void SetAlert(bool alert)
    {
        if (alert == IsAlert)
            return;

        IsAlert = alert;
        if (alert)
        {
            unitRenderer.GetPropertyBlock(originalProperties);
            unitRenderer.GetPropertyBlock(alertProperties);
            alertProperties.SetColor(MaterialColor, detectedColor);
            unitRenderer.SetPropertyBlock(alertProperties);
        }
        else
        {
            unitRenderer.SetPropertyBlock(originalProperties.isEmpty ? null : originalProperties);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (route != null)
            route.DrawRoute();
    }
}
