using GunBattleArena.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GunBattleArena.Duel
{
    /// <summary>
    /// Rounds and score. A death gives the other side a point, then both respawn.
    /// The first to reach the target wins; F5 (GameSession) starts a new match.
    /// </summary>
    public sealed class DuelMatch : MonoBehaviour
    {
        [SerializeField] private Fighter player;
        [SerializeField] private Fighter enemy;
        [SerializeField] private PracticeShooter practiceShooter;
        [SerializeField, Min(1)] private int roundsToWin = 5;
        [SerializeField, Min(0f), Tooltip("Seconds.")] private float respawnDelay = 2f;

        private Health playerHealth;
        private Health enemyHealth;
        private InputAction practiceAction;
        private int playerScore;
        private int enemyScore;
        private float respawnTimeLeft;
        private bool roundOver;

        private bool MatchOver => playerScore >= roundsToWin || enemyScore >= roundsToWin;

        private void Awake()
        {
            playerHealth = player.GetComponent<Health>();
            enemyHealth = enemy.GetComponent<Health>();
            practiceAction = new InputAction("Practice Shooter", InputActionType.Button,
                "<Keyboard>/f2");
        }

        private void OnEnable()
        {
            playerHealth.Died += OnPlayerDied;
            enemyHealth.Died += OnEnemyDied;
            practiceAction.Enable();
        }

        private void OnDisable()
        {
            playerHealth.Died -= OnPlayerDied;
            enemyHealth.Died -= OnEnemyDied;
            practiceAction.Disable();
        }

        private void OnDestroy()
        {
            practiceAction.Dispose();
        }

        private void Update()
        {
            if (practiceAction.WasPressedThisFrame())
            {
                practiceShooter.Firing = !practiceShooter.Firing;
            }

            if (!roundOver || MatchOver)
            {
                return;
            }

            // Scaled time, so that pausing the game also pauses the countdown.
            respawnTimeLeft -= Time.deltaTime;
            if (respawnTimeLeft <= 0f)
            {
                roundOver = false;
                player.Respawn();
                enemy.Respawn();
            }
        }

        private void OnPlayerDied()
        {
            // Only the first death of a round scores.
            if (!roundOver)
            {
                enemyScore++;
                EndRound();
            }
        }

        private void OnEnemyDied()
        {
            if (!roundOver)
            {
                playerScore++;
                EndRound();
            }
        }

        private void EndRound()
        {
            roundOver = true;
            respawnTimeLeft = respawnDelay;

            if (MatchOver)
            {
                player.StopActing();
                enemy.StopActing();
            }
        }

        private void OnGUI()
        {
            float centre = Screen.width / 2f;
            GUI.Box(new Rect(centre - 100f, 10f, 200f, 24f),
                $"You {playerScore}  -  {enemyScore} Enemy");

            string shooter = practiceShooter.Firing ? "on" : "off";
            GUI.Label(new Rect(10f, 32f, 320f, 22f), $"F2 practice shooter: {shooter}");

            if (MatchOver)
            {
                string result = playerScore > enemyScore ? "You win" : "You lose";
                GUI.Box(new Rect(centre - 130f, 40f, 260f, 30f), $"{result} - press F5 for a new match");
            }
            else if (roundOver)
            {
                GUI.Box(new Rect(centre - 100f, 40f, 200f, 30f), "Next round...");
            }
        }
    }
}
