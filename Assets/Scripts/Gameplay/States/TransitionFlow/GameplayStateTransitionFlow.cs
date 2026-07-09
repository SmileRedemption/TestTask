using Cysharp.Threading.Tasks;
using Gameplay.States.Interfaces;
using Infrastructure.States.Interfaces;

namespace Gameplay.States.TransitionFlow
{
    public class GameplayStateTransitionFlow : IGameplayStateTransitionFlow
    {
        private readonly IStateMachine _stateMachine;

        public GameplayStateTransitionFlow(IStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }

        public UniTask EnterLevelIntro() => _stateMachine.Enter<LevelIntroState>();
        public UniTask EnterTracing() => _stateMachine.Enter<TracingState>();
        public UniTask EnterLevelComplete() => _stateMachine.Enter<LevelCompleteState>();
    }
}
