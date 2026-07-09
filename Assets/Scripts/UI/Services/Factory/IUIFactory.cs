using Cysharp.Threading.Tasks;
using UI.Menu;
using UnityEngine;

namespace UI.Services.Factory
{
    public interface IUIFactory
    {
        UniTask<MenuView> CreateMenuView(Transform parent = null);
        UniTask<CategoryRowView> CreateCategoryRowView(Transform parent = null);
        UniTask<LevelPlateView> CreateLevelPlateView(Transform parent = null);
    }
}