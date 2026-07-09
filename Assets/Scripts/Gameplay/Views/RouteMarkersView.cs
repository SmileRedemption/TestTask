using Gameplay.Core;
using StaticData.Tracing;
using UnityEngine;

namespace Gameplay.Views
{
    public sealed class RouteMarkersView
    {
        private readonly SpriteRenderer[] _dots;
        private readonly SpriteRenderer _star;
        private readonly TracingStaticData _config;

        private int _activeDotCount;
        private float _elapsed;
        private bool _visible;
        private float _starBaseScale;

        public RouteMarkersView(SpriteRenderer[] dots, SpriteRenderer star, TracingStaticData config)
        {
            _dots = dots;
            _star = star;
            _config = config;
        }

        public void Show(StrokePath path)
        {
            float starClearance = _config.MarkerSpacing * 0.6f;
            float maxDotArc = path.Length - starClearance;

            _activeDotCount = 0;

            for (float s = _config.MarkerSpacing; s <= maxDotArc && _activeDotCount < _dots.Length; s += _config.MarkerSpacing)
            {
                SpriteRenderer dot = _dots[_activeDotCount++];
                Vector2 point = path.GetPoint(s);
                dot.transform.position = new Vector3(point.x, point.y, 0f);
                dot.transform.localScale = Vector3.one * _config.MarkerSize;
                SetAlpha(dot, 0f);
                dot.gameObject.SetActive(true);
            }

            Vector2 end = path.EndPoint;
            _star.transform.position = new Vector3(end.x, end.y, 0f);
            _starBaseScale = _config.StarSize / Mathf.Max(_star.sprite.bounds.size.y, 0.0001f);
            _star.transform.localScale = Vector3.one * _starBaseScale;
            SetAlpha(_star, 0f);
            _star.gameObject.SetActive(true);

            _elapsed = 0f;
            _visible = true;
        }

        public void Hide()
        {
            _visible = false;

            for (int i = 0; i < _dots.Length; i++)
                _dots[i].gameObject.SetActive(false);

            _star.gameObject.SetActive(false);
        }

        public void Tick(float deltaTime)
        {
            if (!_visible)
                return;

            _elapsed += deltaTime;

            for (int i = 0; i < _activeDotCount; i++)
                SetAlpha(_dots[i], FadeAlpha(i));

            SetAlpha(_star, FadeAlpha(_activeDotCount));

            float pulse = 1f + 0.08f * Mathf.Sin(_elapsed * 4f);
            _star.transform.localScale = Vector3.one * (_starBaseScale * pulse);
        }

        private float FadeAlpha(int elementIndex)
        {
            float startTime = elementIndex * _config.MarkerAppearInterval;
            return Mathf.Clamp01((_elapsed - startTime) / _config.RouteFadeDuration);
        }

        private static void SetAlpha(SpriteRenderer renderer, float alpha)
        {
            Color color = renderer.color;
            color.a = alpha;
            renderer.color = color;
        }
    }
}
