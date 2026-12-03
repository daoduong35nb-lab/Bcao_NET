using System.Drawing.Drawing2D;
using DeliveryManagement.DTO.Enums;

namespace DeliveryManagement.GUI.Theme;

/// <summary>Bảng màu, font và hàm tạo kiểu cho giao diện phẳng (Modern Flat UI) - chỉ dùng WinForms thuần.</summary>
public static class FlatTheme
{
    // Màu chủ đạo
    public static readonly Color Primary = ColorTranslator.FromHtml("#2563EB");
    public static readonly Color PrimaryDark = ColorTranslator.FromHtml("#1D4ED8");

    // Sidebar
    public static readonly Color Sidebar = ColorTranslator.FromHtml("#0F172A");
    public static readonly Color SidebarHover = ColorTranslator.FromHtml("#1E293B");
    public static readonly Color SidebarActive = ColorTranslator.FromHtml("#2563EB");
    public static readonly Color SidebarText = ColorTranslator.FromHtml("#CBD5E1");

    // Nền & viền
    public static readonly Color Background = ColorTranslator.FromHtml("#F1F5F9");
    public static readonly Color Surface = Color.White;
    public static readonly Color Border = ColorTranslator.FromHtml("#E2E8F0");

    // Chữ
    public static readonly Color TextPrimary = ColorTranslator.FromHtml("#0F172A");
    public static readonly Color TextMuted = ColorTranslator.FromHtml("#64748B");

    // Trạng thái
    public static readonly Color Success = ColorTranslator.FromHtml("#16A34A");
    public static readonly Color Warning = ColorTranslator.FromHtml("#D97706");
    public static readonly Color Danger = ColorTranslator.FromHtml("#DC2626");
    public static readonly Color Info = ColorTranslator.FromHtml("#0891B2");
    public static readonly Color Purple = ColorTranslator.FromHtml("#7C3AED");

    // Font
    public static readonly Font BaseFont = new("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font SmallFont = new("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font BoldFont = new("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font HeadingFont = new("Segoe UI Semibold", 12F, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font TitleFont = new("Segoe UI Semibold", 18F, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font InputFont = new("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);

    public static void StylePrimaryButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = PrimaryDark;
        button.FlatAppearance.MouseDownBackColor = PrimaryDark;
        button.UseVisualStyleBackColor = false;
        button.BackColor = Primary;
        button.ForeColor = Color.White;
        button.Font = BoldFont;
        button.Cursor = Cursors.Hand;
    }

    public static void StyleSecondaryButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = Border;
        button.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#F8FAFC");
        button.FlatAppearance.MouseDownBackColor = Border;
        button.UseVisualStyleBackColor = false;
        button.BackColor = Color.White;
        button.ForeColor = TextPrimary;
        button.Font = BaseFont;
        button.Cursor = Cursors.Hand;
    }

    public static void StyleInput(TextBox textBox)
    {
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.Font = InputFont;
    }

    public static GraphicsPath RoundedRect(Rectangle rect, int radius)
    {
        var d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    /// <summary>Màu đại diện cho từng trạng thái đơn hàng (dùng cho chữ trong lưới, nhãn trạng thái).</summary>
    public static Color StatusColor(OrderStatus status) => status switch
    {
        OrderStatus.Pending => ColorTranslator.FromHtml("#64748B"),
        OrderStatus.Assigned => ColorTranslator.FromHtml("#2563EB"),
        OrderStatus.PickedUp => ColorTranslator.FromHtml("#0891B2"),
        OrderStatus.Delivering => ColorTranslator.FromHtml("#D97706"),
        OrderStatus.Delivered => ColorTranslator.FromHtml("#16A34A"),
        OrderStatus.Failed => ColorTranslator.FromHtml("#DC2626"),
        OrderStatus.Returned => ColorTranslator.FromHtml("#7C3AED"),
        OrderStatus.Cancelled => ColorTranslator.FromHtml("#94A3B8"),
        _ => TextMuted
    };

    /// <summary>Kiểu phẳng thống nhất cho DataGridView: tiêu đề nhạt, dòng cao, chỉ kẻ ngang.</summary>
    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Border;

        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 40;
        var header = grid.ColumnHeadersDefaultCellStyle;
        header.BackColor = ColorTranslator.FromHtml("#F8FAFC");
        header.ForeColor = TextMuted;
        header.Font = BoldFont;
        header.SelectionBackColor = header.BackColor;
        header.SelectionForeColor = header.ForeColor;
        header.Padding = new Padding(8, 0, 0, 0);

        grid.RowTemplate.Height = 38;
        var cell = grid.DefaultCellStyle;
        cell.Font = BaseFont;
        cell.ForeColor = TextPrimary;
        cell.SelectionBackColor = ColorTranslator.FromHtml("#DBEAFE");
        cell.SelectionForeColor = TextPrimary;
        cell.Padding = new Padding(8, 0, 0, 0);

        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    }
}
