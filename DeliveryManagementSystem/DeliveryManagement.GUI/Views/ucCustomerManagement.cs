using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.GUI.Forms;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Views;

/// <summary>
/// Quản lý khách hàng: tìm kiếm, thêm - sửa - ngừng hoạt động. Chọn một khách hàng để xem
/// lịch sử gửi hàng ngay bên dưới (nạp sau 250ms để không truy vấn liên tục khi di chuyển dòng).
/// </summary>
public partial class ucCustomerManagement : UserControl, IRefreshableView
{
    private readonly CustomerService _customers = new();

    private int _loadVersion;
    private int _historyVersion;
    private int? _keepSelectionId;
    private bool _busy;
    private bool _suspendUi;

    public ucCustomerManagement()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        FlatTheme.StyleGrid(gridCustomers);
        FlatTheme.StyleGrid(gridHistory);
        txtSearch.Font = FlatTheme.BaseFont;
        FlatTheme.StylePrimaryButton(btnSearch);
        FlatTheme.StylePrimaryButton(btnAdd);
        FlatTheme.StyleSecondaryButton(btnEdit);
        FlatTheme.StyleSecondaryButton(btnToggleActive);

        btnSearch.Click += async (_, _) => await LoadAsync();
        txtSearch.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = true;
            e.SuppressKeyPress = true;
            _ = LoadAsync();
        };
        chkInactive.CheckedChanged += async (_, _) => await LoadAsync();

        btnAdd.Click += async (_, _) => await AddAsync();
        btnEdit.Click += async (_, _) => await EditAsync();
        btnToggleActive.Click += async (_, _) => await ToggleActiveAsync();

        gridCustomers.SelectionChanged += (_, _) =>
        {
            UpdateButtons();
            if (_suspendUi) return;
            tmrHistory.Stop();
            tmrHistory.Start();
        };
        gridCustomers.CellFormatting += GridCustomers_CellFormatting;
        gridCustomers.CellDoubleClick += async (_, e) => { if (e.RowIndex >= 0) await EditAsync(); };
        gridHistory.CellFormatting += GridHistory_CellFormatting;

        UpdateButtons();
    }

    private Customer? SelectedCustomer => gridCustomers.CurrentRow?.DataBoundItem as Customer;

    public Task RefreshDataAsync()
    {
        _keepSelectionId = SelectedCustomer?.CustomerId;
        return LoadAsync();
    }

    // ------------------------------------------------------------------
    // Nạp dữ liệu
    // ------------------------------------------------------------------

    private async Task LoadAsync()
    {
        var version = ++_loadVersion;
        SetBusy(true);

        try
        {
            var keyword = string.IsNullOrWhiteSpace(txtSearch.Text) ? null : txtSearch.Text.Trim();
            var list = await _customers.GetAllAsync(keyword, chkInactive.Checked);
            if (version != _loadVersion || IsDisposed) return;

            _suspendUi = true;
            try
            {
                gridCustomers.DataSource = list;
                RestoreSelection();
            }
            finally
            {
                _suspendUi = false;
            }

            lblCount.Text = $"{list.Count} khách hàng";
            tmrHistory.Stop();
            tmrHistory.Start();   // nạp lịch sử của khách đang chọn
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
        if (gridCustomers.Rows.Count == 0)
        {
            gridHistory.DataSource = null;
            lblHistoryTitle.Text = "Lịch sử gửi hàng";
            return;
        }

        DataGridViewRow? row = null;
        if (_keepSelectionId.HasValue)
        {
            row = gridCustomers.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => r.DataBoundItem is Customer c && c.CustomerId == _keepSelectionId.Value);
        }

        row ??= gridCustomers.Rows[0];
        gridCustomers.CurrentCell = row.Cells[0];
        row.Selected = true;
        _keepSelectionId = null;
    }

    private async void TmrHistory_Tick(object? sender, EventArgs e)
    {
        tmrHistory.Stop();
        await LoadHistoryAsync();
    }

    private async Task LoadHistoryAsync()
    {
        var customer = SelectedCustomer;
        if (customer is null)
        {
            gridHistory.DataSource = null;
            lblHistoryTitle.Text = "Lịch sử gửi hàng";
            return;
        }

        var version = ++_historyVersion;

        try
        {
            var orders = await _customers.GetOrderHistoryAsync(customer.CustomerId);
            if (version != _historyVersion || IsDisposed) return;

            gridHistory.DataSource = orders;
            lblHistoryTitle.Text = $"Lịch sử gửi hàng của {customer.FullName} ({orders.Count} đơn)";
        }
        catch (Exception ex)
        {
            if (version == _historyVersion && !IsDisposed)
            {
                gridHistory.DataSource = null;
                lblHistoryTitle.Text = "Không tải được lịch sử gửi hàng: " + ErrorMessageHelper.ToUserMessage(ex);
            }
        }
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        UseWaitCursor = busy;
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        if (_suspendUi) return;

        var c = SelectedCustomer;
        btnAdd.Enabled = !_busy;
        btnEdit.Enabled = !_busy && c != null;
        btnToggleActive.Enabled = !_busy && c != null;
        btnToggleActive.Text = c is { IsActive: false } ? "Kích hoạt lại" : "Ngừng hoạt động";
    }

    private void GridCustomers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || gridCustomers.Rows[e.RowIndex].DataBoundItem is not Customer customer) return;

        if (e.ColumnIndex == colActive.Index)
        {
            e.Value = customer.IsActive ? "Hoạt động" : "Đã ngừng";
            e.FormattingApplied = true;
            e.CellStyle.ForeColor = customer.IsActive ? FlatTheme.Success : FlatTheme.Danger;
        }
        else if (!customer.IsActive)
        {
            e.CellStyle.ForeColor = FlatTheme.TextMuted;
        }
    }

    private void GridHistory_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != hColStatus.Index) return;
        if (gridHistory.Rows[e.RowIndex].DataBoundItem is not Order order) return;

        e.CellStyle.ForeColor = FlatTheme.StatusColor(order.Status);
        e.CellStyle.Font = FlatTheme.BoldFont;
    }

    // ------------------------------------------------------------------
    // Thao tác
    // ------------------------------------------------------------------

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

            _keepSelectionId = SelectedCustomer?.CustomerId;
            await LoadAsync();
        }
    }

    private async Task AddAsync()
    {
        using var form = new CustomerEditForm(null);
        if (form.ShowDialog(FindForm()) != DialogResult.OK || form.SavedCustomer is null) return;

        _keepSelectionId = form.SavedCustomer.CustomerId;
        await LoadAsync();
    }

    private async Task EditAsync()
    {
        var selected = SelectedCustomer;
        if (selected is null) return;

        await RunAsync(async () =>
        {
            var latest = await _customers.GetByIdAsync(selected.CustomerId);
            using var form = new CustomerEditForm(latest);

            if (form.ShowDialog(FindForm()) == DialogResult.OK)
            {
                _keepSelectionId = latest.CustomerId;
                await LoadAsync();
            }
        });
    }

    private async Task ToggleActiveAsync()
    {
        var selected = SelectedCustomer;
        if (selected is null) return;

        var activate = !selected.IsActive;
        var question = activate
            ? $"Kích hoạt lại khách hàng {selected.FullName}?"
            : $"Ngừng hoạt động khách hàng {selected.FullName}?\nLịch sử đơn hàng vẫn được giữ nguyên.";

        if (!UiMessage.Confirm(FindForm(), question)) return;

        await RunAsync(async () =>
        {
            await _customers.SetActiveAsync(selected.CustomerId, activate);
            _keepSelectionId = selected.CustomerId;
            await LoadAsync();
        });
    }
}
