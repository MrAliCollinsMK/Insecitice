using UnityEngine;
using UnityEngine.AI;

namespace Insecticide.Rts
{
    [DisallowMultipleComponent, RequireComponent(typeof(NavMeshAgent))]
    public sealed class RtsGroundMovement : MonoBehaviour
    {
        [Header("Ground Orders")]
        [Tooltip("Maximum distance to search for walkable ground near an order point.")]
        [Min(0.05f), SerializeField] private float destinationSnapDistance = 2f;

        [Tooltip("Allow the NavMeshAgent to turn the unit as it follows a path.")]
        [SerializeField] private bool rotateWithMovement = true;

        private readonly NavMeshPath candidatePath = new NavMeshPath();
        private NavMeshAgent agent;
        private RtsHealth health;

        public Vector3? Destination { get; private set; }

        private bool AgentIsReady => agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            health = GetComponent<RtsHealth>();
        }

        private void OnEnable()
        {
            agent.updateRotation = rotateWithMovement;
            if (health != null)
                health.Died.AddListener(Stop);
        }

        private void OnDisable()
        {
            if (health != null)
                health.Died.RemoveListener(Stop);
            Stop();
        }

        private void Update()
        {
            if (!Destination.HasValue)
                return;

            if (!AgentIsReady)
            {
                Destination = null;
                return;
            }

            if (!agent.pathPending && (!agent.hasPath || agent.pathStatus != NavMeshPathStatus.PathComplete ||
                agent.remainingDistance <= agent.stoppingDistance && agent.velocity.sqrMagnitude < 0.01f))
                Stop();
        }

        // Validate before replacing the current path so a rejected order leaves movement intact.
        public bool TryMoveTo(Vector3 worldPosition)
        {
            if (!isActiveAndEnabled || !AgentIsReady || (health != null && health.IsDead))
                return false;

            var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
            if (!NavMesh.SamplePosition(worldPosition, out NavMeshHit target, destinationSnapDistance, filter))
                return false;

            if (!agent.CalculatePath(target.position, candidatePath) || candidatePath.status != NavMeshPathStatus.PathComplete)
                return false;

            if (!agent.SetPath(candidatePath))
            {
                Stop();
                return false;
            }

            agent.isStopped = false;
            Destination = target.position;
            return true;
        }

        public void Stop()
        {
            Destination = null;
            if (!AgentIsReady)
                return;

            agent.isStopped = true;
            agent.ResetPath();
        }
    }
}
