using Cysharp.Threading.Tasks;
using Gameplay.States.Interfaces;
using Infrastructure.States.Interfaces;

namespace Gameplay.States
{
    public class TracingState : IState
    {
        private readonly TracingPresenter _presenter;
        private readonly IGameplayStateTransitionFlow _transitionFlow;

        public TracingState(TracingPresenter presenter, IGameplayStateTransitionFlow transitionFlow)
        {
            _presenter = presenter;
            _transitionFlow = transitionFlow;
        }

        public UniTask Enter()
        {
            _presenter.LevelCompleted += OnLevelCompleted;
            _presenter.StartTracing();
            return UniTask.CompletedTask;
        }

        public UniTask Exit()
        {
            _presenter.LevelCompleted -= OnLevelCompleted;
            _presenter.StopTracing();
            return UniTask.CompletedTask;
        }

        private void OnLevelCompleted() =>
            _transitionFlow.EnterLevelComplete().Forget();
    }
}
