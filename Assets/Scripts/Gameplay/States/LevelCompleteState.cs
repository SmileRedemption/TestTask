using System;
using Cysharp.Threading.Tasks;
using Gameplay.States.Interfaces;
using Infrastructure.AssetManagement;
using Infrastructure.States.Interfaces;
using Services.Audio;
using Services.LevelService;
using Services.StaticData;

namespace Gameplay.States
{
    public class LevelCompleteState : IState
    {
        private static readonly string[] PraiseKeys =
        {
            AssetKeys.Audio.Awesome,
            AssetKeys.Audio.Excellent,
            AssetKeys.Audio.ThatsGood,
        };

        private readonly TracingPresenter _presenter;
        private readonly IAudioService _audioService;
        private readonly ILevelSession _levelSession;
        private readonly IStaticDataService _staticDataService;
        private readonly IGameplayStateTransitionFlow _transitionFlow;

        public LevelCompleteState(
            TracingPresenter presenter,
            IAudioService audioService,
            ILevelSession levelSession,
            IStaticDataService staticDataService,
            IGameplayStateTransitionFlow transitionFlow)
        {
            _presenter = presenter;
            _audioService = audioService;
            _levelSession = levelSession;
            _staticDataService = staticDataService;
            _transitionFlow = transitionFlow;
        }

        public async UniTask Enter()
        {
            string praiseKey = PraiseKeys[UnityEngine.Random.Range(0, PraiseKeys.Length)];

            try
            {
                await _audioService.PlayVoiceAsync(praiseKey, _presenter.LifetimeToken);

                await UniTask.Delay(
                    TimeSpan.FromSeconds(_staticDataService.TracingStaticData.NextLevelDelay),
                    cancellationToken: _presenter.LifetimeToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            _levelSession.MoveNextLevel();
            _transitionFlow.EnterLevelIntro().Forget();
        }

        public UniTask Exit() =>
            UniTask.CompletedTask;
    }
}
