namespace FlappyBird.Models;

public enum GameState
{
    Ready,
    Playing,
    GameOver
}

/// <summary>
/// Oyunun tüm durumunu ve kurallarını yönetir (kuş, engeller, skor, seviye).
/// Arayüzden bağımsızdır; form her zamanlayıcı tikinde <see cref="Update"/> çağırır.
/// </summary>
public class Game
{
    public const int GroundHeight = 70;
    public const int PipeCount = 3;
    public const int PipeSpacing = 220;
    public const int PointsPerLevel = 5;
    public const double BaseSpeed = 3.0;
    public const double SpeedStep = 0.4;
    public const double MaxSpeed = 5.5;

    private const int BirdX = 110;
    private const int PipeMargin = 60;     // Boşluğun tavana/zemine en az uzaklığı
    private const int MaxGapShift = 110;   // Ardışık iki boşluk arasındaki en fazla yükseklik farkı (oyun geçilebilir kalsın)

    private readonly Random _random;
    private readonly List<Pipe> _pipes = new();
    private int _readyTicks;

    public int Width { get; }
    public int Height { get; }

    /// <summary>Zeminin üst kenarı; kuş buraya değerse oyun biter.</summary>
    public int PlayHeight => Height - GroundHeight;

    public Bird Bird { get; private set; } = null!;
    public IReadOnlyList<Pipe> Pipes => _pipes;
    public int Score { get; private set; }
    public int HighScore { get; set; }
    public GameState State { get; private set; }

    /// <summary>Zemin çizgilerinin kaymasını göstermek için toplam yol.</summary>
    public double Distance { get; private set; }

    public int Level => Score / PointsPerLevel + 1;
    public double PipeSpeed => Math.Min(BaseSpeed + (Level - 1) * SpeedStep, MaxSpeed);

    /// <summary>Oyun bittiğinde bir kez tetiklenir.</summary>
    public event EventHandler? GameEnded;

    public Game(int width, int height, Random? random = null)
    {
        Width = width;
        Height = height;
        _random = random ?? new Random();
        Reset();
    }

    /// <summary>Oyunu başlangıç durumuna getirir (yüksek skor korunur).</summary>
    public void Reset()
    {
        Score = 0;
        Distance = 0;
        _readyTicks = 0;
        State = GameState.Ready;
        Bird = new Bird(BirdX, PlayHeight / 2.0);

        _pipes.Clear();
        int? previousTop = null;
        for (int i = 0; i < PipeCount; i++)
        {
            int gapTop = RandomGapTop(previousTop);
            _pipes.Add(new Pipe(Width + i * PipeSpacing, gapTop));
            previousTop = gapTop;
        }
    }

    /// <summary>Zıplama girişi: hazır durumda oyunu başlatır, oyun sırasında kuşu zıplatır.</summary>
    public void Flap()
    {
        if (State == GameState.Ready)
        {
            State = GameState.Playing;
        }

        if (State == GameState.Playing)
        {
            Bird.Flap();
        }
    }

    /// <summary>Oyunu bir adım ilerletir.</summary>
    public void Update()
    {
        switch (State)
        {
            case GameState.Ready:
                // Başlamadan önce kuş yerinde hafifçe sallanır.
                _readyTicks++;
                Bird.Y = PlayHeight / 2.0 + Math.Sin(_readyTicks * 0.1) * 6;
                break;

            case GameState.Playing:
                Step();
                break;
        }
    }

    private void Step()
    {
        Bird.Update();
        if (Bird.Top < 0)
        {
            // Tavana çarpmak oyunu bitirmez; kuş tavanda durur.
            Bird.Y = Bird.Y - Bird.Top;
            Bird.Velocity = 0;
        }

        double speed = PipeSpeed;
        Distance += speed;
        foreach (Pipe pipe in _pipes)
        {
            pipe.Update(speed);
        }

        RecyclePipes();
        UpdateScore();

        if (Bird.Bottom >= PlayHeight || _pipes.Any(p => p.Collides(Bird)))
        {
            EndGame();
        }
    }

    /// <summary>Ekranın solundan çıkan engeli en sağdaki engelin arkasına taşır.</summary>
    private void RecyclePipes()
    {
        foreach (Pipe pipe in _pipes.Where(p => p.Right < 0).ToList())
        {
            Pipe last = _pipes.MaxBy(p => p.X)!;
            pipe.Reposition(last.X + PipeSpacing, RandomGapTop(last.GapTop));
        }
    }

    private void UpdateScore()
    {
        foreach (Pipe pipe in _pipes)
        {
            if (!pipe.Passed && pipe.Right < Bird.Left)
            {
                pipe.Passed = true;
                Score++;
            }
        }
    }

    private void EndGame()
    {
        State = GameState.GameOver;
        if (Score > HighScore)
        {
            HighScore = Score;
        }

        GameEnded?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Boşluğun üst kenarını rastgele seçer; bir önceki boşluktan çok uzaklaşmaz.</summary>
    private int RandomGapTop(int? previousTop = null)
    {
        int min = PipeMargin;
        int max = PlayHeight - Pipe.GapHeight - PipeMargin;
        if (previousTop is int prev)
        {
            min = Math.Max(min, prev - MaxGapShift);
            max = Math.Min(max, prev + MaxGapShift);
        }

        return _random.Next(min, max + 1);
    }
}
