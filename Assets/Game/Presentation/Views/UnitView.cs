using Game.Core.Services;
using UnityEngine;
using Zenject;
using UniRx;
using Unit = Game.Core.Models.Unit;

namespace Game.Presentation.Views
{
    public class UnitView : MonoBehaviour
    {
        public Unit Unit { get; private set; }

        [Inject] private SelectionService _selectionService;
        [Inject] private MovementService _movementService;
        
        private bool _isSelected;
    
        public void Init(Unit unit)
        {
            Unit = unit;
            
            _movementService.OnMoveRequested += TryToMoveTo;
        }
        
        private void Start()
        {
            _selectionService.SelectedUnit.Subscribe(selected => 
            {
                _isSelected = selected == Unit;
                UpdateSelectionVisual();
            }).AddTo(this);
        }

        private void UpdateSelectionVisual()
        {
            this.gameObject.layer = _isSelected ? LayerMask.NameToLayer("Outline") :  LayerMask.NameToLayer("Default");
        }

        private void TryToMoveTo(Unit unit, Vector3 pos)
        {
            if (ReferenceEquals(unit, Unit))
            {
                MoveTo(pos);
            }
        }

        public void MoveTo(Vector3 position)
        {
            transform.position = position;
        }

        private void OnDestroy()
        {
            _movementService.OnMoveRequested -= TryToMoveTo;
        }
    }
}
