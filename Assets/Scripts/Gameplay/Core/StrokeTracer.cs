using UnityEngine;

namespace Gameplay.Core
{
    public sealed class StrokeTracer
    {
        private StrokePath _path;
        private float _corridorRadius;
        private float _advanceWindow;
        private float _completionTolerance;

        public float Progress { get; private set; }
        public bool IsCompleted { get; private set; }

        public void Begin(StrokePath path, float corridorWidth, float advanceWindow, float completionTolerance)
        {
            _path = path;
            _corridorRadius = corridorWidth * 0.5f;
            _advanceWindow = advanceWindow;
            _completionTolerance = completionTolerance;

            Progress = 0f;
            IsCompleted = false;
        }

        public bool TryAdvance(Vector2 fingerPosition)
        {
            if (IsCompleted || _path == null)
                return false;

            float s = _path.ProjectInWindow(
                fingerPosition,
                Progress,
                backWindow: _corridorRadius,
                forwardWindow: _advanceWindow,
                out float distance);

            if (distance > _corridorRadius)
                return false;

            if (s <= Progress)
                return false;

            Progress = s;

            if (Progress >= _path.Length - _completionTolerance)
            {
                Progress = _path.Length;
                IsCompleted = true;
            }

            return true;
        }
    }
}
