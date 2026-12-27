using GunBattleArena.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GunBattleArena.Player
{
    /// <summary>
    /// The only script that reads input. It turns keys and the mouse into commands, so
    /// pause-and-plan can later issue the same commands from a queue.
    /// </summary>
    [RequireComponent(typeof(PlayerMovement), typeof(PlayerAim), typeof(Weapon))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private Camera aimCamera;

        private PlayerMovement movement;
        private PlayerAim aim;
        private Weapon weapon;
        private InputAction moveAction;
        private InputAction pointerAction;
        private InputAction fireAction;
        private InputAction reloadAction;

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            aim = GetComponent<PlayerAim>();
            weapon = GetComponent<Weapon>();

            moveAction = new InputAction("Move", InputActionType.Value);
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");

            pointerAction = new InputAction("Pointer", InputActionType.Value, "<Mouse>/position");
            fireAction = new InputAction("Fire", InputActionType.Button, "<Mouse>/leftButton");
            reloadAction = new InputAction("Reload", InputActionType.Button, "<Keyboard>/r");
        }

        private void OnEnable()
        {
            moveAction.Enable();
            pointerAction.Enable();
            fireAction.Enable();
            reloadAction.Enable();
        }

        private void OnDisable()
        {
            moveAction.Disable();
            pointerAction.Disable();
            fireAction.Disable();
            reloadAction.Disable();
            movement.SetMoveDirection(Vector3.zero);
        }

        private void OnDestroy()
        {
            moveAction.Dispose();
            pointerAction.Dispose();
            fireAction.Dispose();
            reloadAction.Dispose();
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

            // Fire after aiming, so the shot uses this frame's direction.
            if (reloadAction.WasPressedThisFrame())
            {
                weapon.TryReload();
            }

            if (fireAction.WasPressedThisFrame())
            {
                weapon.TryFire(aim.AimOrigin, aim.AimDirection);
            }
        }
    }
}
