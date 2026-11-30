using System;

namespace FlappyBird.Models;

/// <summary>
/// Oyuncu tarafından kontrol edilen kuş nesnesini, konumunu ve fiziksel hareketini temsil eder.
/// </summary>
public class Bird
{
    public double X { get; private set; }
    public double Y { get; private set; }
    public double VelocityY { get; private set; }
    public double Width { get; }
    public double Height { get; }
    public double RotationAngle { get; private set; }

    /// <summary>
    /// Yer çekimi ivmesi (piksel/saniye²).
    /// </summary>
    public double Gravity { get; set; } = 1350.0;

    /// <summary>
    /// Kanat çırpma anında uygulanan yukarı yönlü başlangıç hızı (piksel/saniye).
    /// </summary>
    public double FlapImpulse { get; set; } = -420.0;

    /// <summary>
    /// Maksimum düşüş hızı sınırı (piksel/saniye).
    /// </summary>
    public double MaxFallSpeed { get; set; } = 650.0;

    public Bird(double startX, double startY, double width = 36, double height = 26)
    {
        X = startX;
        Y = startY;
        Width = width;
        Height = height;
    }

    /// <summary>
    /// Kuşa yukarı yönlü zıplama (kanat çırpma) hızı uygular.
    /// </summary>
    public void Flap()
    {
        VelocityY = FlapImpulse;
        RotationAngle = -25.0;
    }

    /// <summary>
    /// Yer çekimi ve dikey hıza bağlı olarak kuşun konumunu ve eğim açısını günceller.
    /// </summary>
    /// <param name="deltaTime">Bir önceki kareden bu yana geçen süre (saniye).</param>
    public void Update(double deltaTime)
    {
        VelocityY = Math.Min(VelocityY + Gravity * deltaTime, MaxFallSpeed);
        Y += VelocityY * deltaTime;

        RotationAngle = VelocityY < 0
            ? -25.0
            : Math.Clamp((VelocityY / MaxFallSpeed) * 75.0, -25.0, 75.0);
    }

    /// <summary>
    /// Kuşun üst ekran sınırından taşmasını engeller.
    /// </summary>
    public void ClampTop(double minY = 0)
    {
        if (Y < minY)
        {
            Y = minY;
            if (VelocityY < 0)
            {
                VelocityY = 0;
            }
        }
    }

    /// <summary>
    /// Kuşu zemin seviyesine sabitler.
    /// </summary>
    public void ClampToGround(double groundY)
    {
        if (Y + Height > groundY)
        {
            Y = groundY - Height;
            VelocityY = 0;
        }
    }

    /// <summary>
    /// Kuşu başlangıç konumuna ve sıfır hız durumuna getirir.
    /// </summary>
    public void Reset(double startX, double startY)
    {
        X = startX;
        Y = startY;
        VelocityY = 0;
        RotationAngle = 0;
    }
}
