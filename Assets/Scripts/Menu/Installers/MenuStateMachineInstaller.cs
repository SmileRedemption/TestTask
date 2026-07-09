using Infrastructure.States.Factory;
using Menu.States;
using Zenject;

namespace Menu.Installers
{
    public class MenuStateMachineInstaller : Installer<MenuStateMachineInstaller>
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<MenuBootstrapper>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<MenuSceneStateMachine>().AsSingle();
            Container.Bind<StatesFactory>().AsSingle();
        }
    }
}