using GunBattleArena.Player;
using UnityEngine;
using UnityEngine.AI;

namespace GunBattleArena.Duel
{
    /// <summary>
    /// Stage D4: the enemy hunts. It heads for where it last saw the target, stops at a
    /// fighting distance while it can see it, and searches elsewhere when the trail is cold.
    /// It moves through the same PlayerMovement as the player.
    /// </summary>
    [RequireComponent(typeof(PlayerMovement), typeof(PracticeShooter))]
    public sealed class EnemyBrain : MonoBehaviour
    {
        private const float RepathInterval = 0.2f;

        [SerializeField] private Transform target;

        [SerializeField, Tooltip("What blocks the view. Wood blocks sight but not bullets.")]
        private LayerMask sightBlockers;

        [SerializeField, Min(1f), Tooltip("Stops this close to a visible target, in metres.")]
        private float fightingDistance = 10f;

        [SerializeField, Tooltip("Half width and half depth of the area to search.")]
        private Vector2 searchArea = new Vector2(18f, 11f);

        private readonly Vector3[] corners = new Vector3[32];
        private PlayerMovement movement;
        private PracticeShooter shooter;
        private NavMeshPath path;
        private Vector3 goal;
        private int cornerCount;
        private int nextCorner;
        private float repathTimeLeft;

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            shooter = GetComponent<PracticeShooter>();
            path = new NavMeshPath();
        }

        // Runs at the start of every round. Spawn points are known to both sides.
        private void OnEnable()
        {
            goal = target.position;
            cornerCount = 0;
            repathTimeLeft = 0f;
        }

        private void OnDisable()
        {
            movement.SetMoveDirection(Vector3.zero);
        }

        private void Update()
        {
            bool visible = CanSeeTarget();
            if (visible)
            {
                goal = target.position;
            }

            repathTimeLeft -= Time.deltaTime;
            if (repathTimeLeft <= 0f)
            {
                repathTimeLeft = RepathInterval;
                Repath();
            }

            bool closeEnough = visible &&
                FlatDistance(transform.position, target.position) <= fightingDistance;
            Vector3 direction = closeEnough ? Vector3.zero : NextDirection();
            movement.SetMoveDirection(direction);

            // The practice shooter turns the character itself while it is firing.
            if (!shooter.Firing)
            {
                Face(visible ? target.position - transform.position : direction);
            }

            // Arrived where the target was last seen, and it is not there.
            if (!visible && FlatDistance(transform.position, goal) < 1.5f)
            {
                PickSearchGoal();
            }
        }

        private bool CanSeeTarget()
        {
            Vector3 eye = Vector3.up * 0.3f;
            return !Physics.Linecast(transform.position + eye, target.position + eye,
                sightBlockers, QueryTriggerInteraction.Ignore);
        }

        private void PickSearchGoal()
        {
            goal = new Vector3(Random.Range(-searchArea.x, searchArea.x), 0f,
                Random.Range(-searchArea.y, searchArea.y));
            repathTimeLeft = 0f;
        }

        private void Repath()
        {
            cornerCount = 0;
            if (!TryProject(transform.position, out Vector3 from) ||
                !TryProject(goal, out Vector3 to) ||
                !NavMesh.CalculatePath(from, to, NavMesh.AllAreas, path) ||
                path.status == NavMeshPathStatus.PathInvalid)
            {
                PickSearchGoal();
                return;
            }

            cornerCount = path.GetCornersNonAlloc(corners);

            // The first corner is where the path starts.
            nextCorner = 1;
        }

        private static bool TryProject(Vector3 position, out Vector3 onMesh)
        {
            position.y = 0f;
            bool found = NavMesh.SamplePosition(position, out NavMeshHit hit, 1.5f,
                NavMesh.AllAreas);
            onMesh = hit.position;
            return found;
        }

        private Vector3 NextDirection()
        {
            // At high speed one frame covers some distance, so accept a corner early.
            float reached = 0.3f;
            while (nextCorner < cornerCount)
            {
                Vector3 offset = corners[nextCorner] - transform.position;
                offset.y = 0f;
                if (offset.magnitude > reached)
                {
                    return offset.normalized;
                }

                nextCorner++;
            }

            return Vector3.zero;
        }

        private void Face(Vector3 direction)
        {
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }

        private static float FlatDistance(Vector3 a, Vector3 b)
        {
            a.y = 0f;
            b.y = 0f;
            return Vector3.Distance(a, b);
        }
    }
}
