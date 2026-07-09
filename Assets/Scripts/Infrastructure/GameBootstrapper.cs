using Cysharp.Threading.Tasks;
using Infrastructure.StateMachine.States;
using Infrastructure.States;
using Infrastructure.States.Factory;
using Infrastructure.States.GameStates;
using UnityEngine;
using Zenject;

namespace Infrastructure
{
    public class GameBootstrapper : MonoBehaviour
    {
        private GameStateMachine _gameStateMachine;
        private StatesFactory _statesFactory;

        [Inject]
        private void Construct(GameStateMachine gameStateMachine, StatesFactory statesFactory)
        {
            _gameStateMachine = gameStateMachine;
            _statesFactory = statesFactory;
        }

        private void Start()
        {
            _gameStateMachine.RegisterState(_statesFactory.Create<BootstrapState>());
            _gameStateMachine.RegisterState(_statesFactory.Create<GameLoadingState>());
            _gameStateMachine.RegisterState(_statesFactory.Create<GameMenuState>());
            _gameStateMachine.RegisterState(_statesFactory.Create<GameplayState>());
            
            _gameStateMachine.Enter<BootstrapState>().Forget();
        }
    }
}