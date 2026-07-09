using UnityEngine;

namespace StaticData.Tracing
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public class TracingFigureAuthoring : MonoBehaviour
    {
        public TracingFigureData Figure;
        public Sprite SilhouetteSprite;

        [Tooltip("World height of the silhouette preview while authoring.")]
        public float PreviewHeight = 7.5f;

#if UNITY_EDITOR
        private SpriteRenderer _preview;

        private void Update()
        {
            if (Application.isPlaying)
                return;

            if (_preview == null)
            {
                _preview = GetComponent<SpriteRenderer>();
                if (_preview == null)
                    _preview = gameObject.AddComponent<SpriteRenderer>();
            }

            _preview.sprite = SilhouetteSprite;
            _preview.color = new Color(1f, 1f, 1f, 0.35f);

            if (SilhouetteSprite != null)
            {
                float scale = PreviewHeight / SilhouetteSprite.bounds.size.y;
                transform.localScale = new Vector3(scale, scale, 1f);
            }
        }
#endif
    }
}
