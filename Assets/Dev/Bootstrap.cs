using Game.Core.Models;
using Game.Presentation.Views;
using UnityEngine;
using Zenject;

namespace Dev
{
    public class Bootstrap : MonoBehaviour
    {
        [Inject] private DiContainer _diContainer;
        
        [SerializeField] private UnitView unitPrefab;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            var stats = new Stats(100, 20);
            var unit = new Unit(1, stats);

            var view = _diContainer.InstantiatePrefabForComponent<UnitView>(unitPrefab);
            view.Init(unit);
            
            var anotherUnit = new Unit(2, stats);
            var anotherView = _diContainer.InstantiatePrefabForComponent<UnitView>(unitPrefab);
            anotherView.Init(anotherUnit);
            anotherView.MoveTo(new Vector3(5, 0, 5));
        }
    }
}
