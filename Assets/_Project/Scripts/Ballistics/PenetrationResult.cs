namespace GunBattleArena.Ballistics
{
    /// <summary>What happened when a bullet met one object.</summary>
    public readonly struct PenetrationResult
    {
        public PenetrationResult(bool penetrated, float remainingEnergy, float depth)
        {
            Penetrated = penetrated;
            RemainingEnergy = remainingEnergy;
            Depth = depth;
        }

        /// <summary>True if the bullet leaves the far side and keeps flying.</summary>
        public bool Penetrated { get; }

        /// <summary>Energy after leaving the object, in joules. Zero if it stopped.</summary>
        public float RemainingEnergy { get; }

        /// <summary>Distance travelled inside the object, in metres.</summary>
        public float Depth { get; }
    }
}
