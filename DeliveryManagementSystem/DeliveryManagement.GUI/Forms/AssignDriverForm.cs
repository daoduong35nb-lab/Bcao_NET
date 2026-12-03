using DeliveryManagement.BLL.Services;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Forms;

/// <summary>Chọn tài xế để gán (hoặc đổi tài xế) cho một đơn hàng.</summary>
public sealed class AssignDriverForm : Form
{
    private readonly DispatchService _dispatch = new();
    private readonly Order _order;

    private readonly Label _lblTitle = new() { Font = FlatTheme.HeadingFont, AutoSize = false };
    private readonly Label _lblInfo = new() { ForeColor = FlatTheme.TextMuted, AutoSize = false };
    private readonly CheckBox _chkReady = new() { Text = "Chỉ hiện tài xế đang sẵn sàng", AutoSize = true };
    private readonly DataGridView _grid = new();
    private readonly Button _btnAssign = new();
    private readonly Button _btnCancel = new() { Text = "Hủy" };
    private bool _loading;

    /// <summary>Đơn hàng sau khi gán thành công (null nếu người dùng hủy).</summary>
    public Order? UpdatedOrder { get; private set; }

    public AssignDriverForm(Order order)
    {
        _order = order;

        var isReassign = order.Status == OrderStatus.Assigned;
        Text = isReassign ? "Đổi tài xế" : "Gán tài xế";
        _btnAssign.Text = isReassign ? "Đổi tài xế" : "Gán tài xế";

        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(760, 520);
        BackColor = Color.White;

        _lblTitle.SetBounds(24, 18, 712, 28);
        _lblTitle.Text = $"{Text} cho đơn {order.TrackingCode}";

        _lblInfo.SetBounds(24, 50, 712, 40);
        _lblInfo.Text =
            $"Người nhận: {order.ReceiverName} • {order.ReceiverPhone}\r\n" +
            $"Giao tới: {order.ReceiverAddress}  (Khu vực: {order.ZoneName})";

        _chkReady.Location = new Point(24, 100);

        BuildGrid();
        _grid.SetBounds(24, 130, 712, 310);

        _btnAssign.SetBounds(424, 458, 150, 44);
        _btnCancel.SetBounds(586, 458, 150, 44);
        FlatTheme.StylePrimaryButton(_btnAssign);
        FlatTheme.StyleSecondaryButton(_btnCancel);

        Controls.AddRange(new Control[] { _lblTitle, _lblInfo, _chkReady, _grid, _btnAssign, _btnCancel });

        CancelButton = _btnCancel;
        _btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
        _btnAssign.Click += async (_, _) => await AssignAsync();
        _grid.CellDoubleClick += async (_, e) => { if (e.RowIndex >= 0) await AssignAsync(); };
        _grid.CellFormatting += Grid_CellFormatting;
        _chkReady.CheckedChanged += async (_, _) => await LoadDriversAsync();
        Shown += async (_, _) => await LoadDriversAsync();
    }

    private void BuildGrid()
    {
        FlatTheme.StyleGrid(_grid);
        _grid.AutoGenerateColumns = false;
        _grid.Columns.AddRange(
            Column("DriverCode", "Mã TX", 80),
            Column("FullName", "Tài xế", 0),
            Column("LicensePlate", "Biển số", 110),
            Column("ZoneName", "Khu vực", 110),
            Column("StatusName", "Trạng thái", 100),
            Column("ActiveOrderCount", "Đang xử lý", 90));
    }

    private static DataGridViewTextBoxColumn Column(string property, string header, int width) => new()
    {
        DataPropertyName = property,
        HeaderText = header,
        SortMode = DataGridViewColumnSortMode.NotSortable,
        AutoSizeMode = width == 0 ? DataGridViewAutoSizeColumnMode.Fill : DataGridViewAutoSizeColumnMode.None,
        Width = width == 0 ? 100 : width
    };

    private async Task LoadDriversAsync()
    {
        if (_loading) return;
        _loading = true;
        _btnAssign.Enabled = false;

        try
        {
            var drivers = await _dispatch.GetAvailableDriversAsync(_order.ZoneId, _chkReady.Checked);
            if (IsDisposed) return;

            _grid.DataSource = drivers;
            _btnAssign.Enabled = drivers.Count > 0;
        }
        catch (Exception ex)
        {
            if (!IsDisposed) UiMessage.ShowError(this, ex);
        }
        finally
        {
            _loading = false;
        }
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || _grid.Rows[e.RowIndex].DataBoundItem is not Driver driver) return;

        // Làm nổi bật tài xế đúng khu vực của đơn và đánh dấu tài xế đang được gán.
        if (driver.ZoneId == _order.ZoneId)
            e.CellStyle.BackColor = ColorTranslator.FromHtml("#EFF6FF");

        if (driver.DriverId == _order.DriverId)
            e.CellStyle.Font = FlatTheme.BoldFont;
    }

    private async Task AssignAsync()
    {
        if (_grid.CurrentRow?.DataBoundItem is not Driver driver)
        {
            UiMessage.ShowInfo(this, "Vui lòng chọn một tài xế.");
            return;
        }

        _btnAssign.Enabled = false;
        try
        {
            UpdatedOrder = await _dispatch.AssignDriverAsync(_order.OrderId, driver.DriverId);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            UiMessage.ShowError(this, ex);
        }
        finally
        {
            if (!IsDisposed) _btnAssign.Enabled = true;
        }
    }
}
