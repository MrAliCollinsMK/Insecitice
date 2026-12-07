using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class NpcVision : MonoBehaviour
{
    public enum FactionId
    {
        Red,
        Blue
    }

    private static readonly HashSet<NpcVision> ActiveUnits = new HashSet<NpcVision>();

    [SerializeField] private FactionId faction;
    [SerializeField, Min(0f)] private float detectionRange = 16f;
    [SerializeField, Range(1f, 360f)] private float fieldOfView = 100f;
    [SerializeField] private float eyeHeightOffset = 0.25f;
    [SerializeField] private LayerMask occlusionLayers = Physics.DefaultRaycastLayers;

    public FactionId Faction => faction;

    private Vector3 EyePosition => transform.position + Vector3.up * eyeHeightOffset;
    private Vector3 Heading => Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;

    private void OnEnable() => ActiveUnits.Add(this);

    private void OnDisable() => ActiveUnits.Remove(this);

    public bool CanSeeOpponent()
    {
        if (!isActiveAndEnabled || detectionRange <= 0f)
            return false;

        Vector3 origin = EyePosition;
        Vector3 heading = Heading;
        float minimumDot = Mathf.Cos(fieldOfView * 0.5f * Mathf.Deg2Rad);
        float rangeSquared = detectionRange * detectionRange;

        foreach (NpcVision unit in ActiveUnits)
        {
            if (unit.faction == faction || unit.gameObject.scene != gameObject.scene)
                continue;

            Vector3 target = unit.EyePosition;
            Vector3 offset = target - origin;
            offset.y = 0f;
            if (offset.sqrMagnitude > rangeSquared ||
                (offset.sqrMagnitude > 0f && Vector3.Dot(heading, offset.normalized) < minimumDot))
                continue;

            if (!Physics.Linecast(origin, target, occlusionLayers, QueryTriggerInteraction.Ignore))
                return true;
        }

        return false;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = EyePosition;
        Vector3 heading = Heading;
        Gizmos.color = new Color(0.75f, 0.75f, 0.75f, 0.65f);
        DrawArc(origin, heading, 0f, 360f);

        Gizmos.color = faction == FactionId.Red ? new Color(1f, 0.35f, 0.35f) : Color.cyan;
        float halfAngle = fieldOfView * 0.5f;
        DrawArc(origin, heading, -halfAngle, halfAngle);
        Gizmos.DrawRay(origin, Quaternion.Euler(0f, -halfAngle, 0f) * heading * detectionRange);
        Gizmos.DrawRay(origin, Quaternion.Euler(0f, halfAngle, 0f) * heading * detectionRange);
    }

    private void DrawArc(Vector3 origin, Vector3 heading, float startAngle, float endAngle)
    {
        const int segments = 32;
        Vector3 previous = origin + Quaternion.Euler(0f, startAngle, 0f) * heading * detectionRange;
        for (int i = 1; i <= segments; i++)
        {
            float angle = Mathf.Lerp(startAngle, endAngle, (float)i / segments);
            Vector3 next = origin + Quaternion.Euler(0f, angle, 0f) * heading * detectionRange;
            Gizmos.DrawLine(previous, next);
            previous = next;
        }
    }
}
