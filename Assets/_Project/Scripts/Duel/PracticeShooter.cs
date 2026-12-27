using GunBattleArena.Weapons;
using UnityEngine;

namespace GunBattleArena.Duel
{
    /// <summary>
    /// Temporary test aid until the AI exists: turns to the target and shoots at a steady
    /// rate, even through cover.
    /// </summary>
    [RequireComponent(typeof(Weapon))]
    public sealed class PracticeShooter : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(0.1f), Tooltip("Seconds between shots.")] private float interval = 1.5f;
        [SerializeField, Tooltip("Height of the gun above the character's centre.")]
        private float gunHeight = 0.3f;

        private Weapon weapon;
        private float timeLeft;

        public bool Firing { get; set; }

        private void Awake()
        {
            weapon = GetComponent<Weapon>();
        }

        // A new round starts with a full pause before the first shot.
        private void OnEnable()
        {
            timeLeft = interval;
        }

        private void Update()
        {
            if (!Firing)
            {
                timeLeft = interval;
                return;
            }

            Vector3 direction = target.position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f)
            {
                return;
            }

            transform.rotation = Quaternion.LookRotation(direction);

            timeLeft -= Time.deltaTime;
            if (timeLeft > 0f)
            {
                return;
            }

            timeLeft = interval;
            if (weapon.RoundsLoaded == 0)
            {
                weapon.TryReload();
            }
            else
            {
                weapon.TryFire(transform.position + Vector3.up * gunHeight, transform.forward);
            }
        }
    }
}
