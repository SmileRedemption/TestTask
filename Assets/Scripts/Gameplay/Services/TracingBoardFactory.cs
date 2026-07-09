using Cysharp.Threading.Tasks;
using Gameplay.Views;
using Infrastructure.AssetManagement;
using Services.StaticData;
using StaticData.Tracing;
using UnityEngine;

namespace Gameplay.Services
{
    public sealed class TracingBoardFactory
    {
        private const int MaxStrokes = 4;
        private const int DotPoolSize = 32;

        private const int SilhouetteOrder = 0;
        private const int TrailOrder = 10;
        private const int DotOrder = 20;
        private const int StarOrder = 21;
        private const int MascotOrder = 30;
        private const int FingerOrder = 40;

        private readonly IAssetProvider _assetProvider;
        private readonly IStaticDataService _staticDataService;

        public TracingBoardFactory(IAssetProvider assetProvider, IStaticDataService staticDataService)
        {
            _assetProvider = assetProvider;
            _staticDataService = staticDataService;
        }

        public async UniTask<TracingBoard> CreateAsync()
        {
            TracingStaticData config = _staticDataService.TracingStaticData;

            Sprite starSprite = await _assetProvider.Load<Sprite>(AssetKeys.Sprites.Star);
            Sprite mascotSprite = await _assetProvider.Load<Sprite>(AssetKeys.Sprites.Mascot);
            Sprite fingerSprite = await _assetProvider.Load<Sprite>(AssetKeys.Sprites.FingerHint);

            var root = new GameObject("TracingBoard").transform;

            var board = new TracingBoard
            {
                Root = root,
                Silhouette = CreateSpriteObject(root, "Silhouette", null, SilhouetteOrder, active: true),
            };

            Material spriteMaterial = board.Silhouette.sharedMaterial;

            board.Trails = new LineRenderer[MaxStrokes];
            for (int i = 0; i < MaxStrokes; i++)
                board.Trails[i] = CreateTrail(root, i, spriteMaterial, config.TrailWidth);

            Sprite dotSprite = CreateDotSprite();
            board.Dots = new SpriteRenderer[DotPoolSize];
            for (int i = 0; i < DotPoolSize; i++)
                board.Dots[i] = CreateSpriteObject(root, "RouteDot", dotSprite, DotOrder, active: false);

            board.Star = CreateSpriteObject(root, "RouteStar", starSprite, StarOrder, active: false);
            board.Mascot = CreateSpriteObject(root, "Mascot", mascotSprite, MascotOrder, active: false);
            board.FingerHint = CreateSpriteObject(root, "FingerHint", fingerSprite, FingerOrder, active: false);

            float mascotScale = config.MascotSize / Mathf.Max(mascotSprite.bounds.size.y, 0.0001f);
            board.Mascot.transform.localScale = Vector3.one * mascotScale;

            return board;
        }

        private static SpriteRenderer CreateSpriteObject(
            Transform parent, string name, Sprite sprite, int sortingOrder, bool active)
        {
            var gameObject = new GameObject(name);
            gameObject.transform.SetParent(parent, false);

            var renderer = gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;

            gameObject.SetActive(active);
            return renderer;
        }

        private static LineRenderer CreateTrail(Transform parent, int index, Material material, float width)
        {
            var gameObject = new GameObject($"Trail_{index}");
            gameObject.transform.SetParent(parent, false);

            var line = gameObject.AddComponent<LineRenderer>();
            line.material = material;
            line.useWorldSpace = true;
            line.startWidth = width;
            line.endWidth = width;
            line.numCapVertices = 8;
            line.numCornerVertices = 8;
            line.textureMode = LineTextureMode.Stretch;
            line.sortingOrder = TrailOrder;
            line.positionCount = 0;
            line.enabled = false;

            return line;
        }

        private static Sprite CreateDotSprite()
        {
            const int size = 64;

            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "RouteDot",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };

            float center = (size - 1) * 0.5f;
            float radius = size * 0.5f - 1.5f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Mathf.Sqrt((x - center) * (x - center) + (y - center) * (y - center));
                    float alpha = Mathf.Clamp01(radius - distance);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply(false, true);

            return Sprite.Create(
                texture,
                new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f),
                pixelsPerUnit: size);
        }
    }
}
