using System;
using UnityEngine;

namespace StaticData.Tracing
{
    [CreateAssetMenu(menuName = "TestTask/Tracing Figure", fileName = "figure_")]
    public class TracingFigureData : ScriptableObject
    {
        public string SilhouetteSpriteKey;
        public TracingStrokeData[] Strokes = Array.Empty<TracingStrokeData>();

        public FigureConfig ToConfig() =>
            new FigureConfig
            {
                Key = name,
                SilhouetteSpriteKey = SilhouetteSpriteKey,
                Strokes = Strokes
            };

        public void ApplyConfig(FigureConfig config)
        {
            SilhouetteSpriteKey = config.SilhouetteSpriteKey;
            Strokes = config.Strokes ?? Array.Empty<TracingStrokeData>();
        }
    }

    [Serializable]
    public class TracingStrokeData
    {
        public Vector2[] Points = Array.Empty<Vector2>();
    }
}
