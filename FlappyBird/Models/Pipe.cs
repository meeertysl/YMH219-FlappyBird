namespace FlappyBird.Models;

/// <summary>
/// Üst ve alt borudan oluşan, ortasında boşluk bulunan engel.
/// </summary>
public class Pipe
{
    public const int Width = 70;
    public const int GapHeight = 150;

    public double X { get; private set; }

    /// <summary>Boşluğun üst kenarının y koordinatı.</summary>
    public int GapTop { get; private set; }

    /// <summary>Kuş bu engeli geçtiğinde true olur (skor bir kez artsın diye).</summary>
    public bool Passed { get; set; }

    public Pipe(double x, int gapTop)
    {
        X = x;
        GapTop = gapTop;
    }

    public double Right => X + Width;
    public int GapBottom => GapTop + GapHeight;

    /// <summary>Engeli sola doğru hareket ettirir.</summary>
    public void Update(double speed) => X -= speed;

    /// <summary>Ekrandan çıkan engeli yeni konuma taşır ve yeni boşluk yüksekliği verir.</summary>
    public void Reposition(double x, int gapTop)
    {
        X = x;
        GapTop = gapTop;
        Passed = false;
    }

    /// <summary>Kuş üst veya alt boruya değiyorsa true döner.</summary>
    public bool Collides(Bird bird)
    {
        RectangleF b = bird.Bounds;
        var top = new RectangleF((float)X, -1000, Width, GapTop + 1000);
        var bottom = new RectangleF((float)X, GapBottom, Width, 2000);
        return b.IntersectsWith(top) || b.IntersectsWith(bottom);
    }
}
