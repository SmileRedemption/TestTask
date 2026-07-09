using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Infrastructure.StateMachine.States;
using Infrastructure.States.GameStates;
using Infrastructure.States.Interfaces;

namespace Infrastructure.States.TransitionFlow
{
    public class GameStateTransitionFlow : IStateTransitionFlow
    {
        private readonly IStateMachine _stateMachine;

        public GameStateTransitionFlow(IStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }

        public UniTask EnterBootstrap() => _stateMachine.Enter<BootstrapState>();
        public UniTask EnterGameLoading() => _stateMachine.Enter<GameLoadingState>();
        public UniTask EnterGameMenuState() => _stateMachine.Enter<GameMenuState>();
        public UniTask EnterGamePlayState() => _stateMachine.Enter<GameplayState>();
    }
}
