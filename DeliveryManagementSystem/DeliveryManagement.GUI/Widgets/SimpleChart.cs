using System.ComponentModel;
using System.Drawing.Drawing2D;
using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Widgets;

public enum ChartKind
{
    Bar,
    Line
}

/// <summary>
/// Biểu đồ cột / đường tự vẽ bằng GDI+ (không dùng thư viện ngoài): lưới, nhãn trục, tooltip khi rê chuột.
/// </summary>
public class SimpleChart : Control
{
    private IReadOnlyList<string> _labels = Array.Empty<string>();
    private IReadOnlyList<decimal> _values = Array.Empty<decimal>();
    private ChartKind _kind = ChartKind.Bar;
    private Color _accent = FlatTheme.Primary;
    private int _hover = -1;
    private RectangleF _plot;

    public SimpleChart()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
        Font = FlatTheme.SmallFont;
    }

    public ChartKind Kind
    {
        get => _kind;
        set { _kind = value; Invalidate(); }
    }

    public Color AccentColor
    {
        get => _accent;
        set { _accent = value; Invalidate(); }
    }

    /// <summary>Giá trị trần nhỏ nhất của trục Y (đặt 4 cho biểu đồ đếm để vạch chia luôn là số nguyên).</summary>
    public decimal MinNiceMax { get; set; } = 1m;

    public string EmptyText { get; set; } = "Chưa có dữ liệu trong khoảng thời gian này";

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<decimal, string> AxisFormat { get; set; } = v => v.ToString("0");

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<decimal, string> TooltipFormat { get; set; } = v => v.ToString("0");

    public void SetData(IReadOnlyList<string> labels, IReadOnlyList<decimal> values)
    {
        _labels = labels;
        _values = values;
        _hover = -1;
        Invalidate();
    }

    private decimal NiceCeiling(decimal max)
    {
        if (max <= 0) return Math.Max(1m, MinNiceMax);

        var d = (double)max;
        var magnitude = Math.Pow(10, Math.Floor(Math.Log10(d)));
        var normalized = d / magnitude;
        var nice = normalized <= 1 ? 1 : normalized <= 2 ? 2 : normalized <= 4 ? 4 : normalized <= 8 ? 8 : 10;

        return Math.Max((decimal)(nice * magnitude), MinNiceMax);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        const int ticks = 4;
        var n = _values.Count;
        var maxValue = n == 0 ? 0m : _values.Max();
        var niceMax = NiceCeiling(maxValue);

        var axisLabels = Enumerable.Range(0, ticks + 1).Select(i => AxisFormat(niceMax * i / ticks)).ToList();
        var yLabelWidth = axisLabels.Max(s => g.MeasureString(s, Font).Width);

        var left = yLabelWidth + 14;
        _plot = new RectangleF(left, 14, Math.Max(10, Width - left - 12), Math.Max(10, Height - 14 - 30));

        using var gridPen = new Pen(FlatTheme.Border);
        using var mutedBrush = new SolidBrush(FlatTheme.TextMuted);
        using var farFormat = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        using var centerFormat = new StringFormat { Alignment = StringAlignment.Center };

        // Lưới ngang + nhãn trục Y
        for (var i = 0; i <= ticks; i++)
        {
            var y = _plot.Bottom - _plot.Height * i / ticks;
            g.DrawLine(gridPen, _plot.Left, y, _plot.Right, y);
            g.DrawString(axisLabels[i], Font, mutedBrush, new RectangleF(0, y - 10, _plot.Left - 8, 20), farFormat);
        }

        if (n == 0 || maxValue <= 0)
        {
            using var emptyFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            g.DrawString(EmptyText, Font, mutedBrush, _plot, emptyFormat);
            return;
        }

        var slot = _plot.Width / n;
        var points = new PointF[n];

        for (var i = 0; i < n; i++)
        {
            var height = (float)(_values[i] / niceMax) * _plot.Height;
            points[i] = new PointF(_plot.Left + slot * i + slot / 2, _plot.Bottom - height);
        }

        if (_kind == ChartKind.Bar)
        {
            var barWidth = Math.Min(48f, slot * 0.6f);
            for (var i = 0; i < n; i++)
            {
                var height = _plot.Bottom - points[i].Y;
                if (height <= 0) continue;

                var rect = new RectangleF(points[i].X - barWidth / 2, points[i].Y, barWidth, height);
                using var brush = new SolidBrush(i == _hover ? ControlPaint.Dark(_accent, 0.15f) : _accent);
                g.FillRectangle(brush, rect);
            }
        }
        else
        {
            if (n >= 2)
            {
                var area = new List<PointF>(points) { new(points[^1].X, _plot.Bottom), new(points[0].X, _plot.Bottom) };
                using var areaBrush = new SolidBrush(Color.FromArgb(36, _accent));
                g.FillPolygon(areaBrush, area.ToArray());

                using var linePen = new Pen(_accent, 2.5f) { LineJoin = LineJoin.Round };
                g.DrawLines(linePen, points);
            }

            for (var i = 0; i < n; i++)
            {
                var r = i == _hover ? 5.5f : 3.5f;
                using var dotBrush = new SolidBrush(_accent);
                g.FillEllipse(Brushes.White, points[i].X - r - 1.5f, points[i].Y - r - 1.5f, (r + 1.5f) * 2, (r + 1.5f) * 2);
                g.FillEllipse(dotBrush, points[i].X - r, points[i].Y - r, r * 2, r * 2);
            }
        }

        // Nhãn trục X (bỏ bớt nhãn nếu quá dày)
        var maxLabels = Math.Max(1, (int)(_plot.Width / 44f));
        var step = (int)Math.Ceiling(n / (double)maxLabels);
        for (var i = 0; i < n && i < _labels.Count; i += step)
        {
            g.DrawString(_labels[i], Font, mutedBrush,
                new RectangleF(points[i].X - 25, _plot.Bottom + 7, 50, 18), centerFormat);
        }

        DrawTooltip(g, points);
    }

    private void DrawTooltip(Graphics g, PointF[] points)
    {
        if (_hover < 0 || _hover >= _values.Count) return;

        var label = _hover < _labels.Count ? _labels[_hover] : string.Empty;
        var text = $"{label}: {TooltipFormat(_values[_hover])}";
        var size = g.MeasureString(text, Font);
        var w = size.Width + 16;
        var h = size.Height + 8;

        var x = Math.Clamp(points[_hover].X - w / 2, 2, Math.Max(2, Width - w - 2));
        var y = Math.Max(2, points[_hover].Y - h - 10);

        using var path = FlatTheme.RoundedRect(Rectangle.Round(new RectangleF(x, y, w, h)), 6);
        using var back = new SolidBrush(FlatTheme.TextPrimary);
        g.FillPath(back, path);
        g.DrawString(text, Font, Brushes.White, x + 8, y + 4);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        var n = _values.Count;
        var index = -1;

        if (n > 0 && _plot.Width > 0 && e.X >= _plot.Left && e.X <= _plot.Right)
            index = Math.Clamp((int)((e.X - _plot.Left) / (_plot.Width / n)), 0, n - 1);

        if (index != _hover)
        {
            _hover = index;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hover != -1)
        {
            _hover = -1;
            Invalidate();
        }
    }
}
