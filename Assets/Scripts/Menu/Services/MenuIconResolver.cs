using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Infrastructure.AssetManagement;
using UnityEngine;

namespace Menu.Services
{
    public class MenuIconResolver : IMenuIconResolver
    {
        private readonly IAssetProvider _assetProvider;

        public MenuIconResolver(IAssetProvider assetProvider)
        {
            _assetProvider = assetProvider;
        }

        public UniTask<Sprite> ResolveAsync(string iconKey) =>
            _assetProvider.Load<Sprite>(iconKey);

        public async UniTask<IReadOnlyDictionary<string, Sprite>> ResolveAllAsync(IEnumerable<string> iconKeys)
        {
            var uniqueKeys = iconKeys.Distinct().ToList();
            var icons = new Dictionary<string, Sprite>(uniqueKeys.Count);

            Sprite[] sprites = await _assetProvider.LoadAll<Sprite>(uniqueKeys);

            for (int i = 0; i < uniqueKeys.Count; i++)
                icons[uniqueKeys[i]] = sprites[i];

            return icons;
        }
    }
}
