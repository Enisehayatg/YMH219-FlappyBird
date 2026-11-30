using System;

namespace FlappyBird.Managers;

/// <summary>
/// Mevcut skor ve en yüksek skor (High Score) takibini yönetir.
/// </summary>
public class ScoreManager
{
    public int CurrentScore { get; private set; }
    public int HighScore { get; private set; }

    public event Action<int>? ScoreChanged;

    /// <summary>
    /// Mevcut skoru bir artırır ve gerekirse en yüksek skoru günceller.
    /// </summary>
    public void Increment()
    {
        // TODO: Skor artışı ve olay tetikleme bir sonraki aşamada eklenecek.
    }

    /// <summary>
    /// Mevcut oyun skorunu sıfırlar.
    /// </summary>
    public void Reset()
    {
        CurrentScore = 0;
        ScoreChanged?.Invoke(CurrentScore);
    }

    /// <summary>
    /// Kaydedilmiş en yüksek skoru diskten yükler.
    /// </summary>
    public void LoadHighScore()
    {
        // TODO: Kalıcı skor okuma bir sonraki aşamada eklenecek.
    }

    /// <summary>
    /// En yüksek skoru diske kaydeder.
    /// </summary>
    public void SaveHighScore()
    {
        // TODO: Kalıcı skor yazma bir sonraki aşamada eklenecek.
    }
}
