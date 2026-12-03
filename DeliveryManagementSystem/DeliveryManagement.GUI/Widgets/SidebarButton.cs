using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Widgets;

/// <summary>Nút menu của sidebar: biểu tượng + chữ, có trạng thái hover và được chọn.</summary>
public class SidebarButton : Control
{
    private static readonly Font IconFont = new("Segoe UI Emoji", 12F, FontStyle.Regular, GraphicsUnit.Point);

    private bool _hover;
    private bool _selected;
    private string _iconText = string.Empty;

    public SidebarButton()
    {
        SetStyle(ControlStyles.Selectable, false);
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

        Height = 46;
        Cursor = Cursors.Hand;
        Font = FlatTheme.BaseFont;
        BackColor = FlatTheme.Sidebar;
    }

    public string IconText
    {
        get => _iconText;
        set { _iconText = value; Invalidate(); }
    }

    public bool Selected
    {
        get => _selected;
        set { _selected = value; Invalidate(); }
    }

    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var background = _selected ? FlatTheme.SidebarActive : _hover ? FlatTheme.SidebarHover : FlatTheme.Sidebar;

        using (var brush = new SolidBrush(background))
            g.FillRectangle(brush, ClientRectangle);

        if (_selected)
            g.FillRectangle(Brushes.White, 0, 0, 4, Height);

        var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;

        TextRenderer.DrawText(g, _iconText, IconFont, new Rectangle(20, 0, 34, Height), Color.White, flags);
        TextRenderer.DrawText(g, Text, Font, new Rectangle(60, 0, Math.Max(10, Width - 66), Height),
            _selected ? Color.White : FlatTheme.SidebarText, flags);
    }
}
