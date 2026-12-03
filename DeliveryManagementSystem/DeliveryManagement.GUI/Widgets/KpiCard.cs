using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Widgets;

/// <summary>Thẻ KPI: tiêu đề, giá trị lớn, dòng phụ và dải màu nhấn bên trái.</summary>
public class KpiCard : CardPanel
{
    private readonly Label _title = new()
    {
        Dock = DockStyle.Top, Height = 24, AutoEllipsis = true,
        ForeColor = FlatTheme.TextMuted, Font = FlatTheme.BoldFont, TextAlign = ContentAlignment.MiddleLeft
    };

    private readonly Label _value = new()
    {
        Dock = DockStyle.Top, Height = 44, AutoEllipsis = true,
        Font = new Font("Segoe UI Semibold", 17F, FontStyle.Regular, GraphicsUnit.Point),
        ForeColor = FlatTheme.TextPrimary, TextAlign = ContentAlignment.MiddleLeft, Text = "0"
    };

    private readonly Label _sub = new()
    {
        Dock = DockStyle.Fill, AutoEllipsis = true,
        ForeColor = FlatTheme.TextMuted, Font = FlatTheme.SmallFont, TextAlign = ContentAlignment.TopLeft
    };

    private Color _accent = FlatTheme.Primary;

    public KpiCard()
    {
        Padding = new Padding(20, 12, 12, 10);

        // Control thêm sau sẽ được "dock" trước: tiêu đề nằm trên cùng, dòng phụ lấp phần còn lại.
        Controls.Add(_sub);
        Controls.Add(_value);
        Controls.Add(_title);
        AccentColor = _accent;
    }

    public string Title { get => _title.Text; set => _title.Text = value; }
    public string Value { get => _value.Text; set => _value.Text = value; }
    public string SubText { get => _sub.Text; set => _sub.Text = value; }

    public Color AccentColor
    {
        get => _accent;
        set
        {
            _accent = value;
            _value.ForeColor = value;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var brush = new SolidBrush(_accent);
        e.Graphics.FillRectangle(brush, 0, 0, 5, Height);
    }
}
