using System;
using System.Collections.Generic;
using FlappyBird.Managers;
using FlappyBird.Models;

namespace FlappyBird.Engine;

/// <summary>
/// Oyun döngüsünü, varlık yaşam döngüsünü, çarpışma kontrolünü, hızı, skoru ve oyun durumlarını koordine eder.
/// </summary>
public class GameEngine
{
    private const int PipeCount = 3;
    private readonly List<PipeObstacle> _pipes = new();
    private readonly Random _random = new();

    public Bird Bird { get; }
    public ScoreManager ScoreManager { get; }
    public IReadOnlyList<PipeObstacle> Pipes => _pipes;

    public GameState State { get; private set; } = GameState.Ready;
    public bool IsRunning => State == GameState.Playing;
    public bool IsGameOver => State == GameState.GameOver;

    public int Score => ScoreManager.CurrentScore;
    public int HighScore => ScoreManager.HighScore;

    public double PipeSpeed { get; set; } = 190.0;
    public double PipeSpacing { get; set; } = 240.0;
    public double PipeGapHeight { get; set; } = 155.0;

    public double WorldWidth { get; }
    public double WorldHeight { get; }
    public double GroundHeight { get; } = 84.0;
    public double GroundY => WorldHeight - GroundHeight;
    public double GroundScrollOffset { get; private set; }

    public event Action<GameState>? StateChanged;
    public event Action? FrameUpdated;

    public GameEngine(double worldWidth = 480, double worldHeight = 640)
    {
        WorldWidth = worldWidth;
        WorldHeight = worldHeight;
        Bird = new Bird(startX: worldWidth * 0.25, startY: GroundY * 0.45);
        ScoreManager = new ScoreManager();
        InitializePipes();
    }

    /// <summary>
    /// Oyunu hazır durumdan aktif oynanış durumuna geçirir.
    /// </summary>
    public void Start()
    {
        if (State != GameState.Ready)
        {
            return;
        }

        State = GameState.Playing;
        StateChanged?.Invoke(State);
    }

    /// <summary>
    /// Kuşa kanat çırpma komutu gönderir; oyun hazır durumdaysa oyunu başlatır.
    /// </summary>
    public void Flap()
    {
        if (IsGameOver)
        {
            return;
        }

        if (State == GameState.Ready)
        {
            Start();
        }

        if (IsRunning)
        {
            Bird.Flap();
        }
    }

    /// <summary>
    /// Her karede (frame) kuş fiziğini, boru hareketlerini, skorlamayı ve çarpışmaları günceller.
    /// </summary>
    /// <param name="deltaTime">Bir önceki kareden bu yana geçen süre (saniye).</param>
    public void Update(double deltaTime)
    {
        if (deltaTime <= 0)
        {
            return;
        }

        if (State == GameState.Ready)
        {
            GroundScrollOffset = (GroundScrollOffset + (PipeSpeed * 0.5) * deltaTime) % 24.0;
            FrameUpdated?.Invoke();
            return;
        }

        if (!IsRunning)
        {
            return;
        }

        GroundScrollOffset = (GroundScrollOffset + PipeSpeed * deltaTime) % 24.0;

        Bird.Update(deltaTime);
        Bird.ClampTop(0);

        UpdatePipes(deltaTime);

        if (CheckCollisions())
        {
            TriggerGameOver();
        }

        FrameUpdated?.Invoke();
    }

    /// <summary>
    /// Oyunu başlangıç durumuna sıfırlar.
    /// </summary>
    public void Reset()
    {
        Bird.Reset(WorldWidth * 0.25, GroundY * 0.45);
        ScoreManager.Reset();
        InitializePipes();
        GroundScrollOffset = 0;
        State = GameState.Ready;
        StateChanged?.Invoke(State);
        FrameUpdated?.Invoke();
    }

    private void InitializePipes()
    {
        _pipes.Clear();
        double initialX = WorldWidth + 80;

        for (int i = 0; i < PipeCount; i++)
        {
            _pipes.Add(new PipeObstacle(
                startX: initialX + (i * PipeSpacing),
                gapCenterY: GenerateRandomGapCenterY(),
                gapHeight: PipeGapHeight));
        }
    }

    private void UpdatePipes(double deltaTime)
    {
        double rightmostX = double.MinValue;

        foreach (PipeObstacle pipe in _pipes)
        {
            pipe.Update(deltaTime, PipeSpeed);

            if (!pipe.IsPassed && pipe.X + pipe.Width < Bird.X)
            {
                pipe.MarkAsPassed();
                ScoreManager.Increment();
            }

            if (pipe.X > rightmostX)
            {
                rightmostX = pipe.X;
            }
        }

        foreach (PipeObstacle pipe in _pipes)
        {
            if (pipe.IsOffScreen())
            {
                double nextX = rightmostX + PipeSpacing;
                pipe.Reposition(nextX, GenerateRandomGapCenterY());
                rightmostX = nextX;
            }
        }
    }

    private bool CheckCollisions()
    {
        if (Bird.Y + Bird.Height >= GroundY)
        {
            Bird.ClampToGround(GroundY);
            return true;
        }

        foreach (PipeObstacle pipe in _pipes)
        {
            if (pipe.Intersects(Bird))
            {
                return true;
            }
        }

        return false;
    }

    private void TriggerGameOver()
    {
        if (IsGameOver)
        {
            return;
        }

        State = GameState.GameOver;
        ScoreManager.SaveHighScore();
        StateChanged?.Invoke(State);
    }

    private double GenerateRandomGapCenterY()
    {
        double margin = 65.0 + (PipeGapHeight / 2.0);
        double minY = margin;
        double maxY = GroundY - margin;
        return minY + _random.NextDouble() * (maxY - minY);
    }
}
