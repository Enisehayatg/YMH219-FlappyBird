using System;
using System.IO;

namespace FlappyBird.Managers;

/// <summary>
/// Mevcut oyun skorunu ve yerel dosyada saklanan en yüksek skoru (highscore.txt) yönetir.
/// </summary>
public class ScoreManager
{
    public int CurrentScore { get; private set; }
    public int HighScore { get; private set; }
    public string HighScoreFilePath { get; }

    public event Action<int>? ScoreChanged;
    public event Action<int>? HighScoreChanged;

    public ScoreManager(string? highScoreFilePath = null)
    {
        HighScoreFilePath = highScoreFilePath ?? Path.Combine(AppContext.BaseDirectory, "highscore.txt");
        LoadHighScore();
    }

    /// <summary>
    /// Mevcut skoru bir artırır; en yüksek skor geçildiyse günceller ve dosyaya kaydeder.
    /// </summary>
    public void Increment()
    {
        CurrentScore++;
        ScoreChanged?.Invoke(CurrentScore);

        if (CurrentScore > HighScore)
        {
            HighScore = CurrentScore;
            HighScoreChanged?.Invoke(HighScore);
            SaveHighScore();
        }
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
    /// Kaydedilmiş en yüksek skoru yerel dosyadan okur.
    /// </summary>
    public void LoadHighScore()
    {
        try
        {
            if (!File.Exists(HighScoreFilePath))
            {
                HighScore = 0;
                return;
            }

            string content = File.ReadAllText(HighScoreFilePath).Trim();
            if (int.TryParse(content, out int savedScore) && savedScore >= 0)
            {
                HighScore = savedScore;
            }
        }
        catch (IOException)
        {
            HighScore = 0;
        }
        catch (UnauthorizedAccessException)
        {
            HighScore = 0;
        }
    }

    /// <summary>
    /// En yüksek skoru yerel dosyaya yazar.
    /// </summary>
    public void SaveHighScore()
    {
        try
        {
            string? directory = Path.GetDirectoryName(HighScoreFilePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(HighScoreFilePath, HighScore.ToString());
        }
        catch (IOException)
        {
            // Dosya erişim hatası oyunu durdurmamalıdır.
        }
        catch (UnauthorizedAccessException)
        {
            // Yetki hatası oyunu durdurmamalıdır.
        }
    }
}
