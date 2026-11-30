namespace FlappyBird.Models;

/// <summary>
/// Oyuncu tarafından kontrol edilen kuş nesnesini, konumunu ve hareket durumunu temsil eder.
/// </summary>
public class Bird
{
    public double X { get; private set; }
    public double Y { get; private set; }
    public double VelocityY { get; private set; }
    public double Width { get; }
    public double Height { get; }
    public double RotationAngle { get; private set; }

    public Bird(double startX, double startY, double width = 34, double height = 24)
    {
        X = startX;
        Y = startY;
        Width = width;
        Height = height;
    }

    /// <summary>
    /// Kuşa yukarı yönlü zıplama (kanat çırpma) ivmesi uygular.
    /// </summary>
    public void Flap()
    {
        // TODO: Oyun mekanikleri bir sonraki aşamada eklenecek.
    }

    /// <summary>
    /// Yerçekimi ve hıza bağlı olarak kuşun konumunu günceller.
    /// </summary>
    /// <param name="deltaTime">Bir önceki kareden bu yana geçen süre (saniye).</param>
    public void Update(double deltaTime)
    {
        // TODO: Fizik ve konum güncellemesi bir sonraki aşamada eklenecek.
    }

    /// <summary>
    /// Kuşu başlangıç konumuna ve hızına sıfırlar.
    /// </summary>
    public void Reset(double startX, double startY)
    {
        X = startX;
        Y = startY;
        VelocityY = 0;
        RotationAngle = 0;
    }
}
