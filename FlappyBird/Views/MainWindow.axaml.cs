using System;
using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using FlappyBird.Engine;
using FlappyBird.Models;

namespace FlappyBird.Views;

/// <summary>
/// Oyunun ana masaüstü penceresi; girdi olaylarını ve oyun döngüsü zamanlayıcısını yönetir.
/// </summary>
public partial class MainWindow : Window
{
    private readonly GameEngine _engine;
    private readonly DispatcherTimer _gameTimer;
    private readonly Stopwatch _frameStopwatch = new();

    public MainWindow()
    {
        InitializeComponent();

        _engine = new GameEngine(worldWidth: 480, worldHeight: 640);
        GameCanvasView.Engine = _engine;

        _engine.ScoreManager.ScoreChanged += OnScoreChanged;
        _engine.ScoreManager.HighScoreChanged += OnHighScoreChanged;
        _engine.StateChanged += OnGameStateChanged;

        AddHandler(KeyDownEvent, OnWindowKeyDown, RoutingStrategies.Tunnel);

        _gameTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(16)
        };
        _gameTimer.Tick += OnGameTick;

        UpdateHud();
        UpdateOverlays(_engine.State);

        Opened += (_, _) =>
        {
            _frameStopwatch.Restart();
            _gameTimer.Start();
            Focus();
        };

        Closed += (_, _) =>
        {
            _gameTimer.Stop();
        };
    }

    private void OnGameTick(object? sender, EventArgs e)
    {
        double deltaTime = _frameStopwatch.Elapsed.TotalSeconds;
        _frameStopwatch.Restart();

        // Pencere taşınırken veya duraksadığında büyük zaman sıçramalarını önle
        if (deltaTime > 0.05)
        {
            deltaTime = 0.05;
        }

        _engine.Update(deltaTime);
        GameCanvasView.InvalidateVisual();
    }

    private void OnWindowKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Space || e.Key == Key.Up)
        {
            _engine.Flap();
            e.Handled = true;
        }
        else if (e.Key == Key.R)
        {
            RestartGame();
            e.Handled = true;
        }
    }

    private void GameCanvasView_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        _engine.Flap();
    }

    private void RestartButton_OnClick(object? sender, RoutedEventArgs e)
    {
        RestartGame();
    }

    private void RestartGame()
    {
        _engine.Reset();
        _frameStopwatch.Restart();
        GameCanvasView.InvalidateVisual();
        Focus();
    }

    private void OnScoreChanged(int score)
    {
        ScoreText.Text = score.ToString();
    }

    private void OnHighScoreChanged(int highScore)
    {
        HighScoreText.Text = $"En Yüksek: {highScore}";
    }

    private void OnGameStateChanged(GameState state)
    {
        UpdateOverlays(state);
    }

    private void UpdateHud()
    {
        ScoreText.Text = _engine.Score.ToString();
        HighScoreText.Text = $"En Yüksek: {_engine.HighScore}";
    }

    private void UpdateOverlays(GameState state)
    {
        ReadyOverlay.IsVisible = !_engine.IsRunning && !_engine.IsGameOver;
        GameOverOverlay.IsVisible = _engine.IsGameOver;

        if (_engine.IsGameOver)
        {
            FinalScoreText.Text = $"Skor: {_engine.Score}";
            FinalHighScoreText.Text = $"En Yüksek Skor: {_engine.HighScore}";
        }
    }
}
