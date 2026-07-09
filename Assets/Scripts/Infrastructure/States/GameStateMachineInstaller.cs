using Infrastructure.States.Factory;
using Infrastructure.States.TransitionFlow;
using Zenject;

namespace Infrastructure.States
{
    public class GameStateMachineInstaller : Installer<GameStateMachineInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<StatesFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameStateMachine>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameStateTransitionFlow>().AsSingle();
        }
    }
}