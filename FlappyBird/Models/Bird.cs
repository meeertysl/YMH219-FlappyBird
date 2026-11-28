namespace FlappyBird.Models;

/// <summary>
/// Oyuncunun kontrol ettiği kuş. Yer çekimi ile aşağı düşer, zıplayınca yukarı çıkar.
/// </summary>
public class Bird
{
    public const double Gravity = 0.45;
    public const double FlapVelocity = -7.5;
    public const double MaxFallSpeed = 11;

    /// <summary>Çizim boyutu (piksel).</summary>
    public const int Size = 30;

    /// <summary>Çarpışma kutusu çizimden biraz küçüktür; oyun daha adil hissettirir.</summary>
    private const int HitSize = Size - 8;

    public double X { get; }
    public double Y { get; set; }
    public double Velocity { get; set; }

    public Bird(double x, double y)
    {
        X = x;
        Y = y;
    }

    /// <summary>Çarpışma kontrolünde kullanılan dikdörtgen.</summary>
    public RectangleF Bounds => new((float)(X - HitSize / 2.0), (float)(Y - HitSize / 2.0), HitSize, HitSize);

    public double Left => X - HitSize / 2.0;
    public double Top => Y - HitSize / 2.0;
    public double Bottom => Y + HitSize / 2.0;

    /// <summary>Çizimde kullanılacak eğim açısı (derece): yükselirken yukarı, düşerken aşağı bakar.</summary>
    public double TiltDegrees => Math.Clamp(Velocity * 4, -25, 70);

    /// <summary>Kuşa yukarı yönlü hız verir.</summary>
    public void Flap() => Velocity = FlapVelocity;

    /// <summary>Bir oyun adımı: yer çekimi hıza, hız konuma eklenir.</summary>
    public void Update()
    {
        Velocity = Math.Min(Velocity + Gravity, MaxFallSpeed);
        Y += Velocity;
    }
}
