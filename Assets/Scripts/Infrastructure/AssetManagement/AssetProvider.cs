using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace Infrastructure.AssetManagement
{
    public class AssetProvider : IAssetProvider, IDisposable
    {
        private readonly Dictionary<string, AsyncOperationHandle> _assetHandles = new();
        private readonly Dictionary<string, AsyncOperationHandle> _labelHandles = new();

        public async UniTask InitializeAsync() =>
            await Addressables.InitializeAsync().ToUniTask();

        public async UniTask<TAsset> Load<TAsset>(string key) where TAsset : class
        {
            if (!_assetHandles.TryGetValue(key, out AsyncOperationHandle handle))
            {
                handle = Addressables.LoadAssetAsync<TAsset>(key);
                _assetHandles.Add(key, handle);
            }

            await handle.ToUniTask();

            if (handle.Status != AsyncOperationStatus.Succeeded)
                throw new InvalidOperationException($"Failed to load asset '{key}' as {typeof(TAsset).Name}.");

            return handle.Result as TAsset;
        }

        public async UniTask<TAsset> Load<TAsset>(AssetReference assetReference) where TAsset : class =>
            await Load<TAsset>(assetReference.AssetGUID);

        public async UniTask<List<string>> GetAssetsListByLabel(string label, Type type = null)
        {
            AsyncOperationHandle<IList<IResourceLocation>> operationHandle =
                Addressables.LoadResourceLocationsAsync(label, type);

            IList<IResourceLocation> locations = await operationHandle.ToUniTask();

            var assetKeys = new List<string>(locations.Count);

            foreach (IResourceLocation location in locations)
                assetKeys.Add(location.PrimaryKey);

            Addressables.Release(operationHandle);
            return assetKeys;
        }

        public async UniTask<TAsset[]> LoadAll<TAsset>(List<string> keys) where TAsset : class
        {
            var tasks = new List<UniTask<TAsset>>(keys.Count);

            foreach (string key in keys)
                tasks.Add(Load<TAsset>(key));

            return await UniTask.WhenAll(tasks);
        }

        public async UniTask WarmupAssetsByLabel(string label)
        {
            if (_labelHandles.TryGetValue(label, out AsyncOperationHandle existingHandle))
            {
                await existingHandle.ToUniTask();
                return;
            }

            List<string> assetKeys = await GetAssetsListByLabel(label);
            if (assetKeys.Count == 0)
                return;

            AsyncOperationHandle handle = Addressables.LoadAssetsAsync<object>(
                assetKeys,
                _ => { },
                Addressables.MergeMode.Union);

            _labelHandles[label] = handle;
            await handle.ToUniTask();

            if (handle.Status != AsyncOperationStatus.Succeeded)
                throw new InvalidOperationException($"Failed to warmup assets for label '{label}'.");
        }

        public async UniTask ReleaseAssetsByLabel(string label)
        {
            if (_labelHandles.Remove(label, out AsyncOperationHandle labelHandle))
                Addressables.Release(labelHandle);

            List<string> assetKeys = await GetAssetsListByLabel(label);

            foreach (string assetKey in assetKeys)
            {
                if (_assetHandles.Remove(assetKey, out AsyncOperationHandle assetHandle))
                    Addressables.Release(assetHandle);
            }
        }

        public void Cleanup()
        {
            foreach (AsyncOperationHandle handle in _labelHandles.Values)
                Addressables.Release(handle);

            foreach (AsyncOperationHandle handle in _assetHandles.Values)
                Addressables.Release(handle);

            _labelHandles.Clear();
            _assetHandles.Clear();
        }

        public void Dispose() =>
            Cleanup();
    }
}
