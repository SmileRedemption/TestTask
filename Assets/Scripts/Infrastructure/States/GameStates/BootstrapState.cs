using Cysharp.Threading.Tasks;
using Infrastructure.AssetManagement;
using Infrastructure.States.Interfaces;
using Services.StaticData;

namespace Infrastructure.States.GameStates
{
    public class BootstrapState : IState
    {
        private readonly IAssetProvider _assetProvider;
        private readonly IStateTransitionFlow _stateTransitionFlow;
        private readonly IStaticDataService _staticDataService;

        public BootstrapState(
            IAssetProvider assetProvider,
            IStateTransitionFlow stateTransitionFlow,
            IStaticDataService staticDataService)
        {
            _assetProvider = assetProvider;
            _stateTransitionFlow = stateTransitionFlow;
            _staticDataService = staticDataService;
        }

        public async UniTask Enter()
        {
            await InitServices();
            
            _stateTransitionFlow.EnterGameLoading().Forget();
        }

        private async UniTask InitServices()
        {
            await _assetProvider.InitializeAsync();
            await _assetProvider.WarmupAssetsByLabel(AssetLabels.Configs);
            await _staticDataService.InitializeAsync();
        }

        public UniTask Exit() =>
            UniTask.CompletedTask;
    }
}
