using UnityEngine;

namespace GunBattleArena.Ballistics
{
    /// <summary>
    /// Pure energy-loss math with no scene access, so the raycast tracer and the later
    /// Rigidbody bullet can share it. Energy cost = (surface cost + resistance * cm) / factor.
    /// </summary>
    public static class PenetrationModel
    {
        /// <summary>A bullet with less energy than this (joules) is discarded.</summary>
        public const float MinimumEnergy = 50f;

        private const float CentimetresPerMetre = 100f;

        public static float KineticEnergy(float massKg, float speed)
        {
            return 0.5f * massKg * speed * speed;
        }

        public static float Speed(float energy, float massKg)
        {
            return Mathf.Sqrt(2f * Mathf.Max(0f, energy) / massKg);
        }

        /// <param name="energy">Energy on arrival, in joules.</param>
        /// <param name="thickness">Path length through the object, in metres.</param>
        public static PenetrationResult Resolve(float energy, float thickness,
            float surfaceCost, float resistancePerCm, float penetrationFactor)
        {
            float thicknessCm = thickness * CentimetresPerMetre;
            float required = (surfaceCost + resistancePerCm * thicknessCm) / penetrationFactor;
            float remaining = energy - required;

            if (remaining >= MinimumEnergy)
            {
                return new PenetrationResult(true, remaining, thickness);
            }

            float depthCm = (energy * penetrationFactor - surfaceCost) / resistancePerCm;
            float depth = Mathf.Clamp(depthCm / CentimetresPerMetre, 0f, thickness);
            return new PenetrationResult(false, 0f, depth);
        }
    }
}
