using UnityEngine;

namespace GunBattleArena.Ballistics
{
    /// <summary>Record of a bullet meeting one collider, for feedback and tests.</summary>
    public readonly struct Impact
    {
        public Impact(Collider collider, Vector3 entry, Vector3 end,
            float energyIn, float energyOut, bool penetrated)
        {
            Collider = collider;
            Entry = entry;
            End = end;
            EnergyIn = energyIn;
            EnergyOut = energyOut;
            Penetrated = penetrated;
        }

        public Collider Collider { get; }
        public Vector3 Entry { get; }

        /// <summary>Exit point, or the point where the bullet stopped.</summary>
        public Vector3 End { get; }

        public float EnergyIn { get; }
        public float EnergyOut { get; }
        public bool Penetrated { get; }
    }
}
