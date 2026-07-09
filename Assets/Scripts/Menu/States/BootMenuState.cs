using Cysharp.Threading.Tasks;
using Infrastructure.States.Interfaces;

namespace Menu.States
{
    public class BootMenuState : IState
    {
        private readonly MenuPresenter _menuPresenter;

        public BootMenuState(MenuPresenter menuPresenter)
        {
            _menuPresenter = menuPresenter;
        }

        public async UniTask Enter()
        {
            await _menuPresenter.InitializeAsync();
        }
        
        public UniTask Exit()
        { 
            _menuPresenter.Dispose();
            return UniTask.CompletedTask;   
        }
    }
}