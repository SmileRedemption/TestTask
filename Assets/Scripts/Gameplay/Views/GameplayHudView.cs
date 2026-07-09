using System;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Views
{
    public class GameplayHudView : MonoBehaviour
    {
        [SerializeField] private Button _homeButton;

        public event Action HomeClicked;

        private void Awake() =>
            _homeButton.onClick.AddListener(OnHomeButtonClicked);

        private void OnDestroy() =>
            _homeButton.onClick.RemoveListener(OnHomeButtonClicked);

        private void OnHomeButtonClicked() =>
            HomeClicked?.Invoke();
    }
}
