using Cysharp.Threading.Tasks;
using Infrastructure.AssetManagement;
using UI.Menu;
using UnityEngine;
using Zenject;

namespace UI.Services.Factory
{
    public class UIFactory : IUIFactory
    {
        private readonly IAssetProvider _assetProvider;
        private readonly IInstantiator _instantiator;

        public UIFactory(IAssetProvider assetProvider, IInstantiator instantiator)
        {
            _assetProvider = assetProvider;
            _instantiator = instantiator;
        }

        public async UniTask<MenuView> CreateMenuView(Transform parent = null)
        {
            GameObject prefab = await _assetProvider.Load<GameObject>(AssetKeys.UI.MenuCanvas);
            return _instantiator.InstantiatePrefabForComponent<MenuView>(prefab, parent);
        }

        public async UniTask<CategoryRowView> CreateCategoryRowView(Transform parent = null)
        {
            GameObject prefab = await _assetProvider.Load<GameObject>(AssetKeys.UI.CategoryRow);
            return _instantiator.InstantiatePrefabForComponent<CategoryRowView>(prefab, parent);
        }

        public async UniTask<LevelPlateView> CreateLevelPlateView(Transform parent = null)
        {
            GameObject prefab = await _assetProvider.Load<GameObject>(AssetKeys.UI.LevelPlate);
            return _instantiator.InstantiatePrefabForComponent<LevelPlateView>(prefab, parent);
        }
    }
}
