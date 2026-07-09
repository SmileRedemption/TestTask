using Gameplay.Core;
using Gameplay.Views;
using Services.Audio;
using Services.StaticData;
using StaticData.Tracing;
using UnityEngine;
using Zenject;

namespace Gameplay.Services
{
    public sealed class IdleHintController : ITickable
    {
        private readonly TracingInputRouter _input;
        private readonly IAudioService _audioService;
        private readonly TracingStaticData _config;

        private FingerHintView _fingerHint;
        private StrokePath _currentPath;
        private string _taskVoiceKey;

        private bool _isActive;
        private float _activationTime;
        private bool _voiceHintPlayed;

        public IdleHintController(
            TracingInputRouter input,
            IAudioService audioService,
            IStaticDataService staticDataService)
        {
            _input = input;
            _audioService = audioService;
            _config = staticDataService.TracingStaticData;
        }

        public void Initialize(FingerHintView fingerHint) =>
            _fingerHint = fingerHint;

        public void Activate(string taskVoiceKey)
        {
            _taskVoiceKey = taskVoiceKey;
            _isActive = true;
            _activationTime = Time.time;
            _voiceHintPlayed = false;
        }

        public void SetStroke(StrokePath path)
        {
            _currentPath = path;

            if (_fingerHint != null && _fingerHint.IsVisible)
                _fingerHint.Show(path);
        }

        public void Deactivate()
        {
            _isActive = false;
            _fingerHint?.Hide();
        }

        public void Tick()
        {
            if (!_isActive || _fingerHint == null || _currentPath == null)
                return;

            float lastAction = Mathf.Max(_input.LastInputTime, _activationTime);
            float idleTime = Time.time - lastAction;

            if (idleTime < _config.IdleVoiceHintDelay)
            {
                _voiceHintPlayed = false;

                if (_fingerHint.IsVisible)
                    _fingerHint.Hide();

                return;
            }

            if (!_voiceHintPlayed)
            {
                _voiceHintPlayed = true;
                _audioService.PlayVoice(_taskVoiceKey);
            }

            if (idleTime >= _config.IdleFingerHintDelay && !_fingerHint.IsVisible)
                _fingerHint.Show(_currentPath);

            _fingerHint.Tick(Time.deltaTime);
        }
    }
}
