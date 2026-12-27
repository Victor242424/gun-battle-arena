using UnityEngine;

namespace GunBattleArena.Combat
{
    /// <summary>Red flash and damage text on a hit; the character falls over on death.</summary>
    [RequireComponent(typeof(Health), typeof(Renderer), typeof(Collider))]
    public sealed class CombatFeedback : MonoBehaviour
    {
        private const float FlashDuration = 0.15f;
        private const float TextDuration = 1.2f;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        private Health health;
        private Renderer body;
        private float flashTimeLeft;
        private float textTimeLeft;
        private float lastDamage;
        private Vector3 textAnchor;

        private void Awake()
        {
            health = GetComponent<Health>();
            body = GetComponent<Renderer>();
        }

        private void OnEnable()
        {
            health.Damaged += OnDamaged;
            health.Died += OnDied;
            health.Restored += OnRestored;
        }

        private void OnDisable()
        {
            health.Damaged -= OnDamaged;
            health.Died -= OnDied;
            health.Restored -= OnRestored;
        }

        private void Update()
        {
            textTimeLeft = Mathf.Max(0f, textTimeLeft - Time.deltaTime);

            if (flashTimeLeft > 0f)
            {
                flashTimeLeft -= Time.deltaTime;
                if (flashTimeLeft <= 0f)
                {
                    body.SetPropertyBlock(null);
                }
            }
        }

        private void OnDamaged(float amount)
        {
            lastDamage = amount;
            textTimeLeft = TextDuration;
            textAnchor = transform.position + Vector3.up * 1.5f;
            flashTimeLeft = FlashDuration;

            // A property block tints this renderer without copying the shared material.
            var block = new MaterialPropertyBlock();
            block.SetColor(BaseColor, Color.red);
            body.SetPropertyBlock(block);
        }

        private void OnDied()
        {
            // Bullets and the player pass over the body.
            GetComponent<Collider>().enabled = false;

            float radius = 0.5f;
            transform.SetPositionAndRotation(
                new Vector3(transform.position.x, radius, transform.position.z),
                Quaternion.Euler(0f, 0f, 90f));
        }

        // Whoever restores the health also stands the character back up.
        private void OnRestored()
        {
            GetComponent<Collider>().enabled = true;
            body.SetPropertyBlock(null);
            flashTimeLeft = 0f;
            textTimeLeft = 0f;
        }

        private void OnGUI()
        {
            Camera view = Camera.main;
            if (view == null)
            {
                return;
            }

            Vector3 screen = view.WorldToScreenPoint(transform.position + Vector3.up * 1.5f);
            string status = health.IsDead ? "DEAD" : $"HP {Mathf.CeilToInt(health.Current)}";
            GUI.Box(new Rect(screen.x - 35f, Screen.height - screen.y - 25f, 70f, 22f), status);

            if (textTimeLeft > 0f)
            {
                Vector3 anchor = view.WorldToScreenPoint(textAnchor);
                GUI.Label(new Rect(anchor.x + 40f, Screen.height - anchor.y - 25f, 80f, 22f),
                    $"-{lastDamage:F0}");
            }
        }
    }
}
