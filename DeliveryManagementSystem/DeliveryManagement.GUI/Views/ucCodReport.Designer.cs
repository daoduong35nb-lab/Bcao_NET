#nullable disable
using DeliveryManagement.GUI.Widgets;

namespace DeliveryManagement.GUI.Views
{
    partial class ucCodReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlFilter = new DeliveryManagement.GUI.Widgets.CardPanel();
            this.tlpFilter = new System.Windows.Forms.TableLayoutPanel();
            this.lblFrom = new System.Windows.Forms.Label();
            this.lblTo = new System.Windows.Forms.Label();
            this.lblDriver = new System.Windows.Forms.Label();
            this.lblCodStatus = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.cboDriver = new System.Windows.Forms.ComboBox();
            this.cboCodStatus = new System.Windows.Forms.ComboBox();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.pnlSpacer1 = new System.Windows.Forms.Panel();
            this.tlpKpi = new System.Windows.Forms.TableLayoutPanel();
            this.kpiCollected = new DeliveryManagement.GUI.Widgets.KpiCard();
            this.kpiSubmitted = new DeliveryManagement.GUI.Widgets.KpiCard();
            this.kpiHolding = new DeliveryManagement.GUI.Widgets.KpiCard();
            this.pnlSpacer2 = new System.Windows.Forms.Panel();
            this.tlpBody = new System.Windows.Forms.TableLayoutPanel();
            this.cardSummary = new DeliveryManagement.GUI.Widgets.CardPanel();
            this.gridSummary = new System.Windows.Forms.DataGridView();
            this.sColCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sColName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sColPlate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sColCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sColCollected = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sColSubmitted = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sColHolding = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.cardDetail = new DeliveryManagement.GUI.Widgets.CardPanel();
            this.gridDetail = new System.Windows.Forms.DataGridView();
            this.colSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReceiver = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriver = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCollected = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubmitted = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConfirmer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlConfirm = new System.Windows.Forms.Panel();
            this.lblSelected = new System.Windows.Forms.Label();
            this.flowSelect = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSelectAll = new System.Windows.Forms.Button();
            this.btnClearSelection = new System.Windows.Forms.Button();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.lblDetailTitle = new System.Windows.Forms.Label();
            this.pnlFilter.SuspendLayout();
            this.tlpFilter.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.tlpKpi.SuspendLayout();
            this.tlpBody.SuspendLayout();
            this.cardSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSummary)).BeginInit();
            this.cardDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetail)).BeginInit();
            this.pnlConfirm.SuspendLayout();
            this.flowSelect.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlFilter
            //
            this.pnlFilter.Controls.Add(this.tlpFilter);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.pnlFilter.Size = new System.Drawing.Size(1000, 100);
            this.pnlFilter.TabIndex = 4;
            //
            // tlpFilter
            //
            this.tlpFilter.ColumnCount = 5;
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 260F));
            this.tlpFilter.Controls.Add(this.lblFrom, 0, 0);
            this.tlpFilter.Controls.Add(this.lblTo, 1, 0);
            this.tlpFilter.Controls.Add(this.lblDriver, 2, 0);
            this.tlpFilter.Controls.Add(this.lblCodStatus, 3, 0);
            this.tlpFilter.Controls.Add(this.dtpFrom, 0, 1);
            this.tlpFilter.Controls.Add(this.dtpTo, 1, 1);
            this.tlpFilter.Controls.Add(this.cboDriver, 2, 1);
            this.tlpFilter.Controls.Add(this.cboCodStatus, 3, 1);
            this.tlpFilter.Controls.Add(this.flowButtons, 4, 1);
            this.tlpFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFilter.Name = "tlpFilter";
            this.tlpFilter.RowCount = 2;
            this.tlpFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFilter.TabIndex = 0;
            //
            // labels
            //
            this.lblFrom.AutoSize = true;
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Text = "Từ ngày (ngày thu)";
            this.lblTo.AutoSize = true;
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTo.Name = "lblTo";
            this.lblTo.Text = "Đến ngày";
            this.lblDriver.AutoSize = true;
            this.lblDriver.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Text = "Tài xế";
            this.lblCodStatus.AutoSize = true;
            this.lblCodStatus.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCodStatus.Name = "lblCodStatus";
            this.lblCodStatus.Text = "Trạng thái nộp tiền";
            //
            // dtpFrom
            //
            this.dtpFrom.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.TabIndex = 0;
            //
            // dtpTo
            //
            this.dtpTo.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.TabIndex = 1;
            //
            // cboDriver
            //
            this.cboDriver.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.cboDriver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDriver.FormattingEnabled = true;
            this.cboDriver.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.cboDriver.Name = "cboDriver";
            this.cboDriver.TabIndex = 2;
            //
            // cboCodStatus
            //
            this.cboCodStatus.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.cboCodStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCodStatus.FormattingEnabled = true;
            this.cboCodStatus.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.cboCodStatus.Name = "cboCodStatus";
            this.cboCodStatus.TabIndex = 3;
            //
            // flowButtons
            //
            this.flowButtons.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.flowButtons.AutoSize = true;
            this.flowButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowButtons.Controls.Add(this.btnLoad);
            this.flowButtons.Controls.Add(this.btnExport);
            this.flowButtons.Margin = new System.Windows.Forms.Padding(0);
            this.flowButtons.Name = "flowButtons";
            this.flowButtons.TabIndex = 4;
            this.flowButtons.WrapContents = false;
            //
            // btnLoad
            //
            this.btnLoad.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(100, 34);
            this.btnLoad.TabIndex = 0;
            this.btnLoad.Text = "Xem";
            this.btnLoad.UseVisualStyleBackColor = true;
            //
            // btnExport
            //
            this.btnExport.Margin = new System.Windows.Forms.Padding(0);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(140, 34);
            this.btnExport.TabIndex = 1;
            this.btnExport.Text = "Xuất CSV đối soát";
            this.btnExport.UseVisualStyleBackColor = true;
            //
            // pnlSpacer1 / pnlSpacer2
            //
            this.pnlSpacer1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer1.Name = "pnlSpacer1";
            this.pnlSpacer1.Size = new System.Drawing.Size(1000, 12);
            this.pnlSpacer1.TabIndex = 3;
            this.pnlSpacer2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer2.Name = "pnlSpacer2";
            this.pnlSpacer2.Size = new System.Drawing.Size(1000, 12);
            this.pnlSpacer2.TabIndex = 1;
            //
            // tlpKpi
            //
            this.tlpKpi.ColumnCount = 3;
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tlpKpi.Controls.Add(this.kpiCollected, 0, 0);
            this.tlpKpi.Controls.Add(this.kpiSubmitted, 1, 0);
            this.tlpKpi.Controls.Add(this.kpiHolding, 2, 0);
            this.tlpKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpKpi.Name = "tlpKpi";
            this.tlpKpi.RowCount = 1;
            this.tlpKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpi.Size = new System.Drawing.Size(1000, 104);
            this.tlpKpi.TabIndex = 2;
            //
            // KPI cards
            //
            this.kpiCollected.AccentColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.kpiCollected.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiCollected.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.kpiCollected.Name = "kpiCollected";
            this.kpiCollected.TabIndex = 0;
            this.kpiCollected.Title = "Tổng COD đã thu";
            this.kpiSubmitted.AccentColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.kpiSubmitted.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiSubmitted.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.kpiSubmitted.Name = "kpiSubmitted";
            this.kpiSubmitted.TabIndex = 1;
            this.kpiSubmitted.Title = "Đã nộp về công ty";
            this.kpiHolding.AccentColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.kpiHolding.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiHolding.Margin = new System.Windows.Forms.Padding(0);
            this.kpiHolding.Name = "kpiHolding";
            this.kpiHolding.TabIndex = 2;
            this.kpiHolding.Title = "Tài xế đang giữ (chưa nộp)";
            //
            // tlpBody
            //
            this.tlpBody.ColumnCount = 1;
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBody.Controls.Add(this.cardSummary, 0, 0);
            this.tlpBody.Controls.Add(this.cardDetail, 0, 1);
            this.tlpBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBody.Name = "tlpBody";
            this.tlpBody.RowCount = 2;
            this.tlpBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.tlpBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 64F));
            this.tlpBody.TabIndex = 0;
            //
            // cardSummary
            //
            this.cardSummary.Controls.Add(this.gridSummary);
            this.cardSummary.Controls.Add(this.lblSummaryTitle);
            this.cardSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSummary.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cardSummary.Name = "cardSummary";
            this.cardSummary.Padding = new System.Windows.Forms.Padding(16, 12, 16, 8);
            this.cardSummary.TabIndex = 0;
            //
            // gridSummary
            //
            this.gridSummary.AutoGenerateColumns = false;
            this.gridSummary.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.sColCode, this.sColName, this.sColPlate, this.sColCount,
                this.sColCollected, this.sColSubmitted, this.sColHolding });
            this.gridSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSummary.Name = "gridSummary";
            this.gridSummary.TabIndex = 1;
            //
            // summary columns
            //
            this.sColCode.DataPropertyName = "DriverCode";
            this.sColCode.HeaderText = "Mã TX";
            this.sColCode.Name = "sColCode";
            this.sColCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.sColCode.Width = 80;
            this.sColName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.sColName.DataPropertyName = "DriverName";
            this.sColName.HeaderText = "Tài xế";
            this.sColName.MinimumWidth = 140;
            this.sColName.Name = "sColName";
            this.sColName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.sColPlate.DataPropertyName = "LicensePlate";
            this.sColPlate.HeaderText = "Biển số";
            this.sColPlate.Name = "sColPlate";
            this.sColPlate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.sColPlate.Width = 120;
            this.sColCount.DataPropertyName = "OrderCount";
            this.sColCount.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.sColCount.HeaderText = "Số khoản";
            this.sColCount.Name = "sColCount";
            this.sColCount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.sColCount.Width = 90;
            this.sColCollected.DataPropertyName = "TotalCollected";
            this.sColCollected.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.sColCollected.DefaultCellStyle.Format = "N0";
            this.sColCollected.HeaderText = "Đã thu (đ)";
            this.sColCollected.Name = "sColCollected";
            this.sColCollected.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.sColCollected.Width = 140;
            this.sColSubmitted.DataPropertyName = "TotalSubmitted";
            this.sColSubmitted.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.sColSubmitted.DefaultCellStyle.Format = "N0";
            this.sColSubmitted.HeaderText = "Đã nộp (đ)";
            this.sColSubmitted.Name = "sColSubmitted";
            this.sColSubmitted.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.sColSubmitted.Width = 140;
            this.sColHolding.DataPropertyName = "TotalHolding";
            this.sColHolding.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.sColHolding.DefaultCellStyle.Format = "N0";
            this.sColHolding.HeaderText = "Đang giữ (đ)";
            this.sColHolding.Name = "sColHolding";
            this.sColHolding.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.sColHolding.Width = 140;
            //
            // lblSummaryTitle
            //
            this.lblSummaryTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSummaryTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblSummaryTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new System.Drawing.Size(100, 30);
            this.lblSummaryTitle.TabIndex = 0;
            this.lblSummaryTitle.Text = "Đối soát theo tài xế";
            this.lblSummaryTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cardDetail
            //
            this.cardDetail.Controls.Add(this.gridDetail);
            this.cardDetail.Controls.Add(this.pnlConfirm);
            this.cardDetail.Controls.Add(this.lblDetailTitle);
            this.cardDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDetail.Name = "cardDetail";
            this.cardDetail.Padding = new System.Windows.Forms.Padding(16, 12, 16, 8);
            this.cardDetail.TabIndex = 1;
            //
            // gridDetail
            //
            this.gridDetail.AutoGenerateColumns = false;
            this.gridDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colSelect, this.colCode, this.colReceiver, this.colDriver, this.colAmount,
                this.colCollected, this.colStatus, this.colSubmitted, this.colConfirmer, this.colNote });
            this.gridDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDetail.Name = "gridDetail";
            this.gridDetail.TabIndex = 1;
            //
            // detail columns (chỉ cột "Chọn" được chỉnh sửa)
            //
            this.colSelect.HeaderText = "Chọn";
            this.colSelect.Name = "colSelect";
            this.colSelect.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colSelect.Width = 60;
            this.colCode.DataPropertyName = "TrackingCode";
            this.colCode.HeaderText = "Mã vận đơn";
            this.colCode.Name = "colCode";
            this.colCode.ReadOnly = true;
            this.colCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCode.Width = 140;
            this.colReceiver.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colReceiver.DataPropertyName = "ReceiverName";
            this.colReceiver.FillWeight = 80F;
            this.colReceiver.HeaderText = "Người nhận";
            this.colReceiver.MinimumWidth = 110;
            this.colReceiver.Name = "colReceiver";
            this.colReceiver.ReadOnly = true;
            this.colReceiver.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colDriver.DataPropertyName = "DriverName";
            this.colDriver.HeaderText = "Tài xế";
            this.colDriver.Name = "colDriver";
            this.colDriver.ReadOnly = true;
            this.colDriver.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colDriver.Width = 150;
            this.colAmount.DataPropertyName = "Amount";
            this.colAmount.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAmount.DefaultCellStyle.Format = "N0";
            this.colAmount.HeaderText = "Số tiền (đ)";
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            this.colAmount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colAmount.Width = 110;
            this.colCollected.DataPropertyName = "CollectedAt";
            this.colCollected.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            this.colCollected.HeaderText = "Thời gian thu";
            this.colCollected.Name = "colCollected";
            this.colCollected.ReadOnly = true;
            this.colCollected.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCollected.Width = 140;
            this.colStatus.DataPropertyName = "StatusName";
            this.colStatus.HeaderText = "Trạng thái";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colStatus.Width = 100;
            this.colSubmitted.DataPropertyName = "SubmittedAt";
            this.colSubmitted.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            this.colSubmitted.HeaderText = "Thời gian nộp";
            this.colSubmitted.Name = "colSubmitted";
            this.colSubmitted.ReadOnly = true;
            this.colSubmitted.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSubmitted.Width = 140;
            this.colConfirmer.DataPropertyName = "ConfirmedByName";
            this.colConfirmer.HeaderText = "Người xác nhận";
            this.colConfirmer.Name = "colConfirmer";
            this.colConfirmer.ReadOnly = true;
            this.colConfirmer.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colConfirmer.Width = 140;
            this.colNote.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colNote.DataPropertyName = "Note";
            this.colNote.FillWeight = 60F;
            this.colNote.HeaderText = "Ghi chú";
            this.colNote.MinimumWidth = 80;
            this.colNote.Name = "colNote";
            this.colNote.ReadOnly = true;
            this.colNote.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // pnlConfirm  (control thêm sau được dock trước)
            //
            this.pnlConfirm.Controls.Add(this.lblSelected);
            this.pnlConfirm.Controls.Add(this.flowSelect);
            this.pnlConfirm.Controls.Add(this.btnConfirm);
            this.pnlConfirm.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlConfirm.Name = "pnlConfirm";
            this.pnlConfirm.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.pnlConfirm.Size = new System.Drawing.Size(900, 52);
            this.pnlConfirm.TabIndex = 2;
            //
            // lblSelected
            //
            this.lblSelected.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSelected.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSelected.Name = "lblSelected";
            this.lblSelected.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblSelected.TabIndex = 0;
            this.lblSelected.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // flowSelect
            //
            this.flowSelect.AutoSize = true;
            this.flowSelect.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowSelect.Controls.Add(this.btnSelectAll);
            this.flowSelect.Controls.Add(this.btnClearSelection);
            this.flowSelect.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowSelect.Name = "flowSelect";
            this.flowSelect.TabIndex = 1;
            this.flowSelect.WrapContents = false;
            //
            // btnSelectAll
            //
            this.btnSelectAll.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.Size = new System.Drawing.Size(190, 36);
            this.btnSelectAll.TabIndex = 0;
            this.btnSelectAll.Text = "Chọn tất cả khoản chưa nộp";
            this.btnSelectAll.UseVisualStyleBackColor = true;
            //
            // btnClearSelection
            //
            this.btnClearSelection.Margin = new System.Windows.Forms.Padding(0);
            this.btnClearSelection.Name = "btnClearSelection";
            this.btnClearSelection.Size = new System.Drawing.Size(100, 36);
            this.btnClearSelection.TabIndex = 1;
            this.btnClearSelection.Text = "Bỏ chọn";
            this.btnClearSelection.UseVisualStyleBackColor = true;
            //
            // btnConfirm
            //
            this.btnConfirm.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(240, 44);
            this.btnConfirm.TabIndex = 2;
            this.btnConfirm.Text = "Xác nhận đã nộp";
            this.btnConfirm.UseVisualStyleBackColor = true;
            //
            // lblDetailTitle
            //
            this.lblDetailTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetailTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblDetailTitle.Name = "lblDetailTitle";
            this.lblDetailTitle.Size = new System.Drawing.Size(100, 30);
            this.lblDetailTitle.TabIndex = 0;
            this.lblDetailTitle.Text = "Chi tiết các khoản COD";
            this.lblDetailTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // ucCodReport  (control thêm sau được dock trước)
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this.tlpBody);
            this.Controls.Add(this.pnlSpacer2);
            this.Controls.Add(this.tlpKpi);
            this.Controls.Add(this.pnlSpacer1);
            this.Controls.Add(this.pnlFilter);
            this.Name = "ucCodReport";
            this.Size = new System.Drawing.Size(1000, 700);
            this.pnlFilter.ResumeLayout(false);
            this.tlpFilter.ResumeLayout(false);
            this.tlpFilter.PerformLayout();
            this.flowButtons.ResumeLayout(false);
            this.tlpKpi.ResumeLayout(false);
            this.tlpBody.ResumeLayout(false);
            this.cardSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridSummary)).EndInit();
            this.cardDetail.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDetail)).EndInit();
            this.pnlConfirm.ResumeLayout(false);
            this.pnlConfirm.PerformLayout();
            this.flowSelect.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private CardPanel pnlFilter;
        private System.Windows.Forms.TableLayoutPanel tlpFilter;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.Label lblDriver;
        private System.Windows.Forms.Label lblCodStatus;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.ComboBox cboDriver;
        private System.Windows.Forms.ComboBox cboCodStatus;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Panel pnlSpacer1;
        private System.Windows.Forms.TableLayoutPanel tlpKpi;
        private KpiCard kpiCollected;
        private KpiCard kpiSubmitted;
        private KpiCard kpiHolding;
        private System.Windows.Forms.Panel pnlSpacer2;
        private System.Windows.Forms.TableLayoutPanel tlpBody;
        private CardPanel cardSummary;
        private System.Windows.Forms.DataGridView gridSummary;
        private System.Windows.Forms.DataGridViewTextBoxColumn sColCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn sColName;
        private System.Windows.Forms.DataGridViewTextBoxColumn sColPlate;
        private System.Windows.Forms.DataGridViewTextBoxColumn sColCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn sColCollected;
        private System.Windows.Forms.DataGridViewTextBoxColumn sColSubmitted;
        private System.Windows.Forms.DataGridViewTextBoxColumn sColHolding;
        private System.Windows.Forms.Label lblSummaryTitle;
        private CardPanel cardDetail;
        private System.Windows.Forms.DataGridView gridDetail;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReceiver;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriver;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCollected;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubmitted;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConfirmer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNote;
        private System.Windows.Forms.Panel pnlConfirm;
        private System.Windows.Forms.Label lblSelected;
        private System.Windows.Forms.FlowLayoutPanel flowSelect;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.Button btnClearSelection;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Label lblDetailTitle;
    }
}
