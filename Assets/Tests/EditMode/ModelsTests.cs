using Game.Core.Models;
using NUnit.Framework;

namespace Tests.EditMode
{
    public class ModelsTests
    {
        #region Unit
        
        #region Unit.CurrentHp

        [Test]
        public void CurrentHp_EqualsStatsMaxHp()
        {
            const int maxHp = 100;
            var stats = new Stats(maxHp, 10);

            var unit = new Unit(1, stats);
            
            Assert.AreEqual(maxHp, unit.CurrentHp);
        }
        
        #endregion
        
        #region Unit.TakeDamage

        [Test]
        public void TakeDamage_ReducesHp()
        {
            const int maxHp = 100;
            var stats = new Stats(maxHp, 10);
            var unit = new Unit(1, stats);

            const int damage = 30;
        
            unit.TakeDamage(damage);
        
            Assert.AreEqual(maxHp - damage, unit.CurrentHp);
        }

        [Test]
        public void TakeDamage_CannotGoBelowZero()
        {
            const int maxHp = 100;
            var stats = new Stats(maxHp, 10);
            var unit = new Unit(1, stats);

            const int damage = 110;
        
            unit.TakeDamage(damage);
        
            Assert.AreEqual(0, unit.CurrentHp);
        }

        #endregion

        #region Unit.IsDead

        [Test]
        public void TakeDamage_DoesNotDieFromHpAboveZero()
        {
            const int maxHp = 100;
            var stats = new Stats(maxHp, 10);
            var unit = new Unit(1, stats);

            const int damage = 10;
        
            unit.TakeDamage(damage);
        
            Assert.IsFalse(unit.IsDead);
        }
        
        [Test]
        public void TakeDamage_DiesFromZeroHp()
        {
            const int maxHp = 100;
            var stats = new Stats(maxHp, 10);
            var unit = new Unit(1, stats);

            unit.TakeDamage(maxHp);
        
            Assert.IsTrue(unit.IsDead);
        }
        
        [Test]
        public void TakeDamage_DiesFromHpBelowZero()
        {
            const int maxHp = 100;
            var stats = new Stats(maxHp, 10);
            var unit = new Unit(1, stats);

            const int damage = 110;
        
            unit.TakeDamage(damage);
        
            Assert.IsTrue(unit.IsDead);
        }

        #endregion
        
        #endregion
    }
}
