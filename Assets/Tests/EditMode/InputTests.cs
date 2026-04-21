using Game.Core.Models;
using Game.Core.Services;
using Game.Presentation.Input;
using NUnit.Framework;
using UnityEngine;

namespace Tests.EditMode
{
    public class InputTests
    {
        #region UnitClick

        [Test]
        public void UnitClick_SelectsUnit_WhenNoneSelected()
        {
            var stats = new Stats(100, 10);
            var unit = new Unit(1, stats);
            var selectionService =  new SelectionService();
            var combatService = new CombatService();
            
            var inputLogic = new InputLogic(selectionService, combatService);
            inputLogic.HandleUnitClick(unit);
            
            Assert.AreEqual(unit, selectionService.SelectedUnit.Value);
        }
        
        [Test]
        public void UnitClick_DoesNotChangeSelection_WhenClickingSameUnit()
        {
            var stats = new Stats(100, 10);
            var unit = new Unit(1, stats);
            var selectionService =  new SelectionService();
            var combatService = new CombatService();
            
            var inputLogic = new InputLogic(selectionService, combatService);
            inputLogic.HandleUnitClick(unit);
            
            inputLogic.HandleUnitClick(unit);
            
            Assert.AreEqual(unit, selectionService.SelectedUnit.Value);
        }
        
        [Test]
        public void UnitClick_AttacksOtherUnit_WhenSelectedExists_AndClickedEnemy()
        {
            const int maxHp = 100;
            var damage = 30;
            var stats = new Stats(maxHp, damage);
            var unit = new Unit(1, stats);
            var selectionService =  new SelectionService();
            var combatService = new CombatService();
            
            var inputLogic = new InputLogic(selectionService, combatService);
            inputLogic.HandleUnitClick(unit);
            
            var unit2 = new Unit(2, stats, false);
            
            inputLogic.HandleUnitClick(unit2);
            
            //the selection did not change
            Assert.AreEqual(unit, selectionService.SelectedUnit.Value);
            //the attacked one lost hp
            Assert.AreEqual(maxHp - damage, unit2.CurrentHp);
            //the attacker didn't take damage
            Assert.AreEqual(maxHp, unit.CurrentHp);
        }
        
        [Test]
        public void UnitClick_SelectsOtherUnit_WhenSelectedExists_AndClickedFriend()
        {
            const int maxHp = 100;
            var damage = 30;
            var stats = new Stats(maxHp, damage);
            var unit = new Unit(1, stats);
            var selectionService =  new SelectionService();
            var combatService = new CombatService();
            
            var inputLogic = new InputLogic(selectionService, combatService);
            inputLogic.HandleUnitClick(unit);
            
            var unit2 = new Unit(2, stats);
            
            inputLogic.HandleUnitClick(unit2);
            
            //the selection changed
            Assert.AreEqual(unit2, selectionService.SelectedUnit.Value);
            //the first unit didn't take damage
            Assert.AreEqual(maxHp, unit2.CurrentHp);
            //the second one didn't either
            Assert.AreEqual(maxHp, unit.CurrentHp);
        }
        
        #endregion
        
        #region GroundClick

        [Test]
        public void GroundClick_DoesNothing_WhenNoneSelected()
        {
            var selectionService =  new SelectionService();
            var movementService = new MovementService();
            var inputLogic = new InputLogic(selectionService, new CombatService(), movementService);
            
            bool movementFired = false;
            
            movementService.OnMoveRequested += (unit, pos) => { movementFired = true; };
            
            inputLogic.HandleGroundClick(Vector3.back);
            
            //check that nothing got selected
            Assert.AreEqual(null, selectionService.SelectedUnit.Value);
            //check that movement was not fired
            Assert.IsFalse(movementFired);
        }
        
        [Test]
        public void GroundClick_DoesNothing_WhenUnitSelected()
        {
            var unit = new Unit(1, new Stats(100, 10));
            var selectionService =  new SelectionService();
            
            selectionService.Select(unit);
            var movementService = new MovementService();
            
            var inputLogic = new InputLogic(selectionService, new CombatService(), movementService);

            Unit unitToMove = null;
            Vector3 posToMove = Vector3.zero;
            
            movementService.OnMoveRequested += (unit, pos) =>  { unitToMove = unit; posToMove = pos; };
            
            inputLogic.HandleGroundClick(Vector3.back);
            
            //check that selection remains the same
            Assert.AreEqual(unit, selectionService.SelectedUnit.Value);
            //check that the event was fired on the same unit
            Assert.AreEqual(unit, unitToMove);
            //check that the event was fired with the same position
            Assert.AreEqual(posToMove, Vector3.back);
        }
        
        #endregion
    }
}
