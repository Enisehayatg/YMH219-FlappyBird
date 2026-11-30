namespace FlappyBird.Models;

/// <summary>
/// Üst ve alt borudan oluşan bir engel çiftini ve geçilme durumunu temsil eder.
/// </summary>
public class PipeObstacle
{
    public double X { get; private set; }
    public double GapCenterY { get; }
    public double GapHeight { get; }
    public double Width { get; }
    public bool IsPassed { get; private set; }

    public PipeObstacle(double startX, double gapCenterY, double gapHeight = 150, double width = 64)
    {
        X = startX;
        GapCenterY = gapCenterY;
        GapHeight = gapHeight;
        Width = width;
    }

    /// <summary>
    /// Boru engelini yatay eksende sola doğru hareket ettirir.
    /// </summary>
    /// <param name="deltaTime">Bir önceki kareden bu yana geçen süre (saniye).</param>
    /// <param name="scrollSpeed">Yatay kayma hızı (piksel/saniye).</param>
    public void Update(double deltaTime, double scrollSpeed)
    {
        // TODO: Yatay hareket mantığı bir sonraki aşamada eklenecek.
    }

    /// <summary>
    /// Borunun puanlama için geçildiğini işaretler.
    /// </summary>
    public void MarkAsPassed()
    {
        IsPassed = true;
    }

    /// <summary>
    /// Borunun ekran sınırlarının tamamen dışına çıkıp çıkmadığını döndürür.
    /// </summary>
    public bool IsOffScreen()
    {
        return X + Width < 0;
    }
}
