using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Printing;
using DeliveryManagement.GUI.Theme;
using DeliveryManagement.GUI.Widgets;

namespace DeliveryManagement.GUI.Forms;

/// <summary>Chi tiết đơn hàng và toàn bộ hành trình thay đổi trạng thái.</summary>
public sealed class OrderDetailForm : Form
{
    private readonly OrderService _orders = new();
    private readonly int _orderId;

    private readonly Label _lblCode = new() { Font = FlatTheme.TitleFont, AutoSize = true };
    private readonly Label _lblStatus = new()
    {
        AutoSize = true, ForeColor = Color.White, Font = FlatTheme.BoldFont, Padding = new Padding(10, 4, 10, 4)
    };

    private readonly TableLayoutPanel _info = new()
    {
        ColumnCount = 2, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top
    };

    private readonly DataGridView _grid = new();
    private readonly Button _btnPrint = new();
    private Order? _order;

    public OrderDetailForm(int orderId)
    {
        _orderId = orderId;

        Text = "Chi tiết đơn hàng";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1000, 640);
        MinimumSize = new Size(880, 540);
        BackColor = FlatTheme.Background;
        ShowInTaskbar = false;

        // ---- Tiêu đề ----
        var header = new CardPanel { Dock = DockStyle.Top, Height = 72, Padding = new Padding(20, 12, 20, 8) };
        var headerFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, FlowDirection = FlowDirection.LeftToRight };
        _lblCode.Margin = new Padding(0, 4, 14, 0);
        _lblStatus.Margin = new Padding(0, 10, 0, 0);
        headerFlow.Controls.Add(_lblCode);
        headerFlow.Controls.Add(_lblStatus);
        header.Controls.Add(headerFlow);

        // ---- Thông tin đơn (trái) ----
        _info.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        _info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var infoCard = new CardPanel { Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0, 0, 8, 0) };
        infoCard.Controls.Add(_info);
        infoCard.Controls.Add(SectionTitle("Thông tin đơn hàng"));

        // ---- Hành trình (phải) ----
        FlatTheme.StyleGrid(_grid);
        _grid.AutoGenerateColumns = false;
        _grid.Dock = DockStyle.Fill;
        _grid.Columns.AddRange(
            Column("ChangedAt", "Thời gian", 130, "dd/MM/yyyy HH:mm"),
            Column("OldStatusName", "Từ", 110),
            Column("NewStatusName", "Đến", 120),
            Column("Note", "Ghi chú", 0),
            Column("ChangedByName", "Người cập nhật", 140));

        var historyCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(16, 16, 16, 8), Margin = new Padding(8, 0, 0, 0) };
        historyCard.Controls.Add(_grid);
        historyCard.Controls.Add(SectionTitle("Hành trình đơn hàng"));

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 12, 0, 0) };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.Controls.Add(infoCard, 0, 0);
        body.Controls.Add(historyCard, 1, 0);

        // ---- Chân form ----
        var footer = new Panel { Dock = DockStyle.Bottom, Height = 56 };
        var btnClose = new Button { Text = "Đóng", Size = new Size(120, 40), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        btnClose.Location = new Point(footer.Width - btnClose.Width, 14);
        FlatTheme.StyleSecondaryButton(btnClose);
        btnClose.Click += (_, _) => Close();
        footer.Controls.Add(btnClose);
        footer.Resize += (_, _) => btnClose.Left = footer.Width - btnClose.Width;

        _btnPrint.Text = "In phiếu vận đơn";
        _btnPrint.Size = new Size(170, 40);
        _btnPrint.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _btnPrint.Enabled = false;
        _btnPrint.Visible = SessionContext.Has(Permission.PrintWaybill);
        FlatTheme.StylePrimaryButton(_btnPrint);
        _btnPrint.Click += (_, _) => { if (_order != null) WaybillPrinter.ShowPreview(this, _order); };
        footer.Controls.Add(_btnPrint);
        footer.Resize += (_, _) => _btnPrint.Left = footer.Width - btnClose.Width - _btnPrint.Width - 12;
        _btnPrint.Top = 14;

        // Padding toàn form để các thẻ không dính sát mép.
        Padding = new Padding(16);
        Controls.Add(body);
        Controls.Add(footer);
        Controls.Add(header);

        CancelButton = btnClose;
        Shown += async (_, _) => await LoadAsync();
    }

    private static Label SectionTitle(string text) => new()
    {
        Text = text, Dock = DockStyle.Top, Height = 32, Font = FlatTheme.HeadingFont,
        TextAlign = ContentAlignment.MiddleLeft, ForeColor = FlatTheme.TextPrimary
    };

    private static DataGridViewTextBoxColumn Column(string property, string header, int width, string? format = null)
    {
        var column = new DataGridViewTextBoxColumn
        {
            DataPropertyName = property,
            HeaderText = header,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            AutoSizeMode = width == 0 ? DataGridViewAutoSizeColumnMode.Fill : DataGridViewAutoSizeColumnMode.None,
            Width = width == 0 ? 100 : width
        };
        if (format != null) column.DefaultCellStyle.Format = format;
        return column;
    }

    private async Task LoadAsync()
    {
        try
        {
            var order = await _orders.GetByIdAsync(_orderId);
            var history = await _orders.GetTrackingHistoryAsync(_orderId);
            if (IsDisposed) return;

            Render(order, history);
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            UiMessage.ShowError(this, ex);
            Close();
        }
    }

    private void Render(Order o, List<OrderTrackingHistory> history)
    {
        Text = $"Chi tiết đơn {o.TrackingCode}";
        _lblCode.Text = o.TrackingCode;
        _lblStatus.Text = o.StatusName;
        _lblStatus.BackColor = FlatTheme.StatusColor(o.Status);
        _order = o;
        _btnPrint.Enabled = true;

        AddInfo("Ngày tạo", $"{o.CreatedAt:dd/MM/yyyy HH:mm}  (bởi {o.CreatedByName})");
        AddInfo("Người gửi", $"{o.SenderName}\r\n{o.SenderPhone}");
        AddInfo("Địa chỉ gửi", o.SenderAddress);
        AddInfo("Người nhận", $"{o.ReceiverName}\r\n{o.ReceiverPhone}");
        AddInfo("Địa chỉ nhận", o.ReceiverAddress);
        AddInfo("Khu vực", o.ZoneName);
        AddInfo("Loại hàng", o.GoodsTypeName);
        AddInfo("Khối lượng", $"{o.WeightKg:0.##} kg");
        AddInfo("Phí vận chuyển", UiFormat.Money(o.ShippingFee));
        AddInfo("Tiền thu hộ (COD)", o.CodAmount > 0 ? UiFormat.Money(o.CodAmount) : "Không thu");
        AddInfo("Tài xế", o.DriverName is null ? "Chưa gán" : $"{o.DriverName}  •  {o.DriverPlate}");
        AddInfo("Ghi chú", o.Note);

        if (!string.IsNullOrWhiteSpace(o.FailReason))
            AddInfo("Lý do", o.FailReason, FlatTheme.Danger);

        if (o.DeliveredAt.HasValue)
            AddInfo("Giao lúc", $"{o.DeliveredAt:dd/MM/yyyy HH:mm}", FlatTheme.Success);

        _grid.DataSource = history;
    }

    private void AddInfo(string key, string? value, Color? valueColor = null)
    {
        var row = _info.RowCount;
        _info.RowCount = row + 1;
        _info.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        _info.Controls.Add(new Label
        {
            Text = key, AutoSize = true, ForeColor = FlatTheme.TextMuted,
            Margin = new Padding(0, 6, 8, 6), MaximumSize = new Size(110, 0)
        }, 0, row);

        _info.Controls.Add(new Label
        {
            Text = string.IsNullOrWhiteSpace(value) ? "—" : value,
            AutoSize = true, MaximumSize = new Size(260, 0), Margin = new Padding(0, 6, 0, 6),
            ForeColor = valueColor ?? FlatTheme.TextPrimary
        }, 1, row);
    }
}
