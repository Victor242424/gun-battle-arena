using UnityEngine;

namespace GunBattleArena.Ballistics
{
    /// <summary>Damage scales with the share of muzzle energy the bullet still has.</summary>
    public static class DamageModel
    {
        public static float FromEnergy(float baseDamage, float energy, float muzzleEnergy)
        {
            return baseDamage * Mathf.Clamp01(energy / muzzleEnergy);
        }
    }
}
