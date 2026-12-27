using GunBattleArena.Combat;
using GunBattleArena.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace GunBattleArena.Game
{
    /// <summary>Match-level controls: win message, restart, quit and the ballistics view.</summary>
    public sealed class GameSession : MonoBehaviour
    {
        [SerializeField] private Health enemy;
        [SerializeField] private ShotVisualizer ballisticsView;

        private InputAction restartAction;
        private InputAction quitAction;
        private InputAction viewAction;

        private void Awake()
        {
            restartAction = new InputAction("Restart", InputActionType.Button, "<Keyboard>/f5");
            quitAction = new InputAction("Quit", InputActionType.Button, "<Keyboard>/escape");
            viewAction = new InputAction("Ballistics View", InputActionType.Button, "<Keyboard>/f1");
        }

        private void OnEnable()
        {
            restartAction.Enable();
            quitAction.Enable();
            viewAction.Enable();
        }

        private void OnDisable()
        {
            restartAction.Disable();
            quitAction.Disable();
            viewAction.Disable();
        }

        private void OnDestroy()
        {
            restartAction.Dispose();
            quitAction.Dispose();
            viewAction.Dispose();
        }

        private void Update()
        {
            if (restartAction.WasPressedThisFrame())
            {
                // Reloading the scene puts everyone back at their starting position.
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }

            if (quitAction.WasPressedThisFrame())
            {
                // Ignored inside the Editor.
                Application.Quit();
            }

            if (viewAction.WasPressedThisFrame())
            {
                ballisticsView.enabled = !ballisticsView.enabled;
            }
        }

        private void OnGUI()
        {
            GUI.Label(new Rect(10f, 10f, 420f, 22f), "F1 ballistics view   F5 restart   Esc quit");

            if (enemy != null && enemy.IsDead)
            {
                GUI.Box(new Rect(Screen.width / 2f - 130f, 40f, 260f, 30f),
                    "Enemy down - press F5 to restart");
            }
        }
    }
}
