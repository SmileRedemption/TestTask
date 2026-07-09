using UnityEngine;

namespace Gameplay.Views
{
    public sealed class MascotView
    {
        private readonly SpriteRenderer _renderer;
        private readonly Transform _transform;

        public MascotView(SpriteRenderer renderer)
        {
            _renderer = renderer;
            _transform = renderer.transform;
        }

        public void Show(Vector2 position)
        {
            SetPosition(position);
            _renderer.gameObject.SetActive(true);
        }

        public void Hide() =>
            _renderer.gameObject.SetActive(false);

        public void SetPosition(Vector2 position) =>
            _transform.position = new Vector3(position.x, position.y, 0f);
    }
}
