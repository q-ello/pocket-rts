using Game.Core.Services;
using Game.Presentation.Input;
using Zenject;

namespace Infrastructure.Installers
{
    public class GameInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<CombatService>().AsSingle();
            Container.Bind<SelectionService>().AsSingle();
            Container.Bind<MovementService>().AsSingle();
            
            Container.Bind<InputLogic>().AsSingle();
        }
    }
}