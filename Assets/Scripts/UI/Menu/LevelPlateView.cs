using System;
using Menu;
using Menu.Core;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Menu
{
    [RequireComponent(typeof(Button))]
    public class LevelPlateView : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _iconImage;

        private LevelId _id;

        public event Action<LevelId> Clicked;

        public void Initialize(LevelPlateViewData data, Sprite icon)
        {
            _id = data.Id;
            Render(icon, data.IconColor);
        }

        public void Render(Sprite icon, Color iconColor)
        {
            _iconImage.sprite = icon;
            _iconImage.color = iconColor;
        }

        private void Awake() =>
            _button.onClick.AddListener(RaiseClicked);

        private void OnDestroy() =>
            _button.onClick.RemoveListener(RaiseClicked);

        private void RaiseClicked() =>
            Clicked?.Invoke(_id);
    }
}
