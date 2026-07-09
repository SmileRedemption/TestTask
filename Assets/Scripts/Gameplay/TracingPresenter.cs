using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Gameplay.Core;
using Gameplay.Services;
using Gameplay.Views;
using Infrastructure.AssetManagement;
using Infrastructure.States.Interfaces;
using Services.LevelService;
using Services.StaticData;
using StaticData.Tracing;
using UnityEngine;
using Zenject;

namespace Gameplay
{
    public sealed class TracingPresenter : ITickable, IDisposable
    {
        private readonly ILevelSession _levelSession;
        private readonly IStaticDataService _staticDataService;
        private readonly IAssetProvider _assetProvider;
        private readonly IStateTransitionFlow _stateTransitionFlow;
        private readonly TracingBoardFactory _boardFactory;
        private readonly TracingInputRouter _input;
        private readonly IdleHintController _idleHints;
        private readonly GameplayHudView _hud;
        private readonly TracingStaticData _config;
        private readonly StrokeTracer _tracer = new();
        private readonly CancellationTokenSource _lifetimeCts = new();
        private readonly CancellationToken _lifetimeToken;

        private TracingBoard _board;
        private TraceTrailView _trail;
        private RouteMarkersView _markers;
        private MascotView _mascot;
        private FingerHintView _fingerHint;

        private FigureConfig _figure;
        private StrokePath[] _strokePaths = Array.Empty<StrokePath>();
        private int _strokeCount;
        private int _currentStroke;
        private bool _tracingEnabled;

        public event Action LevelCompleted;

        public CancellationToken LifetimeToken => _lifetimeToken;

        public string TaskVoiceKey => _levelSession.Category.TaskVoiceKey;

        public TracingPresenter(
            ILevelSession levelSession,
            IStaticDataService staticDataService,
            IAssetProvider assetProvider,
            IStateTransitionFlow stateTransitionFlow,
            TracingBoardFactory boardFactory,
            TracingInputRouter input,
            IdleHintController idleHints,
            GameplayHudView hud)
        {
            _levelSession = levelSession;
            _staticDataService = staticDataService;
            _assetProvider = assetProvider;
            _stateTransitionFlow = stateTransitionFlow;
            _boardFactory = boardFactory;
            _input = input;
            _idleHints = idleHints;
            _hud = hud;
            _config = staticDataService.TracingStaticData;
            _lifetimeToken = _lifetimeCts.Token;
        }

        public async UniTask InitializeAsync()
        {
            _board = await _boardFactory.CreateAsync();

            _trail = new TraceTrailView(_board.Trails);
            _markers = new RouteMarkersView(_board.Dots, _board.Star, _config);
            _mascot = new MascotView(_board.Mascot);
            _fingerHint = new FingerHintView(_board.FingerHint, _config.FingerHintSize, _config.FingerHintSpeed);

            _idleHints.Initialize(_fingerHint);

            _input.Pressed += OnPointerMoved;
            _input.Dragged += OnPointerMoved;
            _hud.HomeClicked += OnHomeClicked;
        }

        public async UniTask PrepareLevelAsync()
        {
            _tracingEnabled = false;
            _idleHints.Deactivate();

            _figure = _staticDataService.GetFigure(_levelSession.Level.FigureKey);
            Sprite silhouette = await _assetProvider.Load<Sprite>(_figure.SilhouetteSpriteKey);

            Rect figureRect = LayoutSilhouette(silhouette);
            BuildStrokePaths(figureRect);
            ApplyLevelColor();

            _trail.ResetAll();
            _markers.Hide();
            _mascot.Hide();
            _fingerHint.Hide();

            _currentStroke = 0;
        }

        public void StartTracing()
        {
            BeginStroke(0);
            _tracingEnabled = true;
            _idleHints.Activate(TaskVoiceKey);
        }

        public void StopTracing()
        {
            _tracingEnabled = false;
            _idleHints.Deactivate();
        }

        public void Tick()
        {
            _markers?.Tick(Time.deltaTime);
        }

        public void Dispose()
        {
            CancelLifetime();
            _lifetimeCts.Dispose();

            _input.Pressed -= OnPointerMoved;
            _input.Dragged -= OnPointerMoved;

            if (_hud != null)
                _hud.HomeClicked -= OnHomeClicked;
        }

        private void BeginStroke(int strokeIndex)
        {
            _currentStroke = strokeIndex;
            StrokePath path = _strokePaths[strokeIndex];

            _tracer.Begin(path, _config.CorridorWidth, _config.AdvanceWindow, _config.CompletionTolerance);
            _trail.BeginStroke(strokeIndex, path);
            _markers.Show(path);
            _mascot.Show(path.StartPoint);
            _idleHints.SetStroke(path);
        }

        private void OnPointerMoved(Vector2 worldPosition)
        {
            if (!_tracingEnabled)
                return;

            if (!_tracer.TryAdvance(worldPosition))
                return;

            StrokePath path = _strokePaths[_currentStroke];
            _trail.SetProgress(_tracer.Progress);
            _mascot.SetPosition(path.GetPoint(_tracer.Progress));

            if (_tracer.IsCompleted)
                CompleteStroke();
        }

        private void CompleteStroke()
        {
            _markers.Hide();

            int nextStroke = _currentStroke + 1;
            if (nextStroke < _strokeCount)
            {
                BeginStroke(nextStroke);
                return;
            }

            _tracingEnabled = false;
            _mascot.Hide();
            _idleHints.Deactivate();

            LevelCompleted?.Invoke();
        }

        private Rect LayoutSilhouette(Sprite silhouette)
        {
            _board.Silhouette.sprite = silhouette;
            _board.Silhouette.color = new Color(1f, 1f, 1f, _config.SilhouetteAlpha);

            Bounds spriteBounds = silhouette.bounds;
            float scale = _config.FigureHeight / spriteBounds.size.y;
            float width = spriteBounds.size.x * scale;

            Transform silhouetteTransform = _board.Silhouette.transform;
            silhouetteTransform.localScale = new Vector3(scale, scale, 1f);

            Vector3 centerOffset = spriteBounds.center * scale;
            silhouetteTransform.position = -centerOffset;

            return new Rect(-width * 0.5f, -_config.FigureHeight * 0.5f, width, _config.FigureHeight);
        }

        private void BuildStrokePaths(Rect figureRect)
        {
            _strokeCount = _figure.Strokes.Length;

            if (_strokePaths.Length < _strokeCount)
            {
                var expanded = new StrokePath[_strokeCount];
                for (int i = 0; i < _strokePaths.Length; i++)
                    expanded[i] = _strokePaths[i];
                for (int i = _strokePaths.Length; i < _strokeCount; i++)
                    expanded[i] = new StrokePath();
                _strokePaths = expanded;
            }

            for (int i = 0; i < _strokeCount; i++)
                _strokePaths[i].Build(_figure.Strokes[i], figureRect);
        }

        private void ApplyLevelColor()
        {
            if (!ColorUtility.TryParseHtmlString(_levelSession.Level.ColorHex, out Color color))
                color = Color.white;

            _trail.SetColor(color);
            _trail.SetWidth(_config.TrailWidth);
        }

        private void OnHomeClicked()
        {
            StopTracing();
            CancelLifetime();
            _stateTransitionFlow.EnterGameMenuState().Forget();
        }

        private void CancelLifetime()
        {
            if (_lifetimeToken.IsCancellationRequested)
                return;

            _lifetimeCts.Cancel();
        }
    }
}
