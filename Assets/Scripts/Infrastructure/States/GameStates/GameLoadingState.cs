using Cysharp.Threading.Tasks;
using Infrastructure.AssetManagement;
using Infrastructure.SceneManagement;
using Infrastructure.States.Interfaces;
using Infrastructure.UI.LoadingCurtain;

namespace Infrastructure.StateMachine.States
{
    public class GameLoadingState : IState
    {
        private readonly ILoadingCurtain _loadingCurtain;
        private readonly ISceneLoader _sceneLoader;
        private readonly IAssetProvider _assetProvider;
        private readonly IStateTransitionFlow _transitionFlow;

        public GameLoadingState(
            ILoadingCurtain loadingCurtain,
            ISceneLoader sceneLoader,
            IAssetProvider assetProvider,
            IStateTransitionFlow transitionFlow)
        {
            _loadingCurtain = loadingCurtain;
            _sceneLoader = sceneLoader;
            _assetProvider = assetProvider;
            _transitionFlow = transitionFlow;
        }

        public async UniTask Enter()
        {
            _loadingCurtain.Show();
            
            await _assetProvider.WarmupAssetsByLabel(AssetLabels.GameLoadingState);
            await _sceneLoader.Load(InfrastructureAssetPath.GameLoadingScene);
            await _transitionFlow.EnterGameMenuState();
            _loadingCurtain.Hide();
        }

        public async UniTask Exit()
        {
            _loadingCurtain.Show();
            
            await _assetProvider.ReleaseAssetsByLabel(AssetLabels.GameLoadingState);
        }
    }
}
