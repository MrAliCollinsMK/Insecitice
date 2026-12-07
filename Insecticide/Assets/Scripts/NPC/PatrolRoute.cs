using UnityEngine;

[DisallowMultipleComponent]
public sealed class PatrolRoute : MonoBehaviour
{
    [SerializeField] private Transform[] waypoints;

    public int Count => waypoints?.Length ?? 0;

    public Transform GetWaypoint(int index) => waypoints[index];

    private void OnDrawGizmosSelected() => DrawRoute();

    internal void DrawRoute()
    {
        Gizmos.color = new Color(0.35f, 1f, 0.65f);
        Transform first = null;
        Transform previous = null;

        for (int i = 0; i < Count; i++)
        {
            Transform waypoint = waypoints[i];
            if (waypoint == null)
                continue;

            if (first == null)
                first = waypoint;

            Gizmos.DrawWireSphere(waypoint.position, 0.3f);
            if (previous != null)
                Gizmos.DrawLine(previous.position, waypoint.position);

            previous = waypoint;
        }

        if (previous != first)
            Gizmos.DrawLine(previous.position, first.position);
    }
}
