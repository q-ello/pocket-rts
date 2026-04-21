using Game.Core.Models;
using Game.Core.Services;
using NUnit.Framework;
using UnityEngine;

namespace Tests.EditMode
{
    public class ServicesTests
    {
    
        #region CombatService.Attack

        [Test]
        public void Attack_ReducesTargetHP()
        {
            var id = 1;
            const int maxHp = 100;
            var damage = Random.Range(1, 100);
            var attacker = new Unit(id++, new Stats(maxHp, damage));
            var target = new Unit(id, new Stats(maxHp, damage));
            
            var combat = new CombatService();
            
            combat.Attack(attacker, target);
            
            //attacker did not lose hp
            Assert.AreEqual(maxHp, attacker.CurrentHp);
            //attacked one lost hp
            Assert.AreEqual(maxHp - damage, target.CurrentHp);
        }
        
        #endregion
        
        #region SelectionService
        
        #region SelectionService.Select
        
        [Test]
        public void SelectedIsNullByDefault()
        {
            var selectionService =  new SelectionService();
            
            Assert.AreEqual(selectionService.SelectedUnit.Value, null);
        }

        [Test]
        public void Select_NewOneAfterNull()
        {
            var selectionService =  new SelectionService();

            var stats = new Stats(100, 10);
            var unit = new Unit(1, stats);
            selectionService.Select(unit);
            
            Assert.AreEqual(unit, selectionService.SelectedUnit.Value);
        }
        
        [Test]
        public void Select_NewOneAfterOldOne()
        {
            var selectionService =  new SelectionService();

            var stats = new Stats(100, 10);
            
            var unit = new Unit(1, stats);
            selectionService.Select(unit);
            
            var unit2 = new Unit(2, stats);
            selectionService.Select(unit2);
            
            Assert.AreEqual(unit2, selectionService.SelectedUnit.Value);
        }
        
        #endregion
        
        #region SelectionService.Clear

        [Test]
        public void Clear()
        {
            var selectionService =  new SelectionService();
            
            var stats = new Stats(100, 10);
            var unit = new Unit(1, stats);
            
            selectionService.Select(unit);
            
            selectionService.Clear();
            
            Assert.AreEqual(null, selectionService.SelectedUnit.Value);
        }
        
        #endregion
        
        #endregion
        
        #region MovementService.Move

        [Test]
        public void Movement_Move()
        {
            var unit = new Unit(1, new Stats(100, 10));
            var movementService = new MovementService();
        
            Unit unitToMove = null;
            Vector3 posToMove = Vector3.zero;
        
            movementService.OnMoveRequested += (unit, pos) =>  { unitToMove = unit; posToMove = pos; };
        
            movementService.Move(unit, Vector3.back);
            
            //check that the event was fired on the same unit
            Assert.AreEqual(unit, unitToMove);
            //check that the event was fired with the same position
            Assert.AreEqual(posToMove, Vector3.back);
        }
        
        #endregion
    }
}
