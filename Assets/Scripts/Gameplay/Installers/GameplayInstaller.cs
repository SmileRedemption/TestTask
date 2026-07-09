using Gameplay.Services;
using Gameplay.Views;
using UnityEngine;
using Zenject;

namespace Gameplay.Installers
{
    public class GameplayInstaller : MonoInstaller
    {
        [SerializeField] private GameplayHudView _hudView;

        public override void InstallBindings()
        {
            BindSceneObjects();
            BindStateMachine();
            BindBoardFactory();
            BindInput();
            BindIdleHints();
            BindPresenter();
            BindCameraProvider();
        }

        private void BindCameraProvider() =>
            Container
                .BindInterfacesTo<CameraProvider>()
                .AsSingle();

        private void BindSceneObjects() => 
            Container
                .Bind<GameplayHudView>()
                .FromInstance(_hudView)
                .AsSingle();

        private void BindStateMachine() =>
            GameplayStateMachineInstaller.Install(Container);

        private void BindBoardFactory() =>
            Container.Bind<TracingBoardFactory>().AsSingle();

        private void BindInput() =>
            Container.BindInterfacesAndSelfTo<TracingInputRouter>().AsSingle();

        private void BindIdleHints() =>
            Container.BindInterfacesAndSelfTo<IdleHintController>().AsSingle();

        private void BindPresenter() =>
            Container.BindInterfacesAndSelfTo<TracingPresenter>().AsSingle();
    }
}
