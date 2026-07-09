using System;
using Cysharp.Threading.Tasks;
using Gameplay.States.Interfaces;
using Infrastructure.States.Interfaces;
using Services.Audio;

namespace Gameplay.States
{
    public class LevelIntroState : IState
    {
        private readonly TracingPresenter _presenter;
        private readonly IAudioService _audioService;
        private readonly IGameplayStateTransitionFlow _transitionFlow;

        public LevelIntroState(
            TracingPresenter presenter,
            IAudioService audioService,
            IGameplayStateTransitionFlow transitionFlow)
        {
            _presenter = presenter;
            _audioService = audioService;
            _transitionFlow = transitionFlow;
        }

        public async UniTask Enter()
        {
            await _presenter.PrepareLevelAsync();

            try
            {
                await _audioService.PlayVoiceAsync(_presenter.TaskVoiceKey, _presenter.LifetimeToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            await _transitionFlow.EnterTracing();
        }

        public UniTask Exit() =>
            UniTask.CompletedTask;
    }
}
