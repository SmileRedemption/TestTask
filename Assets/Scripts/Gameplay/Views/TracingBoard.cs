using UnityEngine;

namespace Gameplay.Views
{
    public sealed class TracingBoard
    {
        public Transform Root;
        public SpriteRenderer Silhouette;
        public LineRenderer[] Trails;
        public SpriteRenderer[] Dots;
        public SpriteRenderer Star;
        public SpriteRenderer Mascot;
        public SpriteRenderer FingerHint;
    }
}
