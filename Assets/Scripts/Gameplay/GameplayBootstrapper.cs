using Cysharp.Threading.Tasks;
using Gameplay.States;
using Infrastructure.States.Factory;
using Zenject;

namespace Gameplay
{
    public class GameplayBootstrapper : IInitializable
    {
        private readonly GameplaySceneStateMachine _stateMachine;
        private readonly StatesFactory _statesFactory;

        public GameplayBootstrapper(GameplaySceneStateMachine stateMachine, StatesFactory statesFactory)
        {
            _stateMachine = stateMachine;
            _statesFactory = statesFactory;
        }

        public void Initialize()
        {
            _stateMachine.RegisterState(_statesFactory.Create<BootGameplayState>());
            _stateMachine.RegisterState(_statesFactory.Create<LevelIntroState>());
            _stateMachine.RegisterState(_statesFactory.Create<TracingState>());
            _stateMachine.RegisterState(_statesFactory.Create<LevelCompleteState>());

            _stateMachine.Enter<BootGameplayState>().Forget();
        }
    }
}
