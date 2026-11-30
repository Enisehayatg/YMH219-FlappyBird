using System;
using System.Collections.Generic;
using FlappyBird.Managers;
using FlappyBird.Models;

namespace FlappyBird.Engine;

/// <summary>
/// Oyun döngüsünü, varlık yaşam döngüsünü, çarpışma kontrolünü ve oyun durumlarını koordine eder.
/// </summary>
public class GameEngine
{
    private readonly List<PipeObstacle> _pipes = new();

    public Bird Bird { get; }
    public ScoreManager ScoreManager { get; }
    public IReadOnlyList<PipeObstacle> Pipes => _pipes;
    public GameState State { get; private set; } = GameState.Ready;

    public double WorldWidth { get; }
    public double WorldHeight { get; }

    public event Action<GameState>? StateChanged;
    public event Action? FrameUpdated;

    public GameEngine(double worldWidth = 480, double worldHeight = 640)
    {
        WorldWidth = worldWidth;
        WorldHeight = worldHeight;
        Bird = new Bird(startX: worldWidth * 0.25, startY: worldHeight * 0.45);
        ScoreManager = new ScoreManager();
    }

    /// <summary>
    /// Oyunu başlatır veya hazır durumdan oynanış durumuna geçirir.
    /// </summary>
    public void Start()
    {
        // TODO: Başlatma mantığı bir sonraki aşamada eklenecek.
    }

    /// <summary>
    /// Kuşa kanat çırpma komutu gönderir.
    /// </summary>
    public void Flap()
    {
        // TODO: Girdi işleme ve durum geçişi bir sonraki aşamada eklenecek.
    }

    /// <summary>
    /// Her karede (frame) oyun fiziğini, boruları, skorlamayı ve çarpışmaları günceller.
    /// </summary>
    /// <param name="deltaTime">Bir önceki kareden bu yana geçen süre (saniye).</param>
    public void Update(double deltaTime)
    {
        // TODO: Ana oyun döngüsü güncellemesi bir sonraki aşamada eklenecek.
    }

    /// <summary>
    /// Oyunu başlangıç durumuna sıfırlar.
    /// </summary>
    public void Reset()
    {
        _pipes.Clear();
        Bird.Reset(WorldWidth * 0.25, WorldHeight * 0.45);
        ScoreManager.Reset();
        State = GameState.Ready;
        StateChanged?.Invoke(State);
        FrameUpdated?.Invoke();
    }
}
