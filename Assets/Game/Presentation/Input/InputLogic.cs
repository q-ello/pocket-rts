using Game.Core.Services;
using UnityEngine;
using Unit = Game.Core.Models.Unit;

namespace Game.Presentation.Input
{
    public class InputLogic
    {
        private readonly SelectionService _selectionService;
        private readonly CombatService _combatService;
        private readonly MovementService _movementService;

        public InputLogic(SelectionService selectionService, CombatService combatService, MovementService movementService = null)
        {
            _selectionService = selectionService;
            _combatService = combatService;
            _movementService = movementService;
        }

        public void HandleUnitClick(Unit clicked)
        {
            if (clicked == null)
            {
                return;
            }

            if (clicked.IsFriendly)
            {
                _selectionService.Select(clicked);
                return;
            }
            
            var selected = _selectionService.SelectedUnit.Value;

            if (selected == null)
            {
                return;
            }

            _combatService.Attack(selected, clicked);
        }

        public void HandleGroundClick(Vector3 position)
        {
            Unit selected = _selectionService.SelectedUnit.Value;

            if (selected == null)
            {
                return;
            }
            
            _movementService.Move(selected, position);
        }
    }
}
