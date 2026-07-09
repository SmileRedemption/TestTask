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
    public class CategoryRowView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private RectTransform _platesContainer;

        private readonly List<LevelPlateView> _plates = new();
        private IUIFactory _uiFactory;

        public event Action<LevelId> OnLevelPlateClicked;

        [Inject]
        private void Construct(IUIFactory uiFactory)
        {
            _uiFactory = uiFactory;
        }

        public async UniTask InitializeAsync(CategoryViewData categoryViewData, Sprite categoryIcon)
        {
            _title.text = categoryViewData.Title;

            foreach (LevelPlateViewData levelData in categoryViewData.Levels)
            {
                LevelPlateView plate = await _uiFactory.CreateLevelPlateView(_platesContainer);
                plate.Initialize(levelData, categoryIcon);
                plate.Clicked += OnPlateClicked;
                _plates.Add(plate);
            }
        }

        private void OnDestroy()
        {
            foreach (LevelPlateView plate in _plates)
                plate.Clicked -= OnPlateClicked;
        }

        private void OnPlateClicked(LevelId levelId) =>
            OnLevelPlateClicked?.Invoke(levelId);
    }
}
