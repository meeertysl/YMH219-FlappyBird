using System.Drawing.Drawing2D;
using FlappyBird.Models;

namespace FlappyBird;

/// <summary>
/// Oyun alanını çizen, titremeyi önlemek için çift tamponlu panel.
/// Yalnızca çizim yapar; oyun kuralları <see cref="Game"/> sınıfındadır.
/// </summary>
public class GamePanel : Panel
{
    private readonly Game _game;

    private readonly SolidBrush _skyBrush = new(Color.FromArgb(112, 197, 206));
    private readonly SolidBrush _pipeBrush = new(Color.FromArgb(94, 168, 38));
    private readonly SolidBrush _pipeCapBrush = new(Color.FromArgb(76, 140, 28));
    private readonly SolidBrush _groundBrush = new(Color.FromArgb(222, 216, 149));
    private readonly SolidBrush _grassBrush = new(Color.FromArgb(115, 191, 46));
    private readonly SolidBrush _stripeBrush = new(Color.FromArgb(205, 198, 128));
    private readonly SolidBrush _birdBrush = new(Color.FromArgb(247, 216, 61));
    private readonly SolidBrush _beakBrush = new(Color.FromArgb(240, 120, 30));
    private readonly SolidBrush _whiteBrush = new(Color.White);
    private readonly SolidBrush _blackBrush = new(Color.Black);
    private readonly SolidBrush _shadowBrush = new(Color.FromArgb(120, 0, 0, 0));
    private readonly SolidBrush _overlayBrush = new(Color.FromArgb(140, 0, 0, 0));
    private readonly Pen _outlinePen = new(Color.FromArgb(60, 60, 20), 2);
    private readonly Font _scoreFont = new("Segoe UI", 36F, FontStyle.Bold);
    private readonly Font _titleFont = new("Segoe UI", 28F, FontStyle.Bold);
    private readonly Font _infoFont = new("Segoe UI", 13F, FontStyle.Bold);
    private readonly Font _hintFont = new("Segoe UI", 12F);
    private readonly StringFormat _center = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

    public GamePanel(Game game)
    {
        _game = game;
        Size = new Size(game.Width, game.Height);
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        g.FillRectangle(_skyBrush, 0, 0, _game.Width, _game.PlayHeight);
        foreach (Pipe pipe in _game.Pipes)
        {
            DrawPipe(g, pipe);
        }

        DrawGround(g);
        DrawBird(g);
        DrawHud(g);
        DrawOverlay(g);
    }

    private void DrawPipe(Graphics g, Pipe pipe)
    {
        const int capHeight = 26;
        const int capOverhang = 4;
        float x = (float)pipe.X;
        int bottomTop = pipe.GapBottom;

        // Üst boru
        g.FillRectangle(_pipeBrush, x, 0, Pipe.Width, pipe.GapTop);
        g.FillRectangle(_pipeCapBrush, x - capOverhang, pipe.GapTop - capHeight, Pipe.Width + 2 * capOverhang, capHeight);
        g.DrawRectangle(_outlinePen, x - capOverhang, pipe.GapTop - capHeight, Pipe.Width + 2 * capOverhang, capHeight);

        // Alt boru
        g.FillRectangle(_pipeBrush, x, bottomTop, Pipe.Width, _game.PlayHeight - bottomTop);
        g.FillRectangle(_pipeCapBrush, x - capOverhang, bottomTop, Pipe.Width + 2 * capOverhang, capHeight);
        g.DrawRectangle(_outlinePen, x - capOverhang, bottomTop, Pipe.Width + 2 * capOverhang, capHeight);
    }

    private void DrawGround(Graphics g)
    {
        int top = _game.PlayHeight;
        g.FillRectangle(_groundBrush, 0, top, _game.Width, Game.GroundHeight);
        g.FillRectangle(_grassBrush, 0, top, _game.Width, 14);

        // Kayan şeritler: zeminin hareket ettiği izlenimini verir.
        const int stripeWidth = 24;
        const int period = stripeWidth * 2;
        double offset = _game.Distance % period;
        for (double x = -period + (period - offset); x < _game.Width; x += period)
        {
            g.FillRectangle(_stripeBrush, (float)x, top + 22, stripeWidth, 10);
        }
    }

    private void DrawBird(Graphics g)
    {
        GraphicsState saved = g.Save();
        g.TranslateTransform((float)_game.Bird.X, (float)_game.Bird.Y);
        g.RotateTransform((float)_game.Bird.TiltDegrees);

        float r = Bird.Size / 2f;
        g.FillEllipse(_birdBrush, -r, -r, Bird.Size, Bird.Size);
        g.DrawEllipse(_outlinePen, -r, -r, Bird.Size, Bird.Size);
        g.FillEllipse(_whiteBrush, 2, -r + 3, 12, 12);   // göz akı
        g.FillEllipse(_blackBrush, 8, -r + 6, 5, 5);     // göz bebeği
        g.FillPolygon(_beakBrush, new[] { new PointF(r - 2, -3), new PointF(r + 10, 2), new PointF(r - 2, 7) });

        g.Restore(saved);
    }

    private void DrawHud(Graphics g)
    {
        DrawShadowedText(g, _game.Score.ToString(), _scoreFont, new RectangleF(0, 30, _game.Width, 60));
        g.DrawString($"Seviye: {_game.Level}", _infoFont, _blackBrush, 10, 8);
        string best = $"En yüksek: {_game.HighScore}";
        SizeF size = g.MeasureString(best, _infoFont);
        g.DrawString(best, _infoFont, _blackBrush, _game.Width - size.Width - 10, 8);
    }

    private void DrawOverlay(Graphics g)
    {
        if (_game.State == GameState.Ready)
        {
            DrawShadowedText(g, "Hazır mısın?", _titleFont, new RectangleF(0, 190, _game.Width, 60));
            DrawShadowedText(g, "Başlamak için BOŞLUK veya ↑ tuşuna bas", _hintFont, new RectangleF(0, 250, _game.Width, 30));
        }
        else if (_game.State == GameState.GameOver)
        {
            g.FillRectangle(_overlayBrush, 0, 0, _game.Width, _game.PlayHeight);
            DrawShadowedText(g, "GAME OVER", _titleFont, new RectangleF(0, 200, _game.Width, 60));
            DrawShadowedText(g, $"Skor: {_game.Score}   En yüksek: {_game.HighScore}", _infoFont, new RectangleF(0, 265, _game.Width, 30));
            DrawShadowedText(g, "Yeniden başlamak için R veya Enter'a bas", _hintFont, new RectangleF(0, 305, _game.Width, 30));
        }
    }

    private void DrawShadowedText(Graphics g, string text, Font font, RectangleF area)
    {
        var shadowArea = new RectangleF(area.X + 2, area.Y + 2, area.Width, area.Height);
        g.DrawString(text, font, _shadowBrush, shadowArea, _center);
        g.DrawString(text, font, _whiteBrush, area, _center);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            foreach (IDisposable resource in new IDisposable[]
            {
                _skyBrush, _pipeBrush, _pipeCapBrush, _groundBrush, _grassBrush, _stripeBrush, _birdBrush,
                _beakBrush, _whiteBrush, _blackBrush, _shadowBrush, _overlayBrush, _outlinePen,
                _scoreFont, _titleFont, _infoFont, _hintFont, _center
            })
            {
                resource.Dispose();
            }
        }

        base.Dispose(disposing);
    }
}
