using Gameplay.Core;
using UnityEngine;

namespace Gameplay.Views
{
    public sealed class FingerHintView
    {
        private static readonly Vector2 FingertipOffset = new(0.32f, -0.38f);

        private readonly SpriteRenderer _renderer;
        private readonly Transform _transform;
        private readonly float _speed;
        private readonly Vector2 _worldOffset;

        private StrokePath _path;
        private float _distance;

        public bool IsVisible { get; private set; }

        public FingerHintView(SpriteRenderer renderer, float size, float speed)
        {
            _renderer = renderer;
            _transform = renderer.transform;
            _speed = speed;

            float scale = size / Mathf.Max(renderer.sprite.bounds.size.y, 0.0001f);
            _transform.localScale = Vector3.one * scale;

            _worldOffset = new Vector2(
                renderer.sprite.bounds.size.x * scale * FingertipOffset.x,
                renderer.sprite.bounds.size.y * scale * FingertipOffset.y);
        }

        public void Show(StrokePath path)
        {
            _path = path;
            _distance = 0f;
            IsVisible = true;
            ApplyPosition();
            _renderer.gameObject.SetActive(true);
        }

        public void Hide()
        {
            IsVisible = false;
            _renderer.gameObject.SetActive(false);
        }

        public void Tick(float deltaTime)
        {
            if (!IsVisible || _path == null)
                return;

            _distance += _speed * deltaTime;
            if (_distance > _path.Length)
                _distance = 0f;

            ApplyPosition();
        }

        private void ApplyPosition()
        {
            Vector2 point = _path.GetPoint(_distance);
            _transform.position = new Vector3(point.x + _worldOffset.x, point.y + _worldOffset.y, 0f);
        }
    }
}
