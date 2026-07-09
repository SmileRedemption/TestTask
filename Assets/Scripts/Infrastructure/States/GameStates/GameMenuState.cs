using Cysharp.Threading.Tasks;
using Infrastructure.AssetManagement;
using Infrastructure.SceneManagement;
using Infrastructure.States.Interfaces;
using Infrastructure.UI.LoadingCurtain;

namespace Infrastructure.States.GameStates
{
    public class GameMenuState : IState
    {
        private readonly ILoadingCurtain _loadingCurtain;
        private readonly ISceneLoader _sceneLoader;
        private readonly IAssetProvider _assetProvider;

        public GameMenuState(ILoadingCurtain loadingCurtain, ISceneLoader sceneLoader, IAssetProvider assetProvider)
        {
            _loadingCurtain = loadingCurtain;
            _sceneLoader = sceneLoader;
            _assetProvider = assetProvider;
        }

        public async UniTask Enter()
        {
            _loadingCurtain.Show();

            await _assetProvider.WarmupAssetsByLabel(AssetLabels.GameHubState);
            await _sceneLoader.Load(InfrastructureAssetPath.MenuScene);
            
            _loadingCurtain.Hide();
        }

        public async UniTask Exit()
        {
            _loadingCurtain.Show();
            await _assetProvider.ReleaseAssetsByLabel(AssetLabels.GameHubState);
        }
    }
}