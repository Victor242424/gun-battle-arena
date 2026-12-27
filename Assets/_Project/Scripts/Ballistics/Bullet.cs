using UnityEngine;

namespace GunBattleArena.Ballistics
{
    /// <summary>State of one bullet. Energy is always derived from mass and velocity.</summary>
    public sealed class Bullet
    {
        public Bullet(Vector3 position, Vector3 velocity, float massKg, float penetrationFactor)
        {
            Position = position;
            Velocity = velocity;
            MassKg = massKg;
            PenetrationFactor = penetrationFactor;
        }

        public Vector3 Position { get; set; }
        public Vector3 Velocity { get; private set; }
        public float MassKg { get; }
        public float PenetrationFactor { get; }
        public bool IsAlive => Velocity != Vector3.zero;
        public float Energy => PenetrationModel.KineticEnergy(MassKg, Velocity.magnitude);

        /// <summary>Changes the speed to match the energy, keeping the direction.</summary>
        public void SetEnergy(float energy)
        {
            Velocity = Velocity.normalized * PenetrationModel.Speed(energy, MassKg);
        }
    }
}
