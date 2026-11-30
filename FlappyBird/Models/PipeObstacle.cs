namespace FlappyBird.Models;

/// <summary>
/// Üst ve alt borudan oluşan bir engel çiftini, çarpışma sınırlarını ve geçilme durumunu temsil eder.
/// </summary>
public class PipeObstacle
{
    private const double HitboxPadding = 2.0;

    public double X { get; private set; }
    public double GapCenterY { get; private set; }
    public double GapHeight { get; }
    public double Width { get; }
    public bool IsPassed { get; private set; }

    /// <summary>
    /// Üst borunun alt bitiş Y koordinatı.
    /// </summary>
    public double TopPipeBottom => GapCenterY - (GapHeight / 2.0);

    /// <summary>
    /// Alt borunun üst başlangıç Y koordinatı.
    /// </summary>
    public double BottomPipeTop => GapCenterY + (GapHeight / 2.0);

    public PipeObstacle(double startX, double gapCenterY, double gapHeight = 155, double width = 64)
    {
        X = startX;
        GapCenterY = gapCenterY;
        GapHeight = gapHeight;
        Width = width;
    }

    /// <summary>
    /// Boru engelini yatay eksende sağdan sola doğru hareket ettirir.
    /// </summary>
    /// <param name="deltaTime">Bir önceki kareden bu yana geçen süre (saniye).</param>
    /// <param name="scrollSpeed">Yatay kayma hızı (piksel/saniye).</param>
    public void Update(double deltaTime, double scrollSpeed)
    {
        X -= scrollSpeed * deltaTime;
    }

    /// <summary>
    /// Ekran dışına çıkan boruyu yeni X koordinatı ve boşluk merkeziyle yeniden konumlandırır.
    /// </summary>
    public void Reposition(double newX, double newGapCenterY)
    {
        X = newX;
        GapCenterY = newGapCenterY;
        IsPassed = false;
    }

    /// <summary>
    /// Borunun puanlama için geçildiğini işaretler.
    /// </summary>
    public void MarkAsPassed()
    {
        IsPassed = true;
    }

    /// <summary>
    /// Borunun ekran sınırlarının tamamen sol dışına çıkıp çıkmadığını döndürür.
    /// </summary>
    public bool IsOffScreen()
    {
        return X + Width < 0;
    }

    /// <summary>
    /// Kuşun üst veya alt boru ile çarpışıp çarpışmadığını AABB kontrolüyle belirler.
    /// </summary>
    public bool Intersects(Bird bird)
    {
        double birdLeft = bird.X + HitboxPadding;
        double birdRight = bird.X + bird.Width - HitboxPadding;
        double birdTop = bird.Y + HitboxPadding;
        double birdBottom = bird.Y + bird.Height - HitboxPadding;

        bool overlapsHorizontally = birdRight > X && birdLeft < X + Width;
        if (!overlapsHorizontally)
        {
            return false;
        }

        return birdTop < TopPipeBottom || birdBottom > BottomPipeTop;
    }
}
