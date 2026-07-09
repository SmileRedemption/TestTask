using UnityEngine;

namespace UI
{
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    public class SafeAreaFitter : MonoBehaviour
    {
        [SerializeField] private bool _applyLeft = true;
        [SerializeField] private bool _applyRight = true;
        [SerializeField] private bool _applyTop = true;
        [SerializeField] private bool _applyBottom = true;

        private RectTransform _rect;
        private Rect _lastSafeArea;
        private Vector2Int _lastScreen;

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
            Apply();
        }

        private void OnEnable() => Apply();

        private void Update()
        {
            if (Screen.safeArea != _lastSafeArea ||
                Screen.width != _lastScreen.x ||
                Screen.height != _lastScreen.y)
            {
                Apply();
            }
        }

        private void Apply()
        {
            if (_rect == null)
                _rect = GetComponent<RectTransform>();

            int width = Screen.width;
            int height = Screen.height;
            if (width == 0 || height == 0)
                return;

            Rect safe = Screen.safeArea;

            Vector2 min = safe.position;
            Vector2 max = safe.position + safe.size;

            if (!_applyLeft) min.x = 0;
            if (!_applyBottom) min.y = 0;
            if (!_applyRight) max.x = width;
            if (!_applyTop) max.y = height;

            min.x /= width;
            min.y /= height;
            max.x /= width;
            max.y /= height;

            _rect.anchorMin = min;
            _rect.anchorMax = max;
            _rect.offsetMin = Vector2.zero;
            _rect.offsetMax = Vector2.zero;

            _lastSafeArea = safe;
            _lastScreen = new Vector2Int(width, height);
        }
    }
}
