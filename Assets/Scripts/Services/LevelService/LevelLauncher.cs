using Cysharp.Threading.Tasks;
using Infrastructure.States.Interfaces;
using Menu.Core;

namespace Services.LevelService
{
    public class LevelLauncher : ILevelLauncher
    {
        private readonly ILevelSession _levelSession;
        private readonly IStateTransitionFlow _stateTransitionFlow;

        private bool _isLaunching;

        public LevelLauncher(ILevelSession levelSession, IStateTransitionFlow stateTransitionFlow)
        {
            _levelSession = levelSession;
            _stateTransitionFlow = stateTransitionFlow;
        }

        public void Launch(LevelId levelId)
        {
            if (_isLaunching)
                return;

            _levelSession.Setup(levelId);
            LaunchAsync().Forget();
        }

        private async UniTask LaunchAsync()
        {
            _isLaunching = true;

            try
            {
                await _stateTransitionFlow.EnterGamePlayState();
            }
            finally
            {
                _isLaunching = false;
            }
        }
    }
}
