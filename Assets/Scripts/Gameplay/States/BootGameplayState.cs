using Cysharp.Threading.Tasks;
using Gameplay.Services;
using Gameplay.States.Interfaces;
using Infrastructure.States.Interfaces;

namespace Gameplay.States
{
    public class BootGameplayState : IState
    {
        private readonly TracingPresenter _presenter;
        private readonly IGameplayStateTransitionFlow _transitionFlow;
        private readonly ICameraProvider _cameraProvider;

        public BootGameplayState(TracingPresenter presenter, IGameplayStateTransitionFlow transitionFlow, ICameraProvider cameraProvider)
        {
            _presenter = presenter;
            _transitionFlow = transitionFlow;
            _cameraProvider = cameraProvider;
        }

        public async UniTask Enter()
        {
            await _cameraProvider.Initialize();
            await _presenter.InitializeAsync();
            await _transitionFlow.EnterLevelIntro();
        }

        public UniTask Exit() =>
            UniTask.CompletedTask;
    }
}
