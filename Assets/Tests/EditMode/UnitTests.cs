using System;
using Models;
using NUnit.Framework;
using Random = UnityEngine.Random;

namespace Tests
{
    public class UnitTests
    {
        #region Damage

        [Test]
        public void TakeDamage_ReducesHp()
        {
            var maxHp = Random.Range(2, 101);
            var stats = new Stats(maxHp, 10);
            var unit = new Unit(1, stats);

            var damage = Random.Range(1, maxHp);
        
            unit.TakeDamage(damage);
        
            Assert.AreEqual(maxHp - damage, unit.CurrentHp);
        }

        [Test]
        public void TakeDamage_CannotGoBelowZero()
        {
            var maxHp = Random.Range(1, 101);
            var stats = new Stats(maxHp, 10);
            var unit = new Unit(1, stats);

            var damage = Random.Range(maxHp, maxHp + 100);
        
            unit.TakeDamage(damage);
        
            Assert.AreEqual(0, unit.CurrentHp);
        }

        #endregion

        #region Death

        [Test]
        public void TakeDamage_DoesNotDieFromHpAboveZero()
        {
            var maxHp = Random.Range(2, 101);
            var stats = new Stats(maxHp, 10);
            var unit = new Unit(1, stats);

            var damage = Random.Range(1, maxHp);
        
            unit.TakeDamage(damage);
        
            Assert.IsFalse(unit.IsDead);
        }
        
        [Test]
        public void TakeDamage_DiesFromZeroHp()
        {
            var maxHp = Random.Range(2, 101);
            var stats = new Stats(maxHp, 10);
            var unit = new Unit(1, stats);

            unit.TakeDamage(maxHp);
        
            Assert.IsTrue(unit.IsDead);
        }
        
        [Test]
        public void TakeDamage_DiesFromHpBelowZero()
        {
            var maxHp = Random.Range(2, 101);
            var stats = new Stats(maxHp, 10);
            var unit = new Unit(1, stats);

            var damage = Random.Range(maxHp, maxHp + 100);
        
            unit.TakeDamage(damage);
        
            Assert.IsTrue(unit.IsDead);
        }

        #endregion
    }
}
