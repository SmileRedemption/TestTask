using System;
using StaticData.Tracing;
using UnityEngine;

namespace Gameplay.Core
{
    public sealed class StrokePath
    {
        private Vector2[] _points = Array.Empty<Vector2>();
        private float[] _cumulativeLengths = Array.Empty<float>();
        private int _pointCount;

        public int PointCount => _pointCount;
        public float Length { get; private set; }

        public Vector2 StartPoint => _points[0];
        public Vector2 EndPoint => _points[_pointCount - 1];

        public void Build(TracingStrokeData stroke, Rect figureRect)
        {
            Vector2[] source = stroke.Points;
            EnsureCapacity(source.Length);
            _pointCount = source.Length;

            for (int i = 0; i < _pointCount; i++)
            {
                Vector2 normalized = source[i];
                _points[i] = new Vector2(
                    figureRect.xMin + normalized.x * figureRect.width,
                    figureRect.yMin + normalized.y * figureRect.height);
            }

            _cumulativeLengths[0] = 0f;
            for (int i = 1; i < _pointCount; i++)
                _cumulativeLengths[i] = _cumulativeLengths[i - 1] + Vector2.Distance(_points[i - 1], _points[i]);

            Length = _cumulativeLengths[_pointCount - 1];
        }

        public Vector2 GetVertex(int index) => _points[index];

        public float GetVertexArcLength(int index) => _cumulativeLengths[index];

        public Vector2 GetPoint(float s)
        {
            if (s <= 0f)
                return _points[0];
            if (s >= Length)
                return _points[_pointCount - 1];

            int segment = FindSegment(s);
            float segmentStart = _cumulativeLengths[segment];
            float segmentLength = _cumulativeLengths[segment + 1] - segmentStart;
            float t = segmentLength > 0f ? (s - segmentStart) / segmentLength : 0f;

            return Vector2.LerpUnclamped(_points[segment], _points[segment + 1], t);
        }

        public float ProjectInWindow(Vector2 position, float fromS, float backWindow, float forwardWindow,
            out float distance)
        {
            float windowMin = Mathf.Max(0f, fromS - backWindow);
            float windowMax = Mathf.Min(Length, fromS + forwardWindow);

            float bestS = windowMin;
            float bestSqrDistance = float.MaxValue;

            for (int i = 0; i < _pointCount - 1; i++)
            {
                float segmentStart = _cumulativeLengths[i];
                float segmentEnd = _cumulativeLengths[i + 1];

                if (segmentEnd < windowMin || segmentStart > windowMax)
                    continue;

                float segmentLength = segmentEnd - segmentStart;
                if (segmentLength <= 0f)
                    continue;

                Vector2 a = _points[i];
                Vector2 b = _points[i + 1];
                Vector2 ab = b - a;

                float t = Vector2.Dot(position - a, ab) / ab.sqrMagnitude;

                float tMin = Mathf.Max(0f, (windowMin - segmentStart) / segmentLength);
                float tMax = Mathf.Min(1f, (windowMax - segmentStart) / segmentLength);
                t = Mathf.Clamp(t, tMin, tMax);

                Vector2 candidate = a + ab * t;
                float sqrDistance = (candidate - position).sqrMagnitude;

                if (sqrDistance < bestSqrDistance)
                {
                    bestSqrDistance = sqrDistance;
                    bestS = segmentStart + segmentLength * t;
                }
            }

            distance = bestSqrDistance < float.MaxValue ? Mathf.Sqrt(bestSqrDistance) : float.MaxValue;
            return bestS;
        }

        private int FindSegment(float s)
        {
            for (int i = 1; i < _pointCount; i++)
            {
                if (_cumulativeLengths[i] >= s)
                    return i - 1;
            }

            return _pointCount - 2;
        }

        private void EnsureCapacity(int count)
        {
            if (_points.Length >= count)
                return;

            _points = new Vector2[count];
            _cumulativeLengths = new float[count];
        }
    }
}
