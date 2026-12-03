using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.GUI.Forms;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Views;

/// <summary>
/// Quản lý tài xế: danh sách, tìm kiếm / lọc, thêm - sửa (admin), đặt Sẵn sàng / Nghỉ, ngừng hoạt động.
/// Trạng thái "Đang giao" do hệ thống tự cập nhật theo đơn hàng nên không có nút đặt thủ công.
/// </summary>
public partial class ucDriverManagement : UserControl, IRefreshableView
{
    private readonly DriverService _drivers = new();

    private int _loadVersion;
    private int? _keepSelectionId;
    private bool _busy;
    private bool _suspendUi;
    private bool _suppressSearch;

    public ucDriverManagement()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        FlatTheme.StyleGrid(grid);
        txtSearch.Font = FlatTheme.BaseFont;
        FlatTheme.StylePrimaryButton(btnSearch);
        FlatTheme.StylePrimaryButton(btnAdd);
        FlatTheme.StyleSecondaryButton(btnEdit);
        FlatTheme.StyleSecondaryButton(btnSetReady);
        FlatTheme.StyleSecondaryButton(btnSetOff);
        FlatTheme.StyleSecondaryButton(btnToggleActive);

        cboStatus.Items.Add("Tất cả trạng thái");
        foreach (var status in Enum.GetValues<DriverStatus>())
            cboStatus.Items.Add(status.ToDisplayName());
        cboStatus.SelectedIndex = 0;

        btnAdd.Visible = SessionContext.Has(Permission.ManageDrivers);
        btnEdit.Visible = SessionContext.Has(Permission.ManageDrivers);
        btnToggleActive.Visible = SessionContext.Has(Permission.ManageDrivers);
        btnSetReady.Visible = SessionContext.Has(Permission.ChangeDriverStatus);
        btnSetOff.Visible = SessionContext.Has(Permission.ChangeDriverStatus);

        btnSearch.Click += async (_, _) => await LoadAsync();
        txtSearch.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = true;
            e.SuppressKeyPress = true;
            _ = LoadAsync();
        };
        cboStatus.SelectedIndexChanged += async (_, _) => { if (!_suppressSearch) await LoadAsync(); };
        chkInactive.CheckedChanged += async (_, _) => await LoadAsync();

        btnAdd.Click += async (_, _) => await AddAsync();
        btnEdit.Click += async (_, _) => await EditAsync();
        btnSetReady.Click += async (_, _) => await SetStatusAsync(DriverStatus.Ready);
        btnSetOff.Click += async (_, _) => await SetStatusAsync(DriverStatus.Off);
        btnToggleActive.Click += async (_, _) => await ToggleActiveAsync();

        grid.SelectionChanged += (_, _) => UpdateButtons();
        grid.CellFormatting += Grid_CellFormatting;
        grid.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0 && SessionContext.Has(Permission.ManageDrivers)) await EditAsync();
        };

        UpdateButtons();
    }

    private Driver? SelectedDriver => grid.CurrentRow?.DataBoundItem as Driver;

    public Task RefreshDataAsync()
    {
        _keepSelectionId = SelectedDriver?.DriverId;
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
            DriverStatus? status = null;
            if (cboStatus.SelectedIndex > 0) status = (DriverStatus)(cboStatus.SelectedIndex - 1);

            var keyword = string.IsNullOrWhiteSpace(txtSearch.Text) ? null : txtSearch.Text.Trim();
            var list = await _drivers.GetAllAsync(keyword, status, chkInactive.Checked);
            if (version != _loadVersion || IsDisposed) return;

            _suspendUi = true;
            try
            {
                grid.DataSource = list;
                RestoreSelection();
            }
            finally
            {
                _suspendUi = false;
            }

            lblSummary.Text =
                $"  {list.Count} tài xế   •   Sẵn sàng: {list.Count(d => d.Status == DriverStatus.Ready)}" +
                $"   •   Đang giao: {list.Count(d => d.Status == DriverStatus.Delivering)}" +
                $"   •   Nghỉ: {list.Count(d => d.Status == DriverStatus.Off)}";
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
                .FirstOrDefault(r => r.DataBoundItem is Driver d && d.DriverId == _keepSelectionId.Value);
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
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        if (_suspendUi) return;

        var d = SelectedDriver;
        var hasSelection = d != null && !_busy;

        btnAdd.Enabled = !_busy;
        btnEdit.Enabled = hasSelection;
        btnSetReady.Enabled = hasSelection && d!.IsActive && d.Status == DriverStatus.Off;
        btnSetOff.Enabled = hasSelection && d!.IsActive && d.Status == DriverStatus.Ready;
        btnToggleActive.Enabled = hasSelection;
        btnToggleActive.Text = d is { IsActive: false } ? "Kích hoạt lại" : "Ngừng hoạt động";
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || grid.Rows[e.RowIndex].DataBoundItem is not Driver driver) return;

        if (e.ColumnIndex == colStatus.Index)
        {
            e.CellStyle.ForeColor = driver.Status switch
            {
                DriverStatus.Ready => FlatTheme.Success,
                DriverStatus.Delivering => FlatTheme.Warning,
                _ => FlatTheme.TextMuted
            };
            e.CellStyle.Font = FlatTheme.BoldFont;
        }
        else if (e.ColumnIndex == colIsActive.Index)
        {
            e.Value = driver.IsActive ? "Hoạt động" : "Đã ngừng";
            e.FormattingApplied = true;
            e.CellStyle.ForeColor = driver.IsActive ? FlatTheme.Success : FlatTheme.Danger;
        }
        else if (!driver.IsActive)
        {
            e.CellStyle.ForeColor = FlatTheme.TextMuted;
        }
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

            _keepSelectionId = SelectedDriver?.DriverId;
            await LoadAsync();
        }
    }

    private async Task AddAsync()
    {
        using var form = new DriverEditForm(null);
        if (form.ShowDialog(FindForm()) != DialogResult.OK || form.SavedDriver is null) return;

        var saved = form.SavedDriver;
        _keepSelectionId = saved.DriverId;
        await LoadAsync();

        var account = saved.UserId.HasValue ? "\nĐã tạo kèm tài khoản đăng nhập cho tài xế." : string.Empty;
        UiMessage.ShowInfo(FindForm(), $"Đã thêm tài xế {saved.FullName} (mã {saved.DriverCode}).{account}");
    }

    private async Task EditAsync()
    {
        var selected = SelectedDriver;
        if (selected is null || !SessionContext.Has(Permission.ManageDrivers)) return;

        await RunAsync(async () =>
        {
            var latest = await _drivers.GetByIdAsync(selected.DriverId);
            using var form = new DriverEditForm(latest);

            if (form.ShowDialog(FindForm()) == DialogResult.OK)
            {
                _keepSelectionId = latest.DriverId;
                await LoadAsync();
            }
        });
    }

    private async Task SetStatusAsync(DriverStatus status)
    {
        var selected = SelectedDriver;
        if (selected is null) return;

        await RunAsync(async () =>
        {
            await _drivers.SetStatusAsync(selected.DriverId, status);
            _keepSelectionId = selected.DriverId;
            await LoadAsync();
        });
    }

    private async Task ToggleActiveAsync()
    {
        var selected = SelectedDriver;
        if (selected is null) return;

        var activate = !selected.IsActive;
        var question = activate
            ? $"Kích hoạt lại tài xế {selected.FullName}?"
            : $"Ngừng hoạt động tài xế {selected.FullName}?\nTài khoản đăng nhập đi kèm (nếu có) cũng sẽ bị khóa.";

        if (!UiMessage.Confirm(FindForm(), question)) return;

        await RunAsync(async () =>
        {
            await _drivers.SetActiveAsync(selected.DriverId, activate);
            _keepSelectionId = selected.DriverId;
            await LoadAsync();
        });
    }
}
