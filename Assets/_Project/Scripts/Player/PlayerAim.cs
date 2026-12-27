using UnityEngine;

namespace GunBattleArena.Player
{
    /// <summary>
    /// Turns the character toward a point and draws the line a bullet would leave along,
    /// up to the first obstacle. The line does not predict penetration.
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public sealed class PlayerAim : MonoBehaviour
    {
        [SerializeField, Tooltip("Height of the gun above the character's centre.")]
        private float gunHeight = 0.3f;

        [SerializeField] private LayerMask obstacleMask;
        [SerializeField, Min(1f)] private float maxLineLength = 40f;

        // Closer than this, the direction to the cursor changes too wildly to be useful.
        private const float DeadZone = 0.6f;

        private LineRenderer line;

        /// <summary>Inside the character, so a shot cannot start beyond a wall.</summary>
        public Vector3 AimOrigin => transform.position + Vector3.up * gunHeight;

        public Vector3 AimDirection => transform.forward;

        private void Awake()
        {
            line = GetComponent<LineRenderer>();
            line.positionCount = 2;
        }

        private void OnEnable()
        {
            line.enabled = true;
        }

        private void OnDisable()
        {
            line.enabled = false;
        }

        public void AimAt(Vector3 point)
        {
            Vector3 direction = point - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > DeadZone * DeadZone)
            {
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }

        // After all movement and rotation for this frame.
        private void LateUpdate()
        {
            Vector3 origin = AimOrigin;
            Vector3 end = Physics.Raycast(origin, AimDirection, out RaycastHit hit, maxLineLength,
                obstacleMask, QueryTriggerInteraction.Ignore)
                ? hit.point
                : origin + AimDirection * maxLineLength;

            line.SetPosition(0, origin);
            line.SetPosition(1, end);
        }
    }
}
