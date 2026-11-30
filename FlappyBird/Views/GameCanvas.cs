using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using FlappyBird.Engine;
using FlappyBird.Models;

namespace FlappyBird.Views;

/// <summary>
/// Oyun dünyasını (gökyüzü, bulutlar, borular, kayan zemin ve kuş) çizen özel Avalonia kontrolü.
/// </summary>
public class GameCanvas : Control
{
    private static readonly IBrush SkyBrush = new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
        GradientStops =
        {
            new GradientStop(Color.Parse("#4EC0CA"), 0.0),
            new GradientStop(Color.Parse("#8FE3EC"), 1.0)
        }
    };

    private static readonly IBrush CloudBrush = new SolidColorBrush(Color.FromArgb(190, 255, 255, 255));
    private static readonly IBrush PipeBodyBrush = new SolidColorBrush(Color.Parse("#73BF2E"));
    private static readonly IBrush PipeHighlightBrush = new SolidColorBrush(Color.Parse("#9CE659"));
    private static readonly IBrush PipeShadowBrush = new SolidColorBrush(Color.Parse("#558C22"));
    private static readonly IPen PipeBorderPen = new Pen(new SolidColorBrush(Color.Parse("#2C4A12")), 2.0);

    private static readonly IBrush GroundTopBrush = new SolidColorBrush(Color.Parse("#73BF2E"));
    private static readonly IBrush GroundStripeBrush = new SolidColorBrush(Color.Parse("#558C22"));
    private static readonly IBrush GroundBodyBrush = new SolidColorBrush(Color.Parse("#DED895"));
    private static readonly IPen GroundBorderPen = new Pen(new SolidColorBrush(Color.Parse("#543847")), 2.0);

    private static readonly IBrush BirdBodyBrush = new SolidColorBrush(Color.Parse("#F7D51D"));
    private static readonly IBrush BirdWingBrush = new SolidColorBrush(Color.Parse("#FFF4B8"));
    private static readonly IBrush BirdEyeBrush = Brushes.White;
    private static readonly IBrush BirdPupilBrush = Brushes.Black;
    private static readonly IBrush BirdBeakBrush = new SolidColorBrush(Color.Parse("#F26419"));
    private static readonly IPen BirdOutlinePen = new Pen(new SolidColorBrush(Color.Parse("#4A3500")), 2.0);

    public GameEngine? Engine { get; set; }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        if (Engine is null)
        {
            return;
        }

        DrawBackground(context, Engine.WorldWidth, Engine.GroundY);
        DrawPipes(context, Engine);
        DrawGround(context, Engine);
        DrawBird(context, Engine.Bird);
    }

    private static void DrawBackground(DrawingContext context, double width, double groundY)
    {
        context.FillRectangle(SkyBrush, new Rect(0, 0, width, groundY));

        // Basit stilize bulutlar
        DrawCloud(context, 70, 110, 1.0);
        DrawCloud(context, 250, 75, 0.85);
        DrawCloud(context, 390, 145, 1.1);
    }

    private static void DrawCloud(DrawingContext context, double x, double y, double scale)
    {
        context.DrawEllipse(CloudBrush, null, new Point(x, y), 24 * scale, 16 * scale);
        context.DrawEllipse(CloudBrush, null, new Point(x + 20 * scale, y - 6 * scale), 22 * scale, 18 * scale);
        context.DrawEllipse(CloudBrush, null, new Point(x + 42 * scale, y), 20 * scale, 14 * scale);
    }

    private static void DrawPipes(DrawingContext context, GameEngine engine)
    {
        const double capHeight = 24.0;
        const double capOverhang = 4.0;

        foreach (PipeObstacle pipe in engine.Pipes)
        {
            // Üst boru gövdesi ve başlığı
            if (pipe.TopPipeBottom > 0)
            {
                double topBodyHeight = Math.Max(0, pipe.TopPipeBottom - capHeight);
                if (topBodyHeight > 0)
                {
                    DrawPipeSegment(context, pipe.X, 0, pipe.Width, topBodyHeight);
                }

                double topCapY = Math.Max(0, pipe.TopPipeBottom - capHeight);
                DrawPipeSegment(
                    context,
                    pipe.X - capOverhang,
                    topCapY,
                    pipe.Width + (capOverhang * 2),
                    Math.Min(capHeight, pipe.TopPipeBottom));
            }

            // Alt boru gövdesi ve başlığı
            double bottomHeight = engine.GroundY - pipe.BottomPipeTop;
            if (bottomHeight > 0)
            {
                double bottomCapHeight = Math.Min(capHeight, bottomHeight);
                double bottomBodyY = pipe.BottomPipeTop + bottomCapHeight;
                double bottomBodyHeight = Math.Max(0, engine.GroundY - bottomBodyY);

                if (bottomBodyHeight > 0)
                {
                    DrawPipeSegment(context, pipe.X, bottomBodyY, pipe.Width, bottomBodyHeight);
                }

                DrawPipeSegment(
                    context,
                    pipe.X - capOverhang,
                    pipe.BottomPipeTop,
                    pipe.Width + (capOverhang * 2),
                    bottomCapHeight);
            }
        }
    }

    private static void DrawPipeSegment(DrawingContext context, double x, double y, double width, double height)
    {
        var rect = new Rect(x, y, width, height);
        context.FillRectangle(PipeBodyBrush, rect);

        // Sol parlak şerit ve sağ gölge şeridi
        context.FillRectangle(PipeHighlightBrush, new Rect(x + 5, y, 8, height));
        context.FillRectangle(PipeShadowBrush, new Rect(x + width - 10, y, 8, height));
        context.DrawRectangle(PipeBorderPen, rect);
    }

    private static void DrawGround(DrawingContext context, GameEngine engine)
    {
        double groundY = engine.GroundY;
        double width = engine.WorldWidth;
        double groundHeight = engine.GroundHeight;

        const double grassHeight = 18.0;

        context.FillRectangle(GroundBodyBrush, new Rect(0, groundY + grassHeight, width, groundHeight - grassHeight));
        context.FillRectangle(GroundTopBrush, new Rect(0, groundY, width, grassHeight));

        // Kayan çim şeritleri
        const double stripeStep = 24.0;
        double startX = -engine.GroundScrollOffset;
        for (double x = startX; x < width + stripeStep; x += stripeStep)
        {
            context.FillRectangle(GroundStripeBrush, new Rect(x, groundY + 3, 12, grassHeight - 6));
        }

        context.DrawLine(GroundBorderPen, new Point(0, groundY), new Point(width, groundY));
    }

    private static void DrawBird(DrawingContext context, Bird bird)
    {
        double centerX = bird.X + (bird.Width / 2.0);
        double centerY = bird.Y + (bird.Height / 2.0);
        double angleRad = bird.RotationAngle * (Math.PI / 180.0);

        Matrix transform = Matrix.CreateTranslation(-centerX, -centerY)
            * Matrix.CreateRotation(angleRad)
            * Matrix.CreateTranslation(centerX, centerY);

        using (context.PushTransform(transform))
        {
            double rx = bird.Width / 2.0;
            double ry = bird.Height / 2.0;

            // Gövde
            context.DrawEllipse(BirdBodyBrush, BirdOutlinePen, new Point(centerX, centerY), rx, ry);

            // Kanat
            context.DrawEllipse(
                BirdWingBrush,
                BirdOutlinePen,
                new Point(centerX - 5, centerY + 2),
                rx * 0.45,
                ry * 0.42);

            // Göz
            double eyeX = centerX + rx * 0.38;
            double eyeY = centerY - ry * 0.25;
            context.DrawEllipse(BirdEyeBrush, BirdOutlinePen, new Point(eyeX, eyeY), 5.5, 5.5);
            context.DrawEllipse(BirdPupilBrush, null, new Point(eyeX + 1.8, eyeY), 2.3, 2.3);

            // Gaga
            var beakRect = new Rect(centerX + rx * 0.65, centerY - 2, 11, 8);
            context.DrawRectangle(BirdBeakBrush, BirdOutlinePen, new RoundedRect(beakRect, 3.0));
        }
    }
}
