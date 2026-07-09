using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Infrastructure.AssetManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Services.Audio
{
    public class AudioService : IAudioService, IDisposable
    {
        private readonly IAssetProvider _assetProvider;
        private readonly AudioSource _source;
        private CancellationTokenSource _playbackCts;

        public AudioService(IAssetProvider assetProvider)
        {
            _assetProvider = assetProvider;

            var gameObject = new GameObject("[AudioService]");
            Object.DontDestroyOnLoad(gameObject);

            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 0f;
        }

        public async UniTask PlayVoiceAsync(string key, CancellationToken cancellationToken = default)
        {
            StopVoice();

            AudioClip clip = await _assetProvider.Load<AudioClip>(key);
            cancellationToken.ThrowIfCancellationRequested();

            _playbackCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            _source.clip = clip;
            _source.Play();

            try
            {
                await UniTask.WaitUntil(() => _source == null || !_source.isPlaying, cancellationToken: _playbackCts.Token);
            }
            catch (OperationCanceledException)
            {
                StopSourceIfAlive();
                throw;
            }
            finally
            {
                _playbackCts?.Dispose();
                _playbackCts = null;
            }
        }

        public void PlayVoice(string key) =>
            PlayVoiceAsync(key).Forget();

        public void StopVoice()
        {
            if (_playbackCts != null)
            {
                _playbackCts.Cancel();
                _playbackCts.Dispose();
                _playbackCts = null;
            }

            StopSourceIfAlive();
        }

        public void Dispose()
        {
            StopVoice();

            if (_source != null)
                Object.Destroy(_source.gameObject);
        }

        private void StopSourceIfAlive()
        {
            if (_source != null)
                _source.Stop();
        }
    }
}
