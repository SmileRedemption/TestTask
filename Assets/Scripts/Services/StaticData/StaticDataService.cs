using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Infrastructure.AssetManagement;
using StaticData.Menu;
using StaticData.Tracing;
using UnityEngine;

namespace Services.StaticData
{
    public class StaticDataService : IStaticDataService
    {
        private readonly IAssetProvider _assetProvider;
        private Dictionary<string, FigureConfig> _figuresByKey = new();

        public StaticDataService(IAssetProvider assetProvider)
        {
            _assetProvider = assetProvider;
        }

        public MenuStaticData MenuStaticData { get; private set; }
        public TracingStaticData TracingStaticData { get; private set; }

        public FigureConfig GetFigure(string key)
        {
            if (_figuresByKey.TryGetValue(key, out FigureConfig figure))
                return figure;

            throw new KeyNotFoundException($"Figure '{key}' was not found in figures_config.");
        }

        public async UniTask InitializeAsync()
        {
            if (MenuStaticData != null)
                return;

            MenuStaticData = await LoadConfig<MenuStaticData>(AssetKeys.Configs.Menu);
            TracingStaticData = await LoadConfig<TracingStaticData>(AssetKeys.Configs.Tracing);
            FiguresStaticData figuresStaticData = await LoadConfig<FiguresStaticData>(AssetKeys.Configs.Figures);
            _figuresByKey = figuresStaticData.Figures.ToDictionary(figure => figure.Key);
        }

        private async UniTask<TConfig> LoadConfig<TConfig>(string key)
        {
            TextAsset textAsset = await _assetProvider.Load<TextAsset>(key);
            return JsonUtility.FromJson<TConfig>(textAsset.text);
        }
    }
}
