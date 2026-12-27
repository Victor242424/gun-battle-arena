using GunBattleArena.Combat;
using GunBattleArena.Weapons;
using UnityEngine;

namespace GunBattleArena.Duel
{
    /// <summary>One side of a duel: stops acting when it dies and can start a new round.</summary>
    [RequireComponent(typeof(Health), typeof(Weapon))]
    public sealed class Fighter : MonoBehaviour
    {
        [SerializeField, Tooltip("Disabled while dead or when the match is over.")]
        private Behaviour[] controls;

        private Health health;
        private Weapon weapon;
        private Vector3 spawnPosition;
        private Quaternion spawnRotation;

        private void Awake()
        {
            health = GetComponent<Health>();
            weapon = GetComponent<Weapon>();
            spawnPosition = transform.position;
            spawnRotation = transform.rotation;
        }

        private void OnEnable()
        {
            health.Died += StopActing;
        }

        private void OnDisable()
        {
            health.Died -= StopActing;
        }

        public void StopActing()
        {
            SetControls(false);
        }

        public void Respawn()
        {
            // A CharacterController can ignore a teleport while it is enabled.
            bool hasController = TryGetComponent(out CharacterController controller);
            if (hasController)
            {
                controller.enabled = false;
            }

            transform.SetPositionAndRotation(spawnPosition, spawnRotation);
            health.Restore();
            weapon.Refill();

            if (hasController)
            {
                controller.enabled = true;
            }

            SetControls(true);
        }

        private void SetControls(bool active)
        {
            foreach (Behaviour control in controls)
            {
                control.enabled = active;
            }
        }
    }
}
