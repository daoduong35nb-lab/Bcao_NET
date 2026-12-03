using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Widgets;

/// <summary>Khung "thẻ" nền trắng có viền mảnh - khối giao diện cơ bản của Modern Flat UI.</summary>
public class CardPanel : Panel
{
    public Color BorderColor { get; set; } = FlatTheme.Border;

    public CardPanel()
    {
        BackColor = Color.White;
        Padding = new Padding(16);
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(BorderColor);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}
