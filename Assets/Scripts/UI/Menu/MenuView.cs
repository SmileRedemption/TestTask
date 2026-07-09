using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Menu;
using Menu.Core;
using TMPro;
using UI.Services.Factory;
using UnityEngine;
using Zenject;

namespace UI.Menu
{
    public class MenuView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _header;
        [SerializeField] private RectTransform _categoriesContainer;

        private readonly List<CategoryRowView> _categoryRowViews = new();
        private IUIFactory _uiFactory;

        public event Action<LevelId> OnLevelClicked;

        [Inject]
        private void Construct(IUIFactory uiFactory)
        {
            _uiFactory = uiFactory;
        }

        public async UniTask InitializeAsync(
            MenuViewData viewData,
            IReadOnlyDictionary<string, Sprite> icons)
        {
            _header.text = viewData.Title;

            foreach (CategoryViewData categoryViewData in viewData.Categories)
                await BuildCategory(categoryViewData, icons[categoryViewData.IconKey]);
        }

        public void Dispose()
        {
            foreach (CategoryRowView categoryRowView in _categoryRowViews)
                categoryRowView.OnLevelPlateClicked -= OnLevelPlateClicked;
        }

        private async UniTask BuildCategory(CategoryViewData categoryViewData, Sprite categoryIcon)
        {
            CategoryRowView categoryRow = await _uiFactory.CreateCategoryRowView(_categoriesContainer);
            _categoryRowViews.Add(categoryRow);
            await categoryRow.InitializeAsync(categoryViewData, categoryIcon);
            categoryRow.OnLevelPlateClicked += OnLevelPlateClicked;
        }

        private void OnLevelPlateClicked(LevelId levelId) =>
            OnLevelClicked?.Invoke(levelId);
    }
}
