using UniRx;
using Unit = Game.Core.Models.Unit;

namespace Game.Core.Services
{
    public class SelectionService
    {
        public ReactiveProperty<Unit> SelectedUnit {get;} = new ReactiveProperty<Unit>(null);
        
        public void Select(Unit unit)
        {
            SelectedUnit.Value = unit;
        }
        
        public void Clear()
        {
            SelectedUnit.Value = null;
        }
    }
}
