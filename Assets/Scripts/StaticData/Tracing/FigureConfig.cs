using System;

namespace StaticData.Tracing
{
    [Serializable]
    public class FigureConfig
    {
        public string Key;
        public string SilhouetteSpriteKey;
        public TracingStrokeData[] Strokes = Array.Empty<TracingStrokeData>();
    }
}
