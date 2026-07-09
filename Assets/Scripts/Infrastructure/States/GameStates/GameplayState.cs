
using Cysharp.Threading.Tasks;
using Infrastructure.AssetManagement;
using Infrastructure.SceneManagement;
using Infrastructure.States.Interfaces;
using Infrastructure.UI.LoadingCurtain;
using Services.Audio;

namespace Infrastructure.States.GameStates
{
    public class GameplayState : IState
    {
        private readonly ILoadingCurtain _loadingCurtain;
        private readonly ISceneLoader _sceneLoader;
        private readonly IAssetProvider _assetProvider;
        private readonly IAudioService _audioService;

        public GameplayState(
            ILoadingCurtain loadingCurtain,
            ISceneLoader sceneLoader,
            IAssetProvider assetProvider,
            IAudioService audioService)
        {
            _loadingCurtain = loadingCurtain;
            _sceneLoader = sceneLoader;
            _assetProvider = assetProvider;
            _audioService = audioService;
        }

        public async UniTask Enter()
        {
            _loadingCurtain.Show();
            await _assetProvider.WarmupAssetsByLabel(AssetLabels.GameplayState);
            await _sceneLoader.Load(InfrastructureAssetPath.GameplayScene);
            _loadingCurtain.Hide();
        }

        public async UniTask Exit()
        {
            _audioService.StopVoice();
            _loadingCurtain.Show();
            await _assetProvider.ReleaseAssetsByLabel(AssetLabels.GameplayState);
        }
    }
}