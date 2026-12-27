using UnityEngine;
using UnityEngine.InputSystem;

namespace GunBattleArena.Player
{
    /// <summary>
    /// The only script that reads input. It turns keys and the mouse into commands, so
    /// pause-and-plan can later issue the same commands from a queue.
    /// </summary>
    [RequireComponent(typeof(PlayerMovement), typeof(PlayerAim))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private Camera aimCamera;

        private PlayerMovement movement;
        private PlayerAim aim;
        private InputAction moveAction;
        private InputAction pointerAction;

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            aim = GetComponent<PlayerAim>();

            moveAction = new InputAction("Move", InputActionType.Value);
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");

            pointerAction = new InputAction("Pointer", InputActionType.Value, "<Mouse>/position");
        }

        private void OnEnable()
        {
            moveAction.Enable();
            pointerAction.Enable();
        }

        private void OnDisable()
        {
            moveAction.Disable();
            pointerAction.Disable();
            movement.SetMoveDirection(Vector3.zero);
        }

        private void OnDestroy()
        {
            moveAction.Dispose();
            pointerAction.Dispose();
        }

        private void Update()
        {
            // "Up" on the keyboard means away from the camera.
            Vector2 input = moveAction.ReadValue<Vector2>();
            Quaternion cameraYaw = Quaternion.Euler(0f, aimCamera.transform.eulerAngles.y, 0f);
            movement.SetMoveDirection(cameraYaw * new Vector3(input.x, 0f, input.y));

            // Aim where the cursor crosses a flat plane at gun height.
            var gunPlane = new Plane(Vector3.up, aim.AimOrigin);
            Ray ray = aimCamera.ScreenPointToRay(pointerAction.ReadValue<Vector2>());
            if (gunPlane.Raycast(ray, out float distance))
            {
                aim.AimAt(ray.GetPoint(distance));
            }
        }
    }
}
