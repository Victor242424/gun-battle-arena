using System;
using UnityEngine;

namespace GunBattleArena.Combat
{
    /// <summary>Hit points. Knows nothing about bullets or visuals.</summary>
    public sealed class Health : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float maximum = 100f;

        /// <summary>Raised on every hit, with the damage dealt.</summary>
        public event Action<float> Damaged;

        public event Action Died;

        public event Action Restored;

        public float Current { get; private set; }
        public float Maximum => maximum;
        public bool IsDead => Current <= 0f;

        private void Awake()
        {
            Current = maximum;
        }

        /// <summary>Back to full health, alive again if it was dead.</summary>
        public void Restore()
        {
            Current = maximum;
            Restored?.Invoke();
        }

        public void TakeDamage(float amount)
        {
            if (IsDead || amount <= 0f)
            {
                return;
            }

            Current = Mathf.Max(0f, Current - amount);
            Damaged?.Invoke(amount);

            if (IsDead)
            {
                Died?.Invoke();
            }
        }
    }
}
