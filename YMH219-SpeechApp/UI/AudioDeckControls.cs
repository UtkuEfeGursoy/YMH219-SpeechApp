#nullable enable
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace YMH219_SpeechApp.UI;

/// <summary>
/// Dark Audio Mastering Dual-Deck Konsol teması ve özel GDI+ ses kontrolleri.
/// </summary>
public static class AudioTheme
{
    public static readonly Color ConsoleBg = Color.FromArgb(17, 19, 26);       // #11131A
    public static readonly Color DeckBg = Color.FromArgb(25, 29, 40);          // #191D28
    public static readonly Color DeckBorder = Color.FromArgb(40, 47, 66);      // #282F42
    public static readonly Color PadBg = Color.FromArgb(16, 19, 27);           // #10131B
    public static readonly Color TrackBg = Color.FromArgb(35, 42, 60);         // #232A3C

    public static readonly Color Teal = Color.FromArgb(20, 184, 166);          // #14B8A6
    public static readonly Color TealSoft = Color.FromArgb(17, 64, 62);
    public static readonly Color Coral = Color.FromArgb(249, 115, 22);         // #F97316
    public static readonly Color CoralSoft = Color.FromArgb(84, 38, 16);
    public static readonly Color Amber = Color.FromArgb(245, 158, 11);
    public static readonly Color Rose = Color.FromArgb(244, 63, 94);
    public static readonly Color RoseSoft = Color.FromArgb(82, 24, 42);

    public static readonly Color TextBright = Color.FromArgb(248, 250, 252);
    public static readonly Color TextDim = Color.FromArgb(148, 163, 184);
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

    public static GraphicsPath CreateRoundedRect(RectangleF rect, float radius)
    {
        float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
        GraphicsPath path = new();
        if (d <= 0.5f)
        {
            path.AddRectangle(rect);
            return path;
        }
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

public class DeckPanel : Panel
{
    public Color AccentColor { get; set; } = AudioTheme.Teal;

    public DeckPanel()
    {
        BackColor = AudioTheme.DeckBg;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? AudioTheme.ConsoleBg);

        RectangleF rect = new(1f, 1f, Width - 3f, Height - 3f);
        using GraphicsPath path = AudioTheme.CreateRoundedRect(rect, 16f);
        using SolidBrush bg = new(AudioTheme.DeckBg);
        using Pen border = new(AudioTheme.DeckBorder, 1.2f);
        g.FillPath(bg, path);
        g.DrawPath(border, path);

        // Top subtle colored accent bar
        using GraphicsPath topBar = AudioTheme.CreateRoundedRect(new RectangleF(16f, 2f, Width - 32f, 3.5f), 2f);
        using SolidBrush topBrush = new(AccentColor);
        g.FillPath(topBrush, topBar);
    }
}

public enum DeckBtnVariant
{
    Teal,
    Coral,
    Rose,
    Secondary,
    Ghost
}

public enum DeckBtnGlyph
{
    None,
    Play,
    Pause,
    Stop,
    Mic,
    Folder,
    Export,
    Trash
}

public class DeckButton : Control
{
    private bool _hovered;
    private bool _pressed;

    public DeckBtnVariant Variant { get; set; } = DeckBtnVariant.Secondary;
    public DeckBtnGlyph Glyph { get; set; } = DeckBtnGlyph.None;

    public DeckButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(108, 36);
        Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
        Cursor = Cursors.Hand;
    }

    protected override void OnMouseEnter(EventArgs e) { _hovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hovered = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(Parent?.BackColor ?? AudioTheme.DeckBg);

        var (bg, hoverBg, border, fg) = Variant switch
        {
            DeckBtnVariant.Teal => (AudioTheme.Teal, Color.FromArgb(45, 212, 191), AudioTheme.Teal, Color.FromArgb(9, 14, 22)),
            DeckBtnVariant.Coral => (AudioTheme.Coral, Color.FromArgb(251, 146, 60), AudioTheme.Coral, Color.FromArgb(9, 14, 22)),
            DeckBtnVariant.Rose => (AudioTheme.RoseSoft, Color.FromArgb(118, 30, 52), AudioTheme.Rose, Color.FromArgb(254, 205, 211)),
            DeckBtnVariant.Ghost => (AudioTheme.PadBg, AudioTheme.TrackBg, AudioTheme.DeckBorder, AudioTheme.TextDim),
            _ => (AudioTheme.TrackBg, Color.FromArgb(48, 58, 84), Color.FromArgb(62, 74, 104), AudioTheme.TextBright)
        };

        Color actualBg = !Enabled ? Color.FromArgb(22, 26, 36) : _pressed ? bg : _hovered ? hoverBg : bg;
        Color actualBorder = !Enabled ? AudioTheme.DeckBorder : border;
        Color actualFg = !Enabled ? AudioTheme.TextMuted : fg;

        RectangleF rect = new(1f, 1f, Width - 3f, Height - 3f);
        using GraphicsPath path = AudioTheme.CreateRoundedRect(rect, 8f);
        using SolidBrush fill = new(actualBg);
        using Pen pen = new(actualBorder, 1.1f);
        g.FillPath(fill, path);
        g.DrawPath(pen, path);

        if (Glyph != DeckBtnGlyph.None)
        {
            DrawGlyph(g, Glyph, new Rectangle(10, (Height - 14) / 2, 14, 14), actualFg);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(27, 0, Width - 32, Height), actualFg,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
        else
        {
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, actualFg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    private static void DrawGlyph(Graphics g, DeckBtnGlyph glyph, Rectangle r, Color col)
    {
        using Pen p = new(col, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        using SolidBrush b = new(col);
        int x = r.X, y = r.Y, w = r.Width, h = r.Height;

        switch (glyph)
        {
            case DeckBtnGlyph.Play:
                g.FillPolygon(b, new[] { new PointF(x + 3, y + 2), new PointF(x + w - 2, y + h / 2f), new PointF(x + 3, y + h - 2) });
                break;
            case DeckBtnGlyph.Pause:
                g.FillRectangle(b, x + 3, y + 2, 3, h - 4);
                g.FillRectangle(b, x + w - 6, y + 2, 3, h - 4);
                break;
            case DeckBtnGlyph.Stop:
                g.FillRectangle(b, x + 2.5f, y + 2.5f, w - 5, h - 5);
                break;
            case DeckBtnGlyph.Mic:
                g.DrawRectangle(p, x + 4.5f, y + 1.5f, 5, 7.5f);
                g.DrawArc(p, x + 2.5f, y + 4.5f, 9, 6.5f, 0, 180);
                g.DrawLine(p, x + w / 2f, y + 11, x + w / 2f, y + h - 1.5f);
                break;
            case DeckBtnGlyph.Folder:
                g.DrawPolygon(p, new[] { new PointF(x + 1.5f, y + 3), new PointF(x + 6, y + 3), new PointF(x + 7.5f, y + 4.5f), new PointF(x + w - 1.5f, y + 4.5f), new PointF(x + w - 1.5f, y + h - 2), new PointF(x + 1.5f, y + h - 2) });
                break;
            case DeckBtnGlyph.Export:
                g.DrawLine(p, x + w / 2f, y + 9, x + w / 2f, y + 2);
                g.DrawLines(p, new[] { new PointF(x + 3.5f, y + 5.5f), new PointF(x + w / 2f, y + 2), new PointF(x + w - 3.5f, y + 5.5f) });
                g.DrawLines(p, new[] { new PointF(x + 2, y + 8), new PointF(x + 2, y + h - 2), new PointF(x + w - 2, y + h - 2), new PointF(x + w - 2, y + 8) });
                break;
            case DeckBtnGlyph.Trash:
                g.DrawLine(p, x + 2, y + 3.5f, x + w - 2, y + 3.5f);
                g.DrawRectangle(p, x + 3.5f, y + 3.5f, w - 7, h - 5.5f);
                break;
        }
    }
}

public class StudioSlider : Control
{
    private int _minimum;
    private int _maximum = 100;
    private int _value = 50;
    private bool _dragging;

    public int Minimum { get => _minimum; set { _minimum = value; Invalidate(); } }
    public int Maximum { get => _maximum; set { _maximum = Math.Max(_minimum + 1, value); Invalidate(); } }

    public int Value
    {
        get => _value;
        set
        {
            int clamped = Math.Clamp(value, _minimum, _maximum);
            if (_value != clamped)
            {
                _value = clamped;
                Invalidate();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public Color FillColor { get; set; } = AudioTheme.Teal;
    public event EventHandler? ValueChanged;

    public StudioSlider()
    {
        Height = 26;
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left) { _dragging = true; UpdateFromX(e.X); }
        base.OnMouseDown(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (_dragging) UpdateFromX(e.X);
        base.OnMouseMove(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        _dragging = false;
        base.OnMouseUp(e);
    }

    private void UpdateFromX(int x)
    {
        int pad = 10;
        float usable = Math.Max(1f, Width - pad * 2f);
        float ratio = Math.Clamp((x - pad) / usable, 0f, 1f);
        Value = (int)Math.Round(_minimum + ratio * (_maximum - _minimum));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? AudioTheme.DeckBg);

        int pad = 10;
        float trackH = 6f;
        float trackY = (Height - trackH) / 2f;
        float usable = Math.Max(10f, Width - pad * 2f);
        float ratio = (_maximum > _minimum) ? (float)(_value - _minimum) / (_maximum - _minimum) : 0f;
        float thumbX = pad + usable * ratio;

        using GraphicsPath trackPath = AudioTheme.CreateRoundedRect(new RectangleF(pad, trackY, usable, trackH), 3f);
        using SolidBrush trackBg = new(AudioTheme.TrackBg);
        g.FillPath(trackBg, trackPath);

        if (thumbX > pad + 1)
        {
            using GraphicsPath fillPath = AudioTheme.CreateRoundedRect(new RectangleF(pad, trackY, thumbX - pad, trackH), 3f);
            using SolidBrush fillBrush = new(FillColor);
            g.FillPath(fillBrush, fillPath);
        }

        float r = 7.5f;
        RectangleF thumbRect = new(thumbX - r, Height / 2f - r, r * 2f, r * 2f);
        using SolidBrush thumbBg = new(AudioTheme.TextBright);
        using Pen thumbBorder = new(FillColor, 2.2f);
        g.FillEllipse(thumbBg, thumbRect);
        g.DrawEllipse(thumbBorder, thumbRect);
    }
}

public class StudioWaveMeter : Control
{
    private readonly System.Windows.Forms.Timer _animTimer;
    private float _phase;
    private bool _active;

    public bool Active
    {
        get => _active;
        set
        {
            _active = value;
            if (_active) _animTimer.Start();
            else _animTimer.Stop();
            Invalidate();
        }
    }

    public Color WaveColor { get; set; } = AudioTheme.Teal;

    public StudioWaveMeter()
    {
        Height = 32;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        _animTimer = new System.Windows.Forms.Timer { Interval = 55 };
        _animTimer.Tick += (_, _) => { _phase += 0.38f; Invalidate(); };
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _animTimer.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? AudioTheme.DeckBg);

        int bars = Math.Max(16, Width / 9);
        float barW = 4f;
        float gap = (Width - bars * barW) / Math.Max(1, bars - 1);

        for (int i = 0; i < bars; i++)
        {
            float amp = _active
                ? 0.22f + 0.74f * Math.Abs((float)Math.Sin(_phase + i * 0.48f))
                : 0.14f + 0.08f * Math.Abs((float)Math.Sin(i * 0.7f));
            float h = Math.Max(4f, (Height - 4) * amp);
            float y = (Height - h) / 2f;
            float x = i * (barW + gap);
            using GraphicsPath p = AudioTheme.CreateRoundedRect(new RectangleF(x, y, barW, h), 2f);
            using SolidBrush b = new(_active ? WaveColor : AudioTheme.TrackBg);
            g.FillPath(b, p);
        }
    }
}

public class DeckRichPad : Panel
{
    private readonly RichTextBox _inner = new();
    private bool _focused;

    public RichTextBox Inner => _inner;
    public Color FocusColor { get; set; } = AudioTheme.Teal;

    public DeckRichPad()
    {
        Size = new Size(340, 200);
        Padding = new Padding(12);
        BackColor = AudioTheme.DeckBg;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

        _inner.BorderStyle = BorderStyle.None;
        _inner.Dock = DockStyle.Fill;
        _inner.BackColor = AudioTheme.PadBg;
        _inner.ForeColor = AudioTheme.TextBright;
        _inner.Font = new Font("Segoe UI", 10F);
        _inner.GotFocus += (_, _) => { _focused = true; Invalidate(); };
        _inner.LostFocus += (_, _) => { _focused = false; Invalidate(); };
        Controls.Add(_inner);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? AudioTheme.DeckBg);

        RectangleF rect = new(0.5f, 0.5f, Width - 2f, Height - 2f);
        using GraphicsPath path = AudioTheme.CreateRoundedRect(rect, 10f);
        using SolidBrush bg = new(AudioTheme.PadBg);
        using Pen pen = new(_focused ? FocusColor : AudioTheme.DeckBorder, _focused ? 1.5f : 1f);
        g.FillPath(bg, path);
        g.DrawPath(pen, path);
    }
}
