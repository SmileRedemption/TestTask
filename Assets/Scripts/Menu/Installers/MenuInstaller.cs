using Infrastructure.States.Factory;
using Menu.Services;
using UI.Services.Factory;
using Zenject;

namespace Menu.Installers
{
    public class MenuInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            BindMenuStateMachine();
            BindPresenter();
            BindIconResolver();
            BindMapper();
            BindOverrideUIFactory();
        }

        private void BindOverrideUIFactory() => 
            Container
                .BindInterfacesAndSelfTo<UIFactory>()
                .AsSingle();

        private void BindIconResolver() => 
            Container
                .BindInterfacesTo<MenuIconResolver>()
                .AsSingle();
        
        private void BindMapper() => 
            Container
                .BindInterfacesAndSelfTo<MenuViewDataMapper>()
                .AsSingle();

        private void BindMenuStateMachine() => 
            MenuStateMachineInstaller.Install(Container);

        private void BindPresenter() => 
            Container.BindInterfacesAndSelfTo<MenuPresenter>().AsSingle();
    }
}
