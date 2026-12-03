using System.Diagnostics;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.BLL.Workflow;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Filters;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.GUI.Forms;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Printing;
using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Views;

/// <summary>
/// Quản lý đơn hàng: tìm kiếm / lọc đa điều kiện, phân trang, tạo - sửa - hủy đơn, gán tài xế,
/// cập nhật hành trình và xuất CSV. Các nút thao tác chỉ hiện khi người dùng có quyền, và nút đổi trạng thái
/// chỉ hiện những bước hợp lệ theo luồng của đơn đang chọn.
/// </summary>
public partial class ucOrderManagement : UserControl, IRefreshableView
{
    private static readonly int[] PageSizes = { 20, 50, 100 };

    private readonly OrderService _orders = new();
    private readonly DispatchService _dispatch = new();
    private readonly ReportService _reports = new();

    private OrderSearchFilter _filter = new();
    private int _pageIndex = 1;
    private int _pageSize = PageSizes[0];
    private int _totalCount;
    private int _totalPages = 1;
    private int _loadVersion;
    private int? _keepSelectionId;
    private bool _busy;
    private bool _suspendUi;
    private bool _suppressSearch;

    public ucOrderManagement()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        StyleControls();
        FillStatusCombo();
        ApplyPermissions();

        cboPageSize.SelectedIndex = 0;      // chọn trước khi gắn sự kiện để không kích hoạt tải thừa
        _filter = BuildFilter();

        btnSearch.Click += async (_, _) => await SearchAsync();
        btnReset.Click += async (_, _) => { ResetFilters(); await SearchAsync(); };
        txtTracking.KeyDown += SearchBox_KeyDown;
        txtPhone.KeyDown += SearchBox_KeyDown;
        cboStatus.SelectedIndexChanged += async (_, _) => { if (!_suppressSearch) await SearchAsync(); };
        cboPageSize.SelectedIndexChanged += async (_, _) =>
        {
            _pageSize = PageSizes[Math.Max(0, cboPageSize.SelectedIndex)];
            await SearchAsync();
        };

        btnPrev.Click += async (_, _) => await LoadPageAsync(_pageIndex - 1);
        btnNext.Click += async (_, _) => await LoadPageAsync(_pageIndex + 1);

        btnCreate.Click += async (_, _) => await CreateAsync();
        btnEdit.Click += async (_, _) => await EditSelectedAsync();
        btnAssign.Click += async (_, _) => await AssignSelectedAsync();
        btnCancelOrder.Click += async (_, _) => await CancelSelectedAsync();
        btnDetail.Click += (_, _) => ShowDetail();
        btnPrint.Click += (_, _) => PrintSelected();
        btnExport.Click += async (_, _) => await ExportAsync();

        grid.SelectionChanged += (_, _) => UpdateActionUi();
        grid.CellFormatting += Grid_CellFormatting;
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) ShowDetail(); };
        grid.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) { ShowDetail(); e.Handled = true; }
        };

        UpdatePagingUi();
        UpdateActionUi();
    }

    private Order? SelectedOrder => grid.CurrentRow?.DataBoundItem as Order;

    // ------------------------------------------------------------------
    // Khởi tạo giao diện
    // ------------------------------------------------------------------

    private void StyleControls()
    {
        FlatTheme.StyleGrid(grid);

        foreach (var box in new[] { txtTracking, txtPhone })
            box.Font = FlatTheme.BaseFont;

        FlatTheme.StylePrimaryButton(btnSearch);
        FlatTheme.StyleSecondaryButton(btnReset);

        FlatTheme.StylePrimaryButton(btnCreate);
        FlatTheme.StyleSecondaryButton(btnEdit);
        FlatTheme.StyleSecondaryButton(btnAssign);
        FlatTheme.StyleSecondaryButton(btnCancelOrder);
        btnCancelOrder.ForeColor = FlatTheme.Danger;
        FlatTheme.StyleSecondaryButton(btnDetail);
        FlatTheme.StyleSecondaryButton(btnPrint);
        FlatTheme.StyleSecondaryButton(btnExport);

        FlatTheme.StyleSecondaryButton(btnPrev);
        FlatTheme.StyleSecondaryButton(btnNext);
    }

    private void FillStatusCombo()
    {
        cboStatus.Items.Add("Tất cả trạng thái");
        foreach (var status in Enum.GetValues<OrderStatus>())
            cboStatus.Items.Add(status.ToDisplayName());

        cboStatus.SelectedIndex = 0;
    }

    private void ApplyPermissions()
    {
        btnCreate.Visible = SessionContext.Has(Permission.CreateOrder);
        btnEdit.Visible = SessionContext.Has(Permission.EditOrder);
        btnAssign.Visible = SessionContext.Has(Permission.AssignDriver);
        btnCancelOrder.Visible = SessionContext.Has(Permission.CancelOrder);
        btnExport.Visible = SessionContext.Has(Permission.ExportReports);
        btnPrint.Visible = SessionContext.Has(Permission.PrintWaybill);
    }

    // ------------------------------------------------------------------
    // Tìm kiếm & phân trang
    // ------------------------------------------------------------------

    private OrderSearchFilter BuildFilter()
    {
        var filter = new OrderSearchFilter
        {
            TrackingCode = NullIfEmpty(txtTracking.Text),
            Phone = NullIfEmpty(txtPhone.Text),
            FromDate = dtpFrom.Checked ? dtpFrom.Value.Date : null,
            ToDate = dtpTo.Checked ? dtpTo.Value.Date : null,
            PageSize = _pageSize
        };

        if (cboStatus.SelectedIndex > 0)
            filter.Status = (OrderStatus)(cboStatus.SelectedIndex - 1);

        return filter;
    }

    private static string? NullIfEmpty(string text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    private void ResetFilters()
    {
        _suppressSearch = true;
        txtTracking.Clear();
        txtPhone.Clear();
        cboStatus.SelectedIndex = 0;
        dtpFrom.Checked = false;
        dtpTo.Checked = false;
        _suppressSearch = false;
    }

    private void SearchBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.Handled = true;
        e.SuppressKeyPress = true;
        _ = SearchAsync();
    }

    private async Task SearchAsync()
    {
        _filter = BuildFilter();
        _keepSelectionId = null;
        await LoadPageAsync(1);
    }

    /// <summary>Được MainForm gọi mỗi khi mở màn hình: nạp lại trang hiện tại, giữ nguyên bộ lọc.</summary>
    public Task RefreshDataAsync()
    {
        _keepSelectionId = SelectedOrder?.OrderId;
        return LoadPageAsync(_pageIndex);
    }

    private async Task LoadPageAsync(int page)
    {
        var version = ++_loadVersion;
        SetBusy(true);

        try
        {
            _filter.PageIndex = Math.Max(1, page);
            _filter.PageSize = _pageSize;

            var result = await _orders.SearchAsync(_filter);
            if (version != _loadVersion || IsDisposed) return;

            // Trang hiện tại vượt quá số trang (vd: vừa xóa/lọc bớt dữ liệu) -> về trang cuối.
            if (result.Items.Count == 0 && result.TotalCount > 0 && _filter.PageIndex > 1)
            {
                await LoadPageAsync(result.TotalPages);
                return;
            }

            _pageIndex = result.PageIndex;
            _totalCount = result.TotalCount;
            _totalPages = result.TotalPages;

            _suspendUi = true;
            try
            {
                grid.DataSource = result.Items.ToList();
                RestoreSelection();
            }
            finally
            {
                _suspendUi = false;
            }
        }
        catch (Exception ex)
        {
            if (version == _loadVersion && !IsDisposed) UiMessage.ShowError(FindForm(), ex);
        }
        finally
        {
            if (version == _loadVersion && !IsDisposed) SetBusy(false);
        }
    }

    private void RestoreSelection()
    {
        if (grid.Rows.Count == 0) return;

        DataGridViewRow? row = null;
        if (_keepSelectionId.HasValue)
        {
            row = grid.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => r.DataBoundItem is Order o && o.OrderId == _keepSelectionId.Value);
        }

        row ??= grid.Rows[0];
        grid.CurrentCell = row.Cells[0];
        row.Selected = true;
        _keepSelectionId = null;
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        UseWaitCursor = busy;
        UpdatePagingUi();
        UpdateActionUi();
    }

    private void UpdatePagingUi()
    {
        if (_totalCount == 0)
        {
            lblSummary.Text = "Không có đơn hàng nào phù hợp.";
        }
        else
        {
            var first = (_pageIndex - 1) * _pageSize + 1;
            var last = Math.Min(_totalCount, _pageIndex * _pageSize);
            lblSummary.Text = $"Hiển thị {first}–{last} / {UiFormat.Number(_totalCount)} đơn hàng";
        }

        lblPage.Text = $"Trang {_pageIndex}/{_totalPages}";
        btnPrev.Enabled = !_busy && _pageIndex > 1;
        btnNext.Enabled = !_busy && _pageIndex < _totalPages;
    }

    // ------------------------------------------------------------------
    // Trạng thái các nút theo đơn đang chọn
    // ------------------------------------------------------------------

    private void UpdateActionUi()
    {
        if (_suspendUi) return;

        var order = SelectedOrder;
        IReadOnlyList<OrderStatus> allowed = order is null || _busy
            ? Array.Empty<OrderStatus>()
            : _dispatch.GetAllowedActions(order);

        btnCreate.Enabled = !_busy;
        btnExport.Enabled = !_busy;
        btnDetail.Enabled = !_busy && order != null;
        btnPrint.Enabled = !_busy && order != null;

        btnEdit.Enabled = !_busy && order != null && SessionContext.Has(Permission.EditOrder)
                          && order.Status is OrderStatus.Pending or OrderStatus.Assigned;

        btnAssign.Text = order?.Status == OrderStatus.Assigned ? "Đổi tài xế" : "Gán tài xế";
        btnAssign.Enabled = allowed.Contains(OrderStatus.Assigned);
        btnCancelOrder.Enabled = allowed.Contains(OrderStatus.Cancelled);

        RebuildActionButtons(order, allowed);
    }

    /// <summary>Tạo các nút đổi trạng thái (Đã lấy hàng, Đang giao, Giao thành công...) theo luồng hợp lệ của đơn.</summary>
    private void RebuildActionButtons(Order? order, IReadOnlyList<OrderStatus> allowed)
    {
        foreach (var old in flowActions.Controls.Cast<Control>().ToList())
        {
            flowActions.Controls.Remove(old);
            old.Dispose();
        }

        if (order is null) return;

        foreach (var target in allowed.Where(t => t is not (OrderStatus.Assigned or OrderStatus.Cancelled)))
        {
            var button = new Button
            {
                Text = ActionText(order.Status, target),
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(110, 36),
                Margin = new Padding(0, 0, 8, 0),
                Padding = new Padding(10, 0, 10, 0)
            };
            StyleActionButton(button, target);

            var snapshot = order;
            var captured = target;
            button.Click += async (_, _) => await ChangeStatusAsync(snapshot, captured);
            flowActions.Controls.Add(button);
        }
    }

    private static string ActionText(OrderStatus current, OrderStatus target) => (current, target) switch
    {
        (_, OrderStatus.PickedUp) => "Đã lấy hàng",
        (OrderStatus.Failed, OrderStatus.Delivering) => "Giao lại",
        (_, OrderStatus.Delivering) => "Bắt đầu giao",
        (_, OrderStatus.Delivered) => "Giao thành công",
        (_, OrderStatus.Failed) => "Giao thất bại",
        (_, OrderStatus.Returned) => "Hoàn hàng",
        _ => target.ToDisplayName()
    };

    private static void StyleActionButton(Button button, OrderStatus target)
    {
        var color = target switch
        {
            OrderStatus.Delivered => FlatTheme.Success,
            OrderStatus.Failed => FlatTheme.Danger,
            OrderStatus.Returned => FlatTheme.Warning,
            _ => FlatTheme.Primary
        };

        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(color, 0.08f);
        button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(color, 0.15f);
        button.UseVisualStyleBackColor = false;
        button.BackColor = color;
        button.ForeColor = Color.White;
        button.Font = FlatTheme.BoldFont;
        button.Cursor = Cursors.Hand;
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || grid.Rows[e.RowIndex].DataBoundItem is not Order order) return;

        if (e.ColumnIndex == colStatus.Index)
        {
            e.CellStyle.ForeColor = FlatTheme.StatusColor(order.Status);
            e.CellStyle.Font = FlatTheme.BoldFont;
        }
        else if (e.ColumnIndex == colDriver.Index && string.IsNullOrEmpty(order.DriverName))
        {
            e.Value = "Chưa gán";
            e.CellStyle.ForeColor = FlatTheme.TextMuted;
            e.FormattingApplied = true;
        }
    }

    // ------------------------------------------------------------------
    // Thao tác
    // ------------------------------------------------------------------

    /// <summary>Chạy một thao tác: lỗi được hiển thị thân thiện, sau đó nạp lại lưới để tránh dữ liệu cũ.</summary>
    private async Task RunAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            UiMessage.ShowError(FindForm(), ex);

            _keepSelectionId = SelectedOrder?.OrderId;
            await LoadPageAsync(_pageIndex);
        }
    }

    private async Task CreateAsync()
    {
        using var form = new OrderEditForm(null);
        if (form.ShowDialog(FindForm()) != DialogResult.OK || form.SavedOrder is null) return;

        var order = form.SavedOrder;
        _keepSelectionId = order.OrderId;
        await LoadPageAsync(1);

        UiMessage.ShowInfo(FindForm(),
            $"Đã tạo đơn hàng {order.TrackingCode}.\nPhí vận chuyển: {UiFormat.Money(order.ShippingFee)}");
    }

    private async Task EditSelectedAsync()
    {
        var selected = SelectedOrder;
        if (selected is null) return;

        await RunAsync(async () =>
        {
            var latest = await _orders.GetByIdAsync(selected.OrderId);   // luôn sửa trên dữ liệu mới nhất
            using var form = new OrderEditForm(latest);

            if (form.ShowDialog(FindForm()) == DialogResult.OK && form.SavedOrder != null)
            {
                _keepSelectionId = form.SavedOrder.OrderId;
                await LoadPageAsync(_pageIndex);
            }
        });
    }

    private async Task AssignSelectedAsync()
    {
        var selected = SelectedOrder;
        if (selected is null) return;

        await RunAsync(async () =>
        {
            var latest = await _orders.GetByIdAsync(selected.OrderId);
            using var form = new AssignDriverForm(latest);

            if (form.ShowDialog(FindForm()) == DialogResult.OK && form.UpdatedOrder != null)
            {
                _keepSelectionId = form.UpdatedOrder.OrderId;
                await LoadPageAsync(_pageIndex);
            }
        });
    }

    private async Task CancelSelectedAsync()
    {
        var order = SelectedOrder;
        if (order is null) return;

        var reason = ReasonInputForm.Ask(FindForm(), $"Hủy đơn {order.TrackingCode}",
            "Nhập lý do hủy đơn (bắt buộc):");
        if (reason is null) return;

        await RunAsync(async () =>
        {
            var updated = await _dispatch.CancelOrderAsync(order.OrderId, reason);
            _keepSelectionId = updated.OrderId;
            await LoadPageAsync(_pageIndex);
        });
    }

    private async Task ChangeStatusAsync(Order order, OrderStatus target)
    {
        string? note = null;

        if (OrderWorkflow.RequiresReason(target))
        {
            note = ReasonInputForm.Ask(FindForm(),
                $"{ActionText(order.Status, target)} - {order.TrackingCode}", "Nhập lý do (bắt buộc):");
            if (note is null) return;
        }
        else if (target == OrderStatus.Delivered)
        {
            var cod = order.CodAmount > 0 ? $"\nTiền COD đã thu: {UiFormat.Money(order.CodAmount)}" : string.Empty;
            if (!UiMessage.Confirm(FindForm(), $"Xác nhận đơn {order.TrackingCode} đã giao thành công?{cod}"))
                return;
        }

        await RunAsync(async () =>
        {
            var updated = await _dispatch.UpdateStatusAsync(order.OrderId, target, note);
            _keepSelectionId = updated.OrderId;
            await LoadPageAsync(_pageIndex);
        });
    }

    private void PrintSelected()
    {
        var order = SelectedOrder;
        if (order is null || _busy) return;

        WaybillPrinter.ShowPreview(FindForm(), order);
    }

    private void ShowDetail()
    {
        var order = SelectedOrder;
        if (order is null || _busy) return;

        using var form = new OrderDetailForm(order.OrderId);
        form.ShowDialog(FindForm());
    }

    private async Task ExportAsync()
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Xuất danh sách đơn hàng",
            Filter = "Tệp CSV (*.csv)|*.csv",
            FileName = $"DonHang_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };

        if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;

        await RunAsync(async () =>
        {
            SetBusy(true);
            try
            {
                // Xuất theo đúng bộ lọc đang áp dụng, không giới hạn theo trang.
                var count = await _reports.ExportOrdersAsync(_filter, dialog.FileName);

                if (UiMessage.Confirm(FindForm(), $"Đã xuất {UiFormat.Number(count)} đơn hàng.\nMở file ngay bây giờ?"))
                    Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
            }
            finally
            {
                SetBusy(false);
            }
        });
    }
}
