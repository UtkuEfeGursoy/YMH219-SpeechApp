#nullable enable
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YMH219_SpeechApp.UI;

/// <summary>
/// Win32 TrackBar yerine modern yuvarlatılmış ray ve başlığa sahip özel GDI+ kaydırıcı kontrolü.
/// </summary>
public class StudioSlider : Control
{
    private int _minimum;
    private int _maximum = 100;
    private int _value = 50;
    private bool _dragging;

    public int Minimum
    {
        get => _minimum;
        set { _minimum = value; Invalidate(); }
    }

    public int Maximum
    {
        get => _maximum;
        set { _maximum = Math.Max(_minimum + 1, value); Invalidate(); }
    }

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

    public Color FillColor { get; set; } = StudioTheme.RoyalBlue;

    public event EventHandler? ValueChanged;

    public StudioSlider()
    {
        Height = 28;
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _dragging = true;
            UpdateFromX(e.X);
        }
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
        g.Clear(Parent?.BackColor ?? StudioTheme.CardSurface);

        int pad = 10;
        float trackH = 6f;
        float trackY = (Height - trackH) / 2f;
        float usable = Math.Max(10f, Width - pad * 2f);
        float ratio = (_maximum > _minimum) ? (float)(_value - _minimum) / (_maximum - _minimum) : 0f;
        float thumbX = pad + usable * ratio;

        using GraphicsPath trackPath = StudioTheme.CreateRoundedRect(new RectangleF(pad, trackY, usable, trackH), 3f);
        using SolidBrush trackBg = new(StudioTheme.NeutralFill);
        g.FillPath(trackBg, trackPath);

        if (thumbX > pad + 1)
        {
            using GraphicsPath fillPath = StudioTheme.CreateRoundedRect(new RectangleF(pad, trackY, thumbX - pad, trackH), 3f);
            using SolidBrush fillBrush = new(FillColor);
            g.FillPath(fillBrush, fillPath);
        }

        float r = 8f;
        RectangleF thumbRect = new(thumbX - r, Height / 2f - r, r * 2f, r * 2f);
        using SolidBrush thumbBg = new(Color.White);
        using Pen thumbBorder = new(FillColor, 2.2f);
        g.FillEllipse(thumbBg, thumbRect);
        g.DrawEllipse(thumbBorder, thumbRect);
    }
}

/// <summary>
/// TTS/STT aktifken ses dalgası çubuklarını çizen görsel durum göstergesi.
/// </summary>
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

    public Color WaveColor { get; set; } = StudioTheme.RoyalBlue;

    public StudioWaveMeter()
    {
        Height = 26;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        _animTimer = new System.Windows.Forms.Timer { Interval = 60 };
        _animTimer.Tick += (_, _) => { _phase += 0.35f; Invalidate(); };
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
        g.Clear(Parent?.BackColor ?? StudioTheme.CardSurface);

        int bars = Math.Max(12, Width / 10);
        float barW = 4f;
        float gap = (Width - bars * barW) / Math.Max(1, bars - 1);

        for (int i = 0; i < bars; i++)
        {
            float amp = _active
                ? 0.25f + 0.7f * Math.Abs((float)Math.Sin(_phase + i * 0.55f))
                : 0.16f;
            float h = Math.Max(4f, (Height - 4) * amp);
            float y = (Height - h) / 2f;
            float x = i * (barW + gap);
            using GraphicsPath p = StudioTheme.CreateRoundedRect(new RectangleF(x, y, barW, h), 2f);
            using SolidBrush b = new(_active ? WaveColor : StudioTheme.NeutralFillHover);
            g.FillPath(b, p);
        }
    }
}
