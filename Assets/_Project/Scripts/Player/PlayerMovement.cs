using UnityEngine;

namespace GunBattleArena.Player
{
    /// <summary>Walks the character. It knows nothing about keys; callers give a direction.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField, Min(0f), Tooltip("Metres per second.")] private float speed = 5f;

        private const float GroundedVelocity = -2f;

        private CharacterController controller;
        private Vector3 moveDirection;
        private float verticalVelocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        /// <param name="direction">World direction on the ground plane, length 0 to 1.</param>
        public void SetMoveDirection(Vector3 direction)
        {
            moveDirection = Vector3.ClampMagnitude(new Vector3(direction.x, 0f, direction.z), 1f);
        }

        // CharacterController.Move belongs in Update, not FixedUpdate: it moves immediately.
        private void Update()
        {
            // A small downward speed keeps the controller touching the floor.
            verticalVelocity = controller.isGrounded
                ? GroundedVelocity
                : verticalVelocity + Physics.gravity.y * Time.deltaTime;

            Vector3 velocity = moveDirection * speed + Vector3.up * verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}
