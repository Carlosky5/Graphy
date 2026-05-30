using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Graphy
{
    public partial class Graphy : UserControl
    {
        public Graphy()
        {
            InitializeComponent();
        }

        // Data — Queue gives O(1) dequeue vs O(n) List.RemoveAt(0)
        private readonly Queue<float> _values = new Queue<float>();

        // Reusable geometry buffers — grown once during warmup, then stable
        private PointF[] _pointsBuffer = new PointF[0];

        // Cached GDI resources — recreated only when their dependencies change
        private readonly Font _overlayFont = new Font("Arial", 7);
        private SolidBrush _overlayBrush;
        private SolidBrush _bgBrush;
        private SolidBrush _fillBrush;
        private Pen _overlayPen;
        private Pen _indicatorPen;
        private Pen _linePen;
        private LinearGradientBrush _gradientBrush;
        private LinearGradientBrush _intervalBrush;
        private Pen _intervalPen;

        // Shadow values for dirty-checking
        private Color _cachedLineColour = Color.Empty;
        private Color _cachedOverlayColour = Color.Empty;
        private Color _cachedIndicatorColour = Color.Empty;
        private int _cachedControlHeight = -1;
        private Color _cachedParentBg = Color.Empty;
        private float _cachedTopMargin = -1f;

        public bool EnableAntiAliasing { get; set; } = true;
        public Color LineColour { get; set; } = Color.Black;
        public float PaddingHeight { get; set; } = 0.8f;
        public bool ShowTextOverlay { get; set; } = true;
        public string OverlayText { get; set; } = string.Empty;
        public Color OverlayColour { get; set; } = Color.Red;
        public int VerticalLineInterval { get; set; } = 10;
        public Color VerticalLineIntervalColour { get; set; } = Color.LightBlue;
        public Color IndexIndicatorColour { get; set; } = Color.Black;
        public GraphType Type { get; set; } = GraphType.Gradient;

        public void AddValue(float value)
        {
            _values.Enqueue(value < 0 ? 0 : value);
            Invalidate();
        }

        public void ClearValues()
        {
            _values.Clear();
            _pointsBuffer = new PointF[0];
            Invalidate();
        }

        // Recreate only the GDI resources whose inputs have changed since last frame
        private void UpdateCachedResources(Color parentBg, float topMargin)
        {
            bool lineChanged      = LineColour           != _cachedLineColour;
            bool heightChanged    = Height               != _cachedControlHeight
                                 || topMargin            != _cachedTopMargin;
            bool parentChanged    = parentBg             != _cachedParentBg;
            bool overlayChanged   = OverlayColour        != _cachedOverlayColour;
            bool indicatorChanged = IndexIndicatorColour != _cachedIndicatorColour;

            if (lineChanged)
            {
                _linePen?.Dispose();
                _linePen = new Pen(LineColour);
            }

            if (lineChanged || heightChanged)
            {
                // Gradient spans from topMargin (transparent) to Height (semi-opaque),
                // keeping it visually anchored below the text overlay area.
                float gradTop = topMargin;
                float gradBot = Math.Max(gradTop + 2f, Height);
                _gradientBrush?.Dispose();
                _gradientBrush = new LinearGradientBrush(
                    new PointF(0, gradTop), new PointF(0, gradBot),
                    Color.FromArgb(0,   LineColour.R, LineColour.G, LineColour.B),
                    Color.FromArgb(128, LineColour.R, LineColour.G, LineColour.B));

                _fillBrush?.Dispose();
                _fillBrush = new SolidBrush(LineColour);
            }

            if (lineChanged || heightChanged || parentChanged)
            {
                float gradBot = Math.Max(2f, Height);
                _intervalBrush?.Dispose();
                _intervalPen?.Dispose();
                _intervalBrush = new LinearGradientBrush(
                    new PointF(0, 0), new PointF(0, gradBot),
                    parentBg,
                    Color.FromArgb(128, LineColour.R, LineColour.G, LineColour.B));
                _intervalPen = new Pen(_intervalBrush);
            }

            if (overlayChanged)
            {
                _overlayBrush?.Dispose();
                _overlayPen?.Dispose();
                _overlayBrush = new SolidBrush(OverlayColour);
                _overlayPen   = new Pen(OverlayColour);
            }

            if (indicatorChanged)
            {
                _indicatorPen?.Dispose();
                _indicatorPen = new Pen(IndexIndicatorColour);
            }

            if (parentChanged)
            {
                _bgBrush?.Dispose();
                _bgBrush = new SolidBrush(parentBg);
            }

            _cachedLineColour      = LineColour;
            _cachedControlHeight   = Height;
            _cachedTopMargin       = topMargin;
            _cachedParentBg        = parentBg;
            _cachedOverlayColour   = OverlayColour;
            _cachedIndicatorColour = IndexIndicatorColour;
        }

        private void Graphy_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            if (EnableAntiAliasing)
                g.SmoothingMode = SmoothingMode.AntiAlias;

            // Trim to control width
            while (_values.Count > Width)
                _values.Dequeue();

            // Reserve vertical space for the overlay text so the graph never draws into it.
            // Font.Height gives the line height in pixels without needing a Graphics object.
            float topMargin = ShowTextOverlay ? _overlayFont.Height + 2f : 0f;
            float graphHeight = Height - topMargin;

            Color parentBg = Parent?.BackColor ?? BackColor;
            UpdateCachedResources(parentBg, topMargin);

            int count = _values.Count;
            if (count == 0) return;

            // Grow points buffer only when needed — zero allocation once full
            if (_pointsBuffer.Length < count)
                Array.Resize(ref _pointsBuffer, count);

            // Pass 1: find peak value and accumulate sum
            float highest   = 0f;
            float totalSum  = 0f;
            int   peakIndex = 0;
            int   i = 0;
            foreach (float v in _values)
            {
                totalSum += v;
                if (v > highest) { highest = v; peakIndex = i; }
                i++;
            }

            // Pass 2: convert values to screen-space points.
            // Y is clamped to [topMargin, Height] — peak sits at topMargin, baseline at Height.
            i = 0;
            foreach (float v in _values)
            {
                float ratio = highest > 0f ? v / highest : 0f;
                _pointsBuffer[i] = new PointF(i, topMargin + graphHeight * (1f - ratio * PaddingHeight));
                i++;
            }

            // Grid lines — full control height, reuse cached pen
            if (VerticalLineInterval > 0 && _intervalPen != null)
            {
                for (int x = -1; x < Width; x += VerticalLineInterval)
                    g.DrawLine(_intervalPen, x, 0, x, Height);
            }

            // Fill/gradient — single FillPolygon replaces one draw-call per pixel column.
            // Polygon: data points (the line) + bottom-right + bottom-left corners.
            if (count > 1 && Type != GraphType.Line)
            {
                PointF[] polygon = new PointF[count + 2];
                Array.Copy(_pointsBuffer, polygon, count);
                polygon[count]     = new PointF(_pointsBuffer[count - 1].X, Height);
                polygon[count + 1] = new PointF(_pointsBuffer[0].X, Height);

                if (Type == GraphType.Gradient)
                    g.FillPolygon(_gradientBrush, polygon);
                else
                    g.FillPolygon(_fillBrush, polygon);
            }

            // Main line — pass only the filled portion of the buffer
            if (count > 1)
            {
                PointF[] drawPoints = count == _pointsBuffer.Length
                    ? _pointsBuffer
                    : GetSlice(_pointsBuffer, count);
                g.DrawLines(_linePen, drawPoints);
            }

            // Peak indicator vertical line
            g.DrawLine(_overlayPen, _pointsBuffer[peakIndex].X, _pointsBuffer[peakIndex].Y,
                                    _pointsBuffer[peakIndex].X, Height);

            // Overlay text — drawn last so it always sits on top of the graph
            if (ShowTextOverlay)
            {
                string header = $"{OverlayText}{Math.Round(highest, 2)} A: {Math.Round(totalSum / count, 2)}";
                SizeF sz = g.MeasureString(header, _overlayFont);
                g.FillRectangle(_bgBrush, -1, -1, sz.Width, sz.Height);
                g.DrawString(header, _overlayFont, _overlayBrush, 0f, 0f);
            }

            // Index indicator — marks the rightmost point while graph is still filling
            if (count < Width)
            {
                PointF last = _pointsBuffer[count - 1];
                g.DrawLine(_indicatorPen, last.X, topMargin, last.X, topMargin + graphHeight * (1f - PaddingHeight));
            }
        }

        private static PointF[] GetSlice(PointF[] source, int count)
        {
            var result = new PointF[count];
            Array.Copy(source, result, count);
            return result;
        }

        private void Graphy_Resize(object sender, EventArgs e)
        {
            // Width changed — reset geometry buffers so they rebuild at the new scale
            _pointsBuffer = new PointF[0];
            Invalidate();
        }

        private void DisposeGdiResources()
        {
            _overlayFont?.Dispose();
            _overlayBrush?.Dispose();
            _bgBrush?.Dispose();
            _fillBrush?.Dispose();
            _overlayPen?.Dispose();
            _indicatorPen?.Dispose();
            _linePen?.Dispose();
            _gradientBrush?.Dispose();
            _intervalBrush?.Dispose();
            _intervalPen?.Dispose();
        }
    }

    public enum GraphType
    {
        Line,
        Fill,
        Gradient
    }
}
