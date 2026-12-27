using UnityEngine;

namespace GunBattleArena.Ballistics
{
    /// <summary>Projectile characteristics. A weapon will reference one of these.</summary>
    [CreateAssetMenu(menuName = "Gun Battle Arena/Ammo", fileName = "Ammo")]
    public sealed class AmmoData : ScriptableObject
    {
        [SerializeField, Min(0.1f)] private float massGrams = 15.6f;
        [SerializeField, Min(1f), Tooltip("Metres per second.")] private float muzzleVelocity = 420f;
        [SerializeField, Min(0f)] private float baseDamage = 70f;

        [SerializeField, Min(0.01f), Tooltip("1 = normal. Lower values penetrate less.")]
        private float penetrationFactor = 1f;

        public float MassKg => massGrams / 1000f;
        public float MuzzleVelocity => muzzleVelocity;
        public float BaseDamage => baseDamage;
        public float PenetrationFactor => penetrationFactor;
        public float MuzzleEnergy => PenetrationModel.KineticEnergy(MassKg, muzzleVelocity);
    }
}
