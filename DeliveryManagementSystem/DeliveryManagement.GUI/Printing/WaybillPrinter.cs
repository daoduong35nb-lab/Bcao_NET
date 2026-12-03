using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.GUI.Helpers;

namespace DeliveryManagement.GUI.Printing;

/// <summary>
/// In phiếu vận đơn khổ 100x150mm (nhãn giao hàng) bằng PrintDocument: mã vạch Code 39 của mã vận đơn,
/// thông tin người gửi / nhận, tiền thu hộ COD và ô chữ ký. Hiển thị xem trước rồi mới in.
/// </summary>
public static class WaybillPrinter
{
    // Code 39: n = vạch/khoảng trắng hẹp, w = rộng (tỉ lệ 1:3). Mỗi ký tự gồm 9 phần tử bar-space xen kẽ.
    private static readonly Dictionary<char, string> Code39 = new()
    {
        ['0'] = "nnnwwnwnn", ['1'] = "wnnwnnnnw", ['2'] = "nnwwnnnnw", ['3'] = "wnwwnnnnn", ['4'] = "nnnwwnnnw",
        ['5'] = "wnnwwnnnn", ['6'] = "nnwwwnnnn", ['7'] = "nnnwnnwnw", ['8'] = "wnnwnnwnn", ['9'] = "nnwwnnwnn",
        ['A'] = "wnnnnwnnw", ['B'] = "nnwnnwnnw", ['C'] = "wnwnnwnnn", ['D'] = "nnnnwwnnw", ['E'] = "wnnnwwnnn",
        ['F'] = "nnwnwwnnn", ['G'] = "nnnnnwwnw", ['H'] = "wnnnnwwnn", ['I'] = "nnwnnwwnn", ['J'] = "nnnnwwwnn",
        ['K'] = "wnnnnnnww", ['L'] = "nnwnnnnww", ['M'] = "wnwnnnnwn", ['N'] = "nnnnwnnww", ['O'] = "wnnnwnnwn",
        ['P'] = "nnwnwnnwn", ['Q'] = "nnnnnnwww", ['R'] = "wnnnnnwwn", ['S'] = "nnwnnnwwn", ['T'] = "nnnnwnwwn",
        ['U'] = "wwnnnnnnw", ['V'] = "nwwnnnnnw", ['W'] = "wwwnnnnnn", ['X'] = "nwnnwnnnw", ['Y'] = "wwnnwnnnn",
        ['Z'] = "nwwnwnnnn", ['-'] = "nwnnnnwnw", ['.'] = "wwnnnnwnn", [' '] = "nwwnnnwnn", ['*'] = "nwnnwnwnn"
    };

    /// <summary>Mở cửa sổ xem trước phiếu vận đơn; người dùng bấm nút in ngay trong cửa sổ này.</summary>
    public static void ShowPreview(IWin32Window? owner, Order order)
    {
        try
        {
            using var document = CreateDocument(order);
            using var preview = new PrintPreviewDialog
            {
                Document = document,
                Text = $"Phiếu vận đơn {order.TrackingCode}",
                StartPosition = FormStartPosition.CenterParent,
                Width = 760,
                Height = 880,
                UseAntiAlias = true
            };
            preview.ShowDialog(owner);
        }
        catch (InvalidPrinterException)
        {
            UiMessage.ShowInfo(owner,
                "Không tìm thấy máy in. Hãy cài đặt máy in (hoặc dùng \"Microsoft Print to PDF\") rồi thử lại.");
        }
    }

    private static PrintDocument CreateDocument(Order order)
    {
        var document = new PrintDocument { DocumentName = $"Waybill {order.TrackingCode}" };
        document.DefaultPageSettings.PaperSize = new PaperSize("Phiếu 100x150mm", 394, 591);   // 1/100 inch
        document.DefaultPageSettings.Margins = new Margins(18, 18, 18, 18);
        document.PrintPage += (_, e) => DrawWaybill(e, order);
        return document;
    }

    // ------------------------------------------------------------------
    // Vẽ phiếu
    // ------------------------------------------------------------------

    private static void DrawWaybill(PrintPageEventArgs e, Order o)
    {
        var g = e.Graphics!;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

        var area = e.MarginBounds;
        float x = area.Left;
        float y = area.Top;
        float w = area.Width;

        using var titleFont = new Font("Segoe UI", 14f, FontStyle.Bold);
        using var brandFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        using var boldFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        using var normalFont = new Font("Segoe UI", 8.5f);
        using var smallFont = new Font("Segoe UI", 7.5f);
        using var bigFont = new Font("Segoe UI", 12f, FontStyle.Bold);
        using var codFont = new Font("Segoe UI", 16f, FontStyle.Bold);
        using var monoFont = new Font("Consolas", 10f, FontStyle.Bold);
        using var thickPen = new Pen(Color.Black, 2.5f);
        using var thinPen = new Pen(Color.Black, 1f);

        // ---- Tiêu đề ----
        g.DrawString("PHIẾU VẬN ĐƠN", titleFont, Brushes.Black, x, y);
        var brand = "DELIVERY MANAGEMENT";
        var brandSize = g.MeasureString(brand, brandFont);
        g.DrawString(brand, brandFont, Brushes.Black, x + w - brandSize.Width, y + 6);
        y += 28;
        g.DrawLine(thickPen, x, y, x + w, y);
        y += 8;

        // ---- Mã vạch ----
        DrawCode39(g, o.TrackingCode, new RectangleF(x + 10, y, w - 20, 54));
        y += 58;
        var codeSize = g.MeasureString(o.TrackingCode, monoFont);
        g.DrawString(o.TrackingCode, monoFont, Brushes.Black, x + (w - codeSize.Width) / 2, y);
        y += codeSize.Height + 4;

        g.DrawString($"Ngày tạo: {o.CreatedAt:dd/MM/yyyy HH:mm}      Khu vực: {o.ZoneName}", smallFont, Brushes.Black, x, y);
        y += 16;
        g.DrawLine(thinPen, x, y, x + w, y);
        y += 6;

        // ---- Người gửi ----
        y = DrawParty(g, "NGƯỜI GỬI", o.SenderName, o.SenderPhone, o.SenderAddress,
            boldFont, normalFont, normalFont, x, y, w);
        g.DrawLine(thinPen, x, y, x + w, y);
        y += 6;

        // ---- Người nhận (nổi bật hơn) ----
        y = DrawParty(g, "NGƯỜI NHẬN", o.ReceiverName, o.ReceiverPhone, o.ReceiverAddress,
            boldFont, bigFont, boldFont, x, y, w);
        g.DrawLine(thinPen, x, y, x + w, y);
        y += 8;

        // ---- COD ----
        const float codHeight = 44;
        g.DrawRectangle(thickPen, x, y, w, codHeight);
        g.DrawString("THU HỘ (COD)", boldFont, Brushes.Black, x + 8, y + 14);
        var codText = o.CodAmount > 0 ? UiFormat.Money(o.CodAmount) : "KHÔNG THU";
        var codSize = g.MeasureString(codText, codFont);
        g.DrawString(codText, codFont, Brushes.Black, x + w - codSize.Width - 8, y + (codHeight - codSize.Height) / 2);
        y += codHeight + 6;

        g.DrawString(
            $"Loại hàng: {o.GoodsTypeName}    KL: {o.WeightKg:0.##} kg    Phí VC: {UiFormat.Money(o.ShippingFee)}",
            smallFont, Brushes.Black, x, y);
        y += 16;

        if (!string.IsNullOrWhiteSpace(o.Note))
        {
            var noteHeight = g.MeasureString("Ghi chú: " + o.Note, normalFont, (int)w).Height;
            g.DrawString("Ghi chú: " + o.Note, normalFont, Brushes.Black, new RectangleF(x, y, w, noteHeight));
            y += noteHeight + 4;
        }

        if (!string.IsNullOrEmpty(o.DriverName))
        {
            g.DrawString($"Tài xế: {o.DriverName}  •  {o.DriverPlate}", smallFont, Brushes.Black, x, y);
            y += 16;
        }

        // ---- Chữ ký: lấp phần còn lại của trang ----
        var signHeight = area.Bottom - y - 2;
        if (signHeight > 40)
        {
            g.DrawRectangle(thinPen, x, y, w, signHeight);
            g.DrawString("Chữ ký người nhận (ghi rõ họ tên)", smallFont, Brushes.Black, x + 6, y + 4);
        }

        e.HasMorePages = false;
    }

    /// <summary>Vẽ một khối thông tin (nhãn + tên/SĐT + địa chỉ tự xuống dòng). Trả về tọa độ y mới.</summary>
    private static float DrawParty(Graphics g, string label, string name, string phone, string address,
        Font labelFont, Font nameFont, Font addressFont, float x, float y, float w)
    {
        g.DrawString(label, labelFont, Brushes.Black, x, y);
        y += g.MeasureString(label, labelFont).Height;

        var nameText = $"{name}  -  {phone}";
        var nameHeight = g.MeasureString(nameText, nameFont, (int)w).Height;
        g.DrawString(nameText, nameFont, Brushes.Black, new RectangleF(x, y, w, nameHeight));
        y += nameHeight;

        var addressHeight = g.MeasureString(address, addressFont, (int)w).Height;
        g.DrawString(address, addressFont, Brushes.Black, new RectangleF(x, y, w, addressHeight));
        return y + addressHeight + 6;
    }

    /// <summary>Vẽ mã vạch Code 39. Ký tự không hỗ trợ thì bỏ qua mã vạch (vẫn in mã dạng chữ bên dưới).</summary>
    private static void DrawCode39(Graphics g, string value, RectangleF area)
    {
        var text = "*" + value.ToUpperInvariant() + "*";
        if (text.Any(c => !Code39.ContainsKey(c))) return;

        // Tổng số "đơn vị hẹp": mỗi phần tử hẹp = 1, rộng = 3; giữa các ký tự có 1 khoảng trắng hẹp.
        float totalUnits = text.Sum(c => Code39[c].Sum(p => p == 'w' ? 3 : 1)) + (text.Length - 1);
        var unit = area.Width / totalUnits;

        var previous = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.None;   // vạch sắc nét, dễ quét

        var x = area.Left;
        foreach (var ch in text)
        {
            var pattern = Code39[ch];
            for (var i = 0; i < pattern.Length; i++)
            {
                var width = (pattern[i] == 'w' ? 3 : 1) * unit;
                if (i % 2 == 0)   // vị trí chẵn là vạch đen, lẻ là khoảng trắng
                    g.FillRectangle(Brushes.Black, x, area.Top, width, area.Height);
                x += width;
            }
            x += unit;
        }

        g.SmoothingMode = previous;
    }
}
