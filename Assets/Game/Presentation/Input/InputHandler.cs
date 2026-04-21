using Game.Presentation.Views;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Game.Presentation.Input
{
    public class InputHandler : MonoBehaviour
    {
        [Inject] private InputLogic _inputLogic;

        private Camera _camera;
    
        private InputAction _clickAction;

        private void Awake()
        {
            _camera = Camera.main;
            _clickAction = InputSystem.actions.FindAction("Click");
        }
        
        private void Update()
        {
            if (_clickAction.WasReleasedThisFrame())
            {
                HandleClick();
            }
        }
        
        private void HandleClick()
        {
            var ray = _camera.ScreenPointToRay(Mouse.current.position.ReadValue());
            
            if (!Physics.Raycast(ray, out var hit))
            {
                return;
            }
            
            var clickedUnitView = hit.collider.GetComponent<UnitView>();
            
            if (!clickedUnitView)
            {
                _inputLogic.HandleGroundClick(hit.point);
                return;
            }

            _inputLogic.HandleUnitClick(clickedUnitView.Unit);
        }
    }
}
