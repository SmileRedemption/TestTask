using Infrastructure.AssetManagement;
using Infrastructure.SceneManagement;
using Infrastructure.States;
using Infrastructure.UI.LoadingCurtain;
using Services.Audio;
using Services.LevelService;
using Services.StaticData;
using UI.Services.Factory;
using Zenject;

namespace Infrastructure.CompositionRoot
{
    public class ProjectInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            BindGameBootstrap();
            BindSceneLoader();
            BindLoadingCurtain();
            BindGameStateMachine();
            BindStaticDataService();
            BindAssetProvider();
            BindUIFactory();
            BindAudioService();
            BindLevelSession();
            BindLevelLauncher();
        }

        private void BindGameBootstrap() =>
            Container
                .Bind<GameBootstrapper>()
                .FromComponentInNewPrefabResource(InfrastructureAssetPath.GameBootstraper)
                .AsSingle()
                .NonLazy();

        private void BindSceneLoader() =>
            Container
                .BindInterfacesAndSelfTo<AddressableSceneLoader>()
                .AsSingle();

        private void BindLoadingCurtain() =>
            Container
                .BindInterfacesAndSelfTo<LoadingCurtain>()
                .FromComponentInNewPrefabResource(InfrastructureAssetPath.LoadingCurtainPath)
                .AsSingle();

        private void BindGameStateMachine() =>
            GameStateMachineInstaller.Install(Container);

        private void BindStaticDataService() =>
            Container.BindInterfacesAndSelfTo<StaticDataService>().AsSingle();

        private void BindAssetProvider() =>
            Container.BindInterfacesAndSelfTo<AssetProvider>().AsSingle();

        private void BindUIFactory() =>
            Container.BindInterfacesAndSelfTo<UIFactory>().AsSingle();

        private void BindAudioService() =>
            Container.BindInterfacesAndSelfTo<AudioService>().AsSingle();

        private void BindLevelSession() =>
            Container.Bind<ILevelSession>().To<LevelSession>().AsSingle();

        private void BindLevelLauncher() => 
            Container.Bind<ILevelLauncher>().To<LevelLauncher>().AsSingle();
    }
}