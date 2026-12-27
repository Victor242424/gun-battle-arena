using GunBattleArena.Ballistics;
using NUnit.Framework;

namespace GunBattleArena.Tests
{
    public sealed class DamageModelTests
    {
        [Test]
        public void FullEnergy_DealsBaseDamage()
        {
            Assert.AreEqual(70f, DamageModel.FromEnergy(70f, 1000f, 1000f), 0.001f);
        }

        [Test]
        public void HalfEnergy_DealsHalfDamage()
        {
            Assert.AreEqual(35f, DamageModel.FromEnergy(70f, 500f, 1000f), 0.001f);
        }

        [Test]
        public void NoEnergy_DealsNoDamage()
        {
            Assert.AreEqual(0f, DamageModel.FromEnergy(70f, 0f, 1000f), 0.001f);
        }
    }
}
