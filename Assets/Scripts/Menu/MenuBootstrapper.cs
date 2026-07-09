using Cysharp.Threading.Tasks;
using Infrastructure.States.Factory;
using Menu.States;
using Zenject;

namespace Menu
{
    public class MenuBootstrapper : IInitializable
    {
        private readonly MenuSceneStateMachine _menuSceneStateMachine;
        private readonly StatesFactory _statesFactory;

        public MenuBootstrapper(MenuSceneStateMachine menuSceneStateMachine, StatesFactory statesFactory)
        {
            _menuSceneStateMachine = menuSceneStateMachine;
            _statesFactory = statesFactory;
        }

        public void Initialize()
        {
            _menuSceneStateMachine.RegisterState(_statesFactory.Create<BootMenuState>());
            
            _menuSceneStateMachine.Enter<BootMenuState>().Forget();
        }
    }
}