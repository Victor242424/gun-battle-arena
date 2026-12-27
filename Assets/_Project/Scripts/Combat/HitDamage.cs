using System.Collections.Generic;
using GunBattleArena.Ballistics;

namespace GunBattleArena.Combat
{
    /// <summary>Turns ballistic impacts into damage for anything that has Health.</summary>
    public static class HitDamage
    {
        public static void Apply(IReadOnlyList<Impact> impacts, AmmoData ammo)
        {
            foreach (Impact impact in impacts)
            {
                if (impact.Collider.TryGetComponent(out Health health))
                {
                    health.TakeDamage(DamageModel.FromEnergy(
                        ammo.BaseDamage, impact.EnergyIn, ammo.MuzzleEnergy));
                }
            }
        }
    }
}
