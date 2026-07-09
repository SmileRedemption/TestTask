using Gameplay.States;
using Gameplay.States.TransitionFlow;
using Infrastructure.States.Factory;
using Zenject;

namespace Gameplay.Installers
{
    public class GameplayStateMachineInstaller : Installer<GameplayStateMachineInstaller>
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<GameplayBootstrapper>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<GameplaySceneStateMachine>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameplayStateTransitionFlow>().AsSingle();
            Container.Bind<StatesFactory>().AsSingle();
        }
    }
}
