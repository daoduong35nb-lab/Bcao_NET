using System.Diagnostics;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.DTO.Reports;
using DeliveryManagement.GUI.Forms;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Views;

/// <summary>
/// Đối soát COD. Điều phối viên / Admin: xem tổng hợp theo tài xế, tick các khoản tài xế đã nộp rồi xác nhận,
/// xuất CSV. Tài xế: chỉ xem các khoản COD của chính mình (không có phần tổng hợp và nút xác nhận).
/// </summary>
public partial class ucCodReport : UserControl, IRefreshableView
{
    private readonly CodService _cod = new();
    private readonly DriverService _drivers = new();
    private readonly ReportService _reports = new();
    private readonly bool _isManager;

    private int _loadVersion;
    private bool _driversLoaded;
    private bool _suspend;
    private bool _busy;

    public ucCodReport()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        _isManager = SessionContext.Has(Permission.ViewCodReport);

        FlatTheme.StyleGrid(gridSummary);
        FlatTheme.StyleGrid(gridDetail);
        gridDetail.ReadOnly = false;   // chỉ cột "Chọn" cho phép tick, các cột khác đã đặt ReadOnly

        FlatTheme.StylePrimaryButton(btnLoad);
        FlatTheme.StyleSecondaryButton(btnExport);
        FlatTheme.StyleSecondaryButton(btnSelectAll);
        FlatTheme.StyleSecondaryButton(btnClearSelection);
        FlatTheme.StylePrimaryButton(btnConfirm);

        var today = DateTime.Today;
        dtpFrom.Value = new DateTime(today.Year, today.Month, 1);
        dtpTo.Value = today;

        cboCodStatus.Items.AddRange(new object[] { "Tất cả", "Chưa nộp", "Đã nộp" });
        cboCodStatus.SelectedIndex = 0;
        cboDriver.Items.Add("Tất cả tài xế");
        cboDriver.SelectedIndex = 0;

        if (!_isManager) HideManagerFeatures();

        btnLoad.Click += async (_, _) => await LoadAsync();
        cboDriver.SelectedIndexChanged += async (_, _) => { if (!_suspend) await LoadAsync(); };
        cboCodStatus.SelectedIndexChanged += async (_, _) => { if (!_suspend) await LoadAsync(); };
        btnExport.Click += async (_, _) => await ExportAsync();

        btnSelectAll.Click += (_, _) => SetAllChecked(true);
        btnClearSelection.Click += (_, _) => SetAllChecked(false);
        btnConfirm.Click += async (_, _) => await ConfirmAsync();

        // Tick xong phải "commit" ngay để số tiền đã chọn cập nhật tức thì.
        gridDetail.CurrentCellDirtyStateChanged += (_, _) =>
        {
            if (gridDetail.IsCurrentCellDirty && gridDetail.CurrentCell?.ColumnIndex == colSelect.Index)
                gridDetail.CommitEdit(DataGridViewDataErrorContexts.Commit);
        };
        gridDetail.CellValueChanged += (_, e) =>
        {
            if (!_suspend && e.ColumnIndex == colSelect.Index) UpdateSelectionUi();
        };
        gridDetail.DataBindingComplete += GridDetail_DataBindingComplete;
        gridDetail.CellFormatting += GridDetail_CellFormatting;
        gridSummary.CellFormatting += GridSummary_CellFormatting;

        UpdateSelectionUi();
    }

    /// <summary>Tài xế chỉ xem khoản COD của mình: ẩn phần tổng hợp, bộ lọc tài xế, cột chọn và nút xác nhận.</summary>
    private void HideManagerFeatures()
    {
        cardSummary.Visible = false;
        tlpBody.RowStyles[0].SizeType = SizeType.Absolute;
        tlpBody.RowStyles[0].Height = 0;
        tlpBody.RowStyles[1].SizeType = SizeType.Percent;
        tlpBody.RowStyles[1].Height = 100;

        lblDriver.Visible = false;
        cboDriver.Visible = false;
        btnExport.Visible = false;
        colSelect.Visible = false;
        pnlConfirm.Visible = false;
    }

    public Task RefreshDataAsync() => LoadAsync();

    // ------------------------------------------------------------------
    // Nạp dữ liệu
    // ------------------------------------------------------------------

    private async Task LoadDriversAsync()
    {
        var drivers = await _drivers.GetAllAsync(null, null, true);

        _suspend = true;
        try
        {
            cboDriver.Items.Clear();
            cboDriver.Items.Add("Tất cả tài xế");
            cboDriver.Items.AddRange(drivers.Cast<object>().ToArray());
            cboDriver.SelectedIndex = 0;
        }
        finally
        {
            _suspend = false;
        }

        _driversLoaded = true;
    }

    private async Task LoadAsync()
    {
        var version = ++_loadVersion;
        SetBusy(true);

        try
        {
            if (_isManager && !_driversLoaded) await LoadDriversAsync();

            var from = dtpFrom.Value.Date;
            var to = dtpTo.Value.Date;
            var driverId = cboDriver.SelectedItem is Driver selectedDriver ? selectedDriver.DriverId : (int?)null;

            CodStatus? status = null;
            if (cboCodStatus.SelectedIndex > 0) status = (CodStatus)(cboCodStatus.SelectedIndex - 1);

            var collectionsTask = _cod.GetCollectionsAsync(driverId, status, from, to);
            var summaryTask = _isManager ? _cod.GetSummaryAsync(from, to) : null;

            var collections = await collectionsTask;
            List<CodSummaryRow>? summary = summaryTask is null ? null : await summaryTask;
            if (version != _loadVersion || IsDisposed) return;

            _suspend = true;
            try
            {
                gridDetail.DataSource = collections;

                if (summary != null)
                {
                    var rows = driverId.HasValue ? summary.Where(r => r.DriverId == driverId.Value).ToList() : summary;
                    gridSummary.DataSource = rows;
                    ApplyKpi(rows.Sum(r => r.TotalCollected), rows.Sum(r => r.TotalSubmitted), rows.Sum(r => r.TotalHolding), from, to);
                }
                else
                {
                    ApplyKpi(
                        collections.Sum(c => c.Amount),
                        collections.Where(c => c.Status == CodStatus.Submitted).Sum(c => c.Amount),
                        collections.Where(c => c.Status == CodStatus.Holding).Sum(c => c.Amount),
                        from, to);
                }
            }
            finally
            {
                _suspend = false;
            }

            lblDetailTitle.Text = $"Chi tiết các khoản COD ({collections.Count})";
            UpdateSelectionUi();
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

    private void ApplyKpi(decimal collected, decimal submitted, decimal holding, DateTime from, DateTime to)
    {
        kpiCollected.Value = UiFormat.Money(collected);
        kpiCollected.SubText = $"Từ {from:dd/MM/yyyy} đến {to:dd/MM/yyyy}";

        kpiSubmitted.Value = UiFormat.Money(submitted);
        kpiSubmitted.SubText = "Đã nhận về công ty";

        kpiHolding.Value = UiFormat.Money(holding);
        kpiHolding.SubText = holding > 0 ? "Tài xế đang giữ, cần thu về" : "Không còn khoản nào chưa nộp";
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        UseWaitCursor = busy;
        btnLoad.Enabled = !busy;
        btnExport.Enabled = !busy;
        UpdateSelectionUi();
    }

    // ------------------------------------------------------------------
    // Hiển thị lưới
    // ------------------------------------------------------------------

    private void GridDetail_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        // Khoản đã nộp không cho tick chọn nữa.
        foreach (DataGridViewRow row in gridDetail.Rows)
        {
            if (row.DataBoundItem is CodCollection { Status: CodStatus.Submitted })
            {
                var cell = row.Cells[colSelect.Index];
                cell.Value = false;
                cell.ReadOnly = true;
            }
        }
    }

    private void GridDetail_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colStatus.Index) return;
        if (gridDetail.Rows[e.RowIndex].DataBoundItem is not CodCollection cod) return;

        e.CellStyle.ForeColor = cod.Status == CodStatus.Submitted ? FlatTheme.Success : FlatTheme.Warning;
        e.CellStyle.Font = FlatTheme.BoldFont;
    }

    private void GridSummary_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != sColHolding.Index) return;
        if (gridSummary.Rows[e.RowIndex].DataBoundItem is not CodSummaryRow row) return;

        if (row.TotalHolding > 0)
        {
            e.CellStyle.ForeColor = FlatTheme.Warning;
            e.CellStyle.Font = FlatTheme.BoldFont;
        }
    }

    // ------------------------------------------------------------------
    // Chọn & xác nhận nộp tiền
    // ------------------------------------------------------------------

    private List<CodCollection> GetCheckedHolding() =>
        gridDetail.Rows.Cast<DataGridViewRow>()
            .Where(r => r.DataBoundItem is CodCollection { Status: CodStatus.Holding }
                        && r.Cells[colSelect.Index].Value is true)
            .Select(r => (CodCollection)r.DataBoundItem!)
            .ToList();

    private void SetAllChecked(bool value)
    {
        _suspend = true;
        try
        {
            foreach (DataGridViewRow row in gridDetail.Rows)
            {
                if (row.DataBoundItem is CodCollection { Status: CodStatus.Holding })
                    row.Cells[colSelect.Index].Value = value;
            }
        }
        finally
        {
            _suspend = false;
        }

        UpdateSelectionUi();
    }

    private void UpdateSelectionUi()
    {
        if (!_isManager) return;

        var selected = GetCheckedHolding();

        lblSelected.Text = selected.Count == 0
            ? "Tick chọn các khoản tài xế đã nộp tiền để xác nhận."
            : $"Đã chọn {selected.Count} khoản  •  {UiFormat.Money(selected.Sum(c => c.Amount))}";

        btnConfirm.Enabled = !_busy && selected.Count > 0;
        btnConfirm.Text = selected.Count > 0 ? $"Xác nhận đã nộp ({selected.Count})" : "Xác nhận đã nộp";
        btnSelectAll.Enabled = !_busy;
        btnClearSelection.Enabled = !_busy;
    }

    private async Task ConfirmAsync()
    {
        var selected = GetCheckedHolding();
        if (selected.Count == 0) return;

        var total = selected.Sum(c => c.Amount);
        var drivers = selected.Select(c => c.DriverName).Distinct().ToList();
        var who = drivers.Count == 1 ? $"tài xế {drivers[0]}" : $"{drivers.Count} tài xế";

        if (!UiMessage.Confirm(FindForm(),
                $"Xác nhận đã nhận {UiFormat.Money(total)} ({selected.Count} khoản) từ {who}?"))
            return;

        var note = ReasonInputForm.Ask(FindForm(), "Ghi chú nộp tiền", "Ghi chú (không bắt buộc):", required: false);
        if (note is null) return;   // người dùng bấm Hủy

        try
        {
            SetBusy(true);
            var count = await _cod.ConfirmSubmissionAsync(
                selected.Select(c => c.CodId), string.IsNullOrWhiteSpace(note) ? null : note);

            UiMessage.ShowInfo(FindForm(), $"Đã xác nhận {count} khoản COD đã nộp.");
        }
        catch (Exception ex)
        {
            UiMessage.ShowError(FindForm(), ex);
        }
        finally
        {
            if (!IsDisposed) SetBusy(false);
        }

        await LoadAsync();
    }

    // ------------------------------------------------------------------
    // Xuất CSV
    // ------------------------------------------------------------------

    private async Task ExportAsync()
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Xuất bảng đối soát COD",
            Filter = "Tệp CSV (*.csv)|*.csv",
            FileName = $"DoiSoatCOD_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };

        if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;

        try
        {
            SetBusy(true);
            var count = await _reports.ExportCodSummaryAsync(dtpFrom.Value.Date, dtpTo.Value.Date, dialog.FileName);

            if (UiMessage.Confirm(FindForm(), $"Đã xuất đối soát của {count} tài xế.\nMở file ngay bây giờ?"))
                Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            UiMessage.ShowError(FindForm(), ex);
        }
        finally
        {
            if (!IsDisposed) SetBusy(false);
        }
    }
}
