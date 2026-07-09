using UnityEngine;

namespace Gameplay.Views
{
    [RequireComponent(typeof(SpriteRenderer))]
    [ExecuteAlways]
    public class BackgroundFitter : MonoBehaviour
    {
        [SerializeField] private Camera _camera;

        private SpriteRenderer _renderer;
        private int _lastWidth;
        private int _lastHeight;

        private void Awake() =>
            _renderer = GetComponent<SpriteRenderer>();

        private void LateUpdate()
        {
            if (Screen.width == _lastWidth && Screen.height == _lastHeight)
                return;

            Fit();
        }

        private void Fit()
        {
            if (_camera == null || _renderer == null || _renderer.sprite == null)
                return;

            _lastWidth = Screen.width;
            _lastHeight = Screen.height;

            float worldHeight = _camera.orthographicSize * 2f;
            float worldWidth = worldHeight * _camera.aspect;

            Vector2 spriteSize = _renderer.sprite.bounds.size;
            transform.localScale = new Vector3(worldWidth / spriteSize.x, worldHeight / spriteSize.y, 1f);
        }
    }
}
