using Gameplay.Core;
using UnityEngine;

namespace Gameplay.Views
{
    public sealed class TraceTrailView
    {
        private const int MaxVertices = 64;

        private readonly LineRenderer[] _lines;
        private readonly Vector3[] _positionsBuffer = new Vector3[MaxVertices];

        private LineRenderer _activeLine;
        private StrokePath _activePath;

        public TraceTrailView(LineRenderer[] lines)
        {
            _lines = lines;
        }

        public void ResetAll()
        {
            foreach (LineRenderer line in _lines)
            {
                line.positionCount = 0;
                line.enabled = false;
            }

            _activeLine = null;
            _activePath = null;
        }

        public void SetColor(Color color)
        {
            foreach (LineRenderer line in _lines)
            {
                line.startColor = color;
                line.endColor = color;
            }
        }

        public void SetWidth(float width)
        {
            foreach (LineRenderer line in _lines)
            {
                line.startWidth = width;
                line.endWidth = width;
            }
        }

        public void BeginStroke(int strokeIndex, StrokePath path)
        {
            _activeLine = _lines[strokeIndex];
            _activePath = path;
            _activeLine.enabled = true;
            _activeLine.positionCount = 0;
        }

        public void SetProgress(float s)
        {
            if (_activeLine == null || _activePath == null || s <= 0f)
                return;

            int vertexCount = 0;

            for (int i = 0; i < _activePath.PointCount && vertexCount < MaxVertices - 1; i++)
            {
                if (_activePath.GetVertexArcLength(i) >= s)
                    break;

                Vector2 vertex = _activePath.GetVertex(i);
                _positionsBuffer[vertexCount++] = new Vector3(vertex.x, vertex.y, 0f);
            }

            Vector2 tip = _activePath.GetPoint(s);
            _positionsBuffer[vertexCount++] = new Vector3(tip.x, tip.y, 0f);

            _activeLine.positionCount = vertexCount;
            for (int i = 0; i < vertexCount; i++)
                _activeLine.SetPosition(i, _positionsBuffer[i]);
        }
    }
}
