using GunBattleArena.Ballistics;
using NUnit.Framework;

namespace GunBattleArena.Tests
{
    public sealed class PenetrationModelTests
    {
        private const float Tolerance = 0.01f;

        // .44 Magnum: 15.6 g at 420 m/s.
        private const float Muzzle = 1375.92f;

        private static PenetrationResult Wood(float energy, float metres, float factor = 1f)
        {
            return PenetrationModel.Resolve(energy, metres, 40f, 60f, factor);
        }

        [Test]
        public void KineticEnergy_Magnum_MatchesPlan()
        {
            Assert.AreEqual(Muzzle, PenetrationModel.KineticEnergy(0.0156f, 420f), Tolerance);
        }

        [Test]
        public void Speed_IsInverseOfKineticEnergy()
        {
            Assert.AreEqual(420f, PenetrationModel.Speed(Muzzle, 0.0156f), Tolerance);
        }

        [Test]
        public void ThinWood_IsPenetrated()
        {
            PenetrationResult result = Wood(Muzzle, 0.05f);

            Assert.IsTrue(result.Penetrated);
            Assert.AreEqual(1035.92f, result.RemainingEnergy, Tolerance);
        }

        [Test]
        public void ThickConcrete_StopsTheBullet()
        {
            PenetrationResult result = PenetrationModel.Resolve(Muzzle, 0.2f, 300f, 250f, 1f);

            Assert.IsFalse(result.Penetrated);
            Assert.AreEqual(0f, result.RemainingEnergy);
            Assert.AreEqual(0.043037f, result.Depth, 0.0001f);
        }

        [Test]
        public void ThinSteel_IsPenetrated()
        {
            PenetrationResult result = PenetrationModel.Resolve(Muzzle, 0.002f, 150f, 2500f, 1f);

            Assert.IsTrue(result.Penetrated);
            Assert.AreEqual(725.92f, result.RemainingEnergy, Tolerance);
        }

        [Test]
        public void LongerPath_CostsMoreEnergy()
        {
            // A 5 cm board hit at 60 degrees from straight on is a 10 cm path.
            Assert.AreEqual(735.92f, Wood(Muzzle, 0.1f).RemainingEnergy, Tolerance);
        }

        [Test]
        public void TwoBoards_AccumulateLoss()
        {
            float afterFirst = Wood(Muzzle, 0.05f).RemainingEnergy;

            Assert.AreEqual(695.92f, Wood(afterFirst, 0.05f).RemainingEnergy, Tolerance);
        }

        [Test]
        public void LowerPenetrationFactor_CostsMore()
        {
            Assert.AreEqual(695.92f, Wood(Muzzle, 0.05f, 0.5f).RemainingEnergy, Tolerance);
        }

        [Test]
        public void ExitingBelowMinimumEnergy_CountsAsStopped()
        {
            // 22 cm of wood would leave about 16 J.
            PenetrationResult result = Wood(Muzzle, 0.22f);

            Assert.IsFalse(result.Penetrated);
            Assert.AreEqual(0.22f, result.Depth, 0.0001f);
        }

        [Test]
        public void TooWeakForTheSurface_HasZeroDepth()
        {
            Assert.AreEqual(0f, Wood(30f, 0.05f).Depth);
        }
    }
}
