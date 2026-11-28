using FlappyBird.Models;
using FlappyBird.Services;

namespace FlappyBird;

/// <summary>
/// Oyun penceresi: zamanlayıcı ile oyun döngüsünü çalıştırır, klavye girişini oyuna iletir.
/// </summary>
public class MainForm : Form
{
    private const int GameWidth = 480;
    private const int GameHeight = 640;

    private readonly Game _game = new(GameWidth, GameHeight);
    private readonly HighScoreStore _highScoreStore = new();
    private readonly GamePanel _panel;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 16 }; // ~60 kare/sn
    private readonly Button _newGameButton = new() { Text = "Yeni Oyun (R)", AutoSize = true, TabStop = false };
    private readonly Label _helpLabel = new()
    {
        Text = "BOŞLUK / ↑ : zıpla",
        AutoSize = true,
        Anchor = AnchorStyles.Left,
        ForeColor = SystemColors.GrayText
    };

    private bool _flapKeyHeld; // Tuş basılı tutulunca tekrar eden KeyDown olayları yok sayılır

    public MainForm()
    {
        Text = "Flappy Bird";
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true; // Tuşlar butondan önce forma gelsin

        _panel = new GamePanel(_game) { Dock = DockStyle.Top };

        var bottom = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(8, 8, 0, 0),
            WrapContents = false
        };
        bottom.Controls.Add(_newGameButton);
        bottom.Controls.Add(_helpLabel);

        // Eklenme sırası: Fill kontrolü önce, Top kontrolü sonra eklenir.
        Controls.Add(bottom);
        Controls.Add(_panel);
        ClientSize = new Size(GameWidth, GameHeight + 50);

        _game.HighScore = _highScoreStore.Load();
        _game.GameEnded += OnGameEnded;

        _timer.Tick += OnTick;
        _newGameButton.Click += (_, _) => RestartGame();
        KeyDown += OnFormKeyDown;
        KeyUp += (_, e) =>
        {
            if (IsFlapKey(e.KeyCode))
            {
                _flapKeyHeld = false;
            }
        };

        Shown += (_, _) => _timer.Start();
        FormClosed += (_, _) => _timer.Dispose();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        _game.Update();
        _panel.Invalidate();
    }

    private void OnFormKeyDown(object? sender, KeyEventArgs e)
    {
        if (IsFlapKey(e.KeyCode))
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            if (!_flapKeyHeld)
            {
                _flapKeyHeld = true;
                _game.Flap(); // Oyun bittiyse etkisizdir; yeniden başlatma R/Enter ile yapılır
            }
        }
        else if (e.KeyCode is Keys.R or Keys.Enter)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            RestartGame();
        }
    }

    private static bool IsFlapKey(Keys key) => key is Keys.Space or Keys.Up or Keys.W;

    private void RestartGame()
    {
        _game.Reset();
        _panel.Invalidate();
        ActiveControl = null; // Butona tıklandıktan sonra odak forma dönsün; boşluk tuşu butonu tetiklemesin
    }

    private void OnGameEnded(object? sender, EventArgs e)
    {
        // Yüksek skor değiştiyse dosyaya yaz.
        if (_game.HighScore > _highScoreStore.Load())
        {
            if (!_highScoreStore.Save(_game.HighScore))
            {
                _helpLabel.Text = "Uyarı: en yüksek skor dosyaya yazılamadı.";
            }
        }
    }
}
