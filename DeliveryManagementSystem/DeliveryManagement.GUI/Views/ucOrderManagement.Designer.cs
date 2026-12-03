#nullable disable
using DeliveryManagement.GUI.Widgets;

namespace DeliveryManagement.GUI.Views
{
    partial class ucOrderManagement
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
            this.lblTracking = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblStatusFilter = new System.Windows.Forms.Label();
            this.lblFrom = new System.Windows.Forms.Label();
            this.lblTo = new System.Windows.Forms.Label();
            this.txtTracking = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.flowSearch = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnAssign = new System.Windows.Forms.Button();
            this.btnCancelOrder = new System.Windows.Forms.Button();
            this.btnDetail = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlGridCard = new DeliveryManagement.GUI.Widgets.CardPanel();
            this.grid = new System.Windows.Forms.DataGridView();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSender = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReceiver = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colZone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriver = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlPaging = new System.Windows.Forms.Panel();
            this.lblSummary = new System.Windows.Forms.Label();
            this.flowPaging = new System.Windows.Forms.FlowLayoutPanel();
            this.cboPageSize = new System.Windows.Forms.ComboBox();
            this.btnPrev = new System.Windows.Forms.Button();
            this.lblPage = new System.Windows.Forms.Label();
            this.btnNext = new System.Windows.Forms.Button();
            this.pnlFilter.SuspendLayout();
            this.tlpFilter.SuspendLayout();
            this.flowSearch.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            this.pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.pnlPaging.SuspendLayout();
            this.flowPaging.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlFilter
            //
            this.pnlFilter.Controls.Add(this.tlpFilter);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.pnlFilter.Size = new System.Drawing.Size(1000, 100);
            this.pnlFilter.TabIndex = 3;
            //
            // tlpFilter
            //
            this.tlpFilter.ColumnCount = 6;
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24F));
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 19F));
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 230F));
            this.tlpFilter.Controls.Add(this.lblTracking, 0, 0);
            this.tlpFilter.Controls.Add(this.lblPhone, 1, 0);
            this.tlpFilter.Controls.Add(this.lblStatusFilter, 2, 0);
            this.tlpFilter.Controls.Add(this.lblFrom, 3, 0);
            this.tlpFilter.Controls.Add(this.lblTo, 4, 0);
            this.tlpFilter.Controls.Add(this.txtTracking, 0, 1);
            this.tlpFilter.Controls.Add(this.txtPhone, 1, 1);
            this.tlpFilter.Controls.Add(this.cboStatus, 2, 1);
            this.tlpFilter.Controls.Add(this.dtpFrom, 3, 1);
            this.tlpFilter.Controls.Add(this.dtpTo, 4, 1);
            this.tlpFilter.Controls.Add(this.flowSearch, 5, 1);
            this.tlpFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFilter.Name = "tlpFilter";
            this.tlpFilter.RowCount = 2;
            this.tlpFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFilter.TabIndex = 0;
            //
            // labels
            //
            this.lblTracking.AutoSize = true;
            this.lblTracking.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTracking.Name = "lblTracking";
            this.lblTracking.Text = "Mã vận đơn";
            this.lblPhone.AutoSize = true;
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Text = "Số điện thoại";
            this.lblStatusFilter.AutoSize = true;
            this.lblStatusFilter.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblStatusFilter.Name = "lblStatusFilter";
            this.lblStatusFilter.Text = "Trạng thái";
            this.lblFrom.AutoSize = true;
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Text = "Từ ngày";
            this.lblTo.AutoSize = true;
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTo.Name = "lblTo";
            this.lblTo.Text = "Đến ngày";
            //
            // txtTracking
            //
            this.txtTracking.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtTracking.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtTracking.MaxLength = 20;
            this.txtTracking.Name = "txtTracking";
            this.txtTracking.PlaceholderText = "VD: DH20261201-001";
            this.txtTracking.TabIndex = 0;
            //
            // txtPhone
            //
            this.txtPhone.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtPhone.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtPhone.MaxLength = 20;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.PlaceholderText = "SĐT người gửi / nhận";
            this.txtPhone.TabIndex = 1;
            //
            // cboStatus
            //
            this.cboStatus.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.TabIndex = 2;
            //
            // dtpFrom
            //
            this.dtpFrom.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dtpFrom.Checked = false;
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.ShowCheckBox = true;
            this.dtpFrom.TabIndex = 3;
            //
            // dtpTo
            //
            this.dtpTo.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dtpTo.Checked = false;
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.ShowCheckBox = true;
            this.dtpTo.TabIndex = 4;
            //
            // flowSearch
            //
            this.flowSearch.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.flowSearch.AutoSize = true;
            this.flowSearch.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowSearch.Controls.Add(this.btnSearch);
            this.flowSearch.Controls.Add(this.btnReset);
            this.flowSearch.Margin = new System.Windows.Forms.Padding(0);
            this.flowSearch.Name = "flowSearch";
            this.flowSearch.TabIndex = 5;
            this.flowSearch.WrapContents = false;
            //
            // btnSearch
            //
            this.btnSearch.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 34);
            this.btnSearch.TabIndex = 0;
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = true;
            //
            // btnReset
            //
            this.btnReset.Margin = new System.Windows.Forms.Padding(0);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(100, 34);
            this.btnReset.TabIndex = 1;
            this.btnReset.Text = "Đặt lại";
            this.btnReset.UseVisualStyleBackColor = true;
            //
            // pnlToolbar
            //
            this.pnlToolbar.Controls.Add(this.flowToolbar);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Padding = new System.Windows.Forms.Padding(0, 12, 0, 8);
            this.pnlToolbar.Size = new System.Drawing.Size(1000, 56);
            this.pnlToolbar.TabIndex = 2;
            //
            // flowToolbar
            //
            this.flowToolbar.Controls.Add(this.btnCreate);
            this.flowToolbar.Controls.Add(this.btnEdit);
            this.flowToolbar.Controls.Add(this.btnAssign);
            this.flowToolbar.Controls.Add(this.btnCancelOrder);
            this.flowToolbar.Controls.Add(this.btnDetail);
            this.flowToolbar.Controls.Add(this.btnPrint);
            this.flowToolbar.Controls.Add(this.btnExport);
            this.flowToolbar.Controls.Add(this.flowActions);
            this.flowToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowToolbar.Name = "flowToolbar";
            this.flowToolbar.TabIndex = 0;
            this.flowToolbar.WrapContents = false;
            //
            // btnCreate
            //
            this.btnCreate.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(112, 36);
            this.btnCreate.TabIndex = 0;
            this.btnCreate.Text = "＋ Tạo đơn";
            this.btnCreate.UseVisualStyleBackColor = true;
            //
            // btnEdit
            //
            this.btnEdit.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(86, 36);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "✎ Sửa";
            this.btnEdit.UseVisualStyleBackColor = true;
            //
            // btnAssign
            //
            this.btnAssign.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnAssign.Name = "btnAssign";
            this.btnAssign.Size = new System.Drawing.Size(126, 36);
            this.btnAssign.TabIndex = 2;
            this.btnAssign.Text = "Gán tài xế";
            this.btnAssign.UseVisualStyleBackColor = true;
            //
            // btnCancelOrder
            //
            this.btnCancelOrder.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.Size = new System.Drawing.Size(96, 36);
            this.btnCancelOrder.TabIndex = 3;
            this.btnCancelOrder.Text = "✖ Hủy đơn";
            this.btnCancelOrder.UseVisualStyleBackColor = true;
            //
            // btnDetail
            //
            this.btnDetail.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnDetail.Name = "btnDetail";
            this.btnDetail.Size = new System.Drawing.Size(116, 36);
            this.btnDetail.TabIndex = 4;
            this.btnDetail.Text = "Chi tiết";
            this.btnDetail.UseVisualStyleBackColor = true;
            //
            // btnPrint
            //
            this.btnPrint.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(110, 36);
            this.btnPrint.TabIndex = 7;
            this.btnPrint.Text = "In phiếu";
            this.btnPrint.UseVisualStyleBackColor = true;
            //
            // btnExport
            //
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 20, 0);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(116, 36);
            this.btnExport.TabIndex = 5;
            this.btnExport.Text = "Xuất CSV";
            this.btnExport.UseVisualStyleBackColor = true;
            //
            // flowActions  (nút đổi trạng thái được tạo động theo đơn đang chọn)
            //
            this.flowActions.AutoSize = true;
            this.flowActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowActions.Margin = new System.Windows.Forms.Padding(0);
            this.flowActions.Name = "flowActions";
            this.flowActions.TabIndex = 6;
            this.flowActions.WrapContents = false;
            //
            // pnlGridCard
            //
            this.pnlGridCard.Controls.Add(this.grid);
            this.pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridCard.Name = "pnlGridCard";
            this.pnlGridCard.Padding = new System.Windows.Forms.Padding(1);
            this.pnlGridCard.TabIndex = 0;
            //
            // grid
            //
            this.grid.AutoGenerateColumns = false;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colCode, this.colCreated, this.colSender, this.colReceiver, this.colPhone,
                this.colZone, this.colWeight, this.colFee, this.colCod, this.colStatus, this.colDriver });
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Name = "grid";
            this.grid.TabIndex = 0;
            //
            // columns
            //
            this.colCode.DataPropertyName = "TrackingCode";
            this.colCode.HeaderText = "Mã vận đơn";
            this.colCode.Name = "colCode";
            this.colCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCode.Width = 140;
            this.colCreated.DataPropertyName = "CreatedAt";
            this.colCreated.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            this.colCreated.HeaderText = "Ngày tạo";
            this.colCreated.Name = "colCreated";
            this.colCreated.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCreated.Width = 140;
            this.colSender.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colSender.DataPropertyName = "SenderName";
            this.colSender.FillWeight = 100F;
            this.colSender.HeaderText = "Người gửi";
            this.colSender.MinimumWidth = 100;
            this.colSender.Name = "colSender";
            this.colSender.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colReceiver.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colReceiver.DataPropertyName = "ReceiverName";
            this.colReceiver.FillWeight = 100F;
            this.colReceiver.HeaderText = "Người nhận";
            this.colReceiver.MinimumWidth = 100;
            this.colReceiver.Name = "colReceiver";
            this.colReceiver.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPhone.DataPropertyName = "ReceiverPhone";
            this.colPhone.HeaderText = "SĐT nhận";
            this.colPhone.Name = "colPhone";
            this.colPhone.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPhone.Width = 110;
            this.colZone.DataPropertyName = "ZoneName";
            this.colZone.HeaderText = "Khu vực";
            this.colZone.Name = "colZone";
            this.colZone.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colZone.Width = 110;
            this.colWeight.DataPropertyName = "WeightKg";
            this.colWeight.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colWeight.DefaultCellStyle.Format = "0.##";
            this.colWeight.HeaderText = "KL (kg)";
            this.colWeight.Name = "colWeight";
            this.colWeight.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colWeight.Width = 80;
            this.colFee.DataPropertyName = "ShippingFee";
            this.colFee.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colFee.DefaultCellStyle.Format = "N0";
            this.colFee.HeaderText = "Phí VC";
            this.colFee.Name = "colFee";
            this.colFee.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colFee.Width = 90;
            this.colCod.DataPropertyName = "CodAmount";
            this.colCod.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colCod.DefaultCellStyle.Format = "N0";
            this.colCod.HeaderText = "COD";
            this.colCod.Name = "colCod";
            this.colCod.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCod.Width = 100;
            this.colStatus.DataPropertyName = "StatusName";
            this.colStatus.HeaderText = "Trạng thái";
            this.colStatus.Name = "colStatus";
            this.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colStatus.Width = 130;
            this.colDriver.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDriver.DataPropertyName = "DriverName";
            this.colDriver.FillWeight = 80F;
            this.colDriver.HeaderText = "Tài xế";
            this.colDriver.MinimumWidth = 100;
            this.colDriver.Name = "colDriver";
            this.colDriver.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // pnlPaging
            //
            this.pnlPaging.Controls.Add(this.lblSummary);
            this.pnlPaging.Controls.Add(this.flowPaging);
            this.pnlPaging.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPaging.Name = "pnlPaging";
            this.pnlPaging.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.pnlPaging.Size = new System.Drawing.Size(1000, 48);
            this.pnlPaging.TabIndex = 1;
            //
            // lblSummary
            //
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.TabIndex = 0;
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // flowPaging
            //
            this.flowPaging.AutoSize = true;
            this.flowPaging.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowPaging.Controls.Add(this.cboPageSize);
            this.flowPaging.Controls.Add(this.btnPrev);
            this.flowPaging.Controls.Add(this.lblPage);
            this.flowPaging.Controls.Add(this.btnNext);
            this.flowPaging.Dock = System.Windows.Forms.DockStyle.Right;
            this.flowPaging.Name = "flowPaging";
            this.flowPaging.TabIndex = 1;
            this.flowPaging.WrapContents = false;
            //
            // cboPageSize
            //
            this.cboPageSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPageSize.FormattingEnabled = true;
            this.cboPageSize.Items.AddRange(new object[] { "20 dòng / trang", "50 dòng / trang", "100 dòng / trang" });
            this.cboPageSize.Margin = new System.Windows.Forms.Padding(0, 3, 12, 0);
            this.cboPageSize.Name = "cboPageSize";
            this.cboPageSize.Size = new System.Drawing.Size(140, 25);
            this.cboPageSize.TabIndex = 0;
            //
            // btnPrev
            //
            this.btnPrev.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(40, 32);
            this.btnPrev.TabIndex = 1;
            this.btnPrev.Text = "‹";
            this.btnPrev.UseVisualStyleBackColor = true;
            //
            // lblPage
            //
            this.lblPage.AutoSize = false;
            this.lblPage.Margin = new System.Windows.Forms.Padding(0);
            this.lblPage.Name = "lblPage";
            this.lblPage.Size = new System.Drawing.Size(100, 32);
            this.lblPage.TabIndex = 2;
            this.lblPage.Text = "Trang 1/1";
            this.lblPage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnNext
            //
            this.btnNext.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(40, 32);
            this.btnNext.TabIndex = 3;
            this.btnNext.Text = "›";
            this.btnNext.UseVisualStyleBackColor = true;
            //
            // ucOrderManagement  (control thêm sau được dock trước)
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this.pnlGridCard);
            this.Controls.Add(this.pnlPaging);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlFilter);
            this.Name = "ucOrderManagement";
            this.Size = new System.Drawing.Size(1000, 640);
            this.pnlFilter.ResumeLayout(false);
            this.tlpFilter.ResumeLayout(false);
            this.tlpFilter.PerformLayout();
            this.flowSearch.ResumeLayout(false);
            this.pnlToolbar.ResumeLayout(false);
            this.flowToolbar.ResumeLayout(false);
            this.flowToolbar.PerformLayout();
            this.pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.pnlPaging.ResumeLayout(false);
            this.pnlPaging.PerformLayout();
            this.flowPaging.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private CardPanel pnlFilter;
        private System.Windows.Forms.TableLayoutPanel tlpFilter;
        private System.Windows.Forms.Label lblTracking;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblStatusFilter;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.TextBox txtTracking;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.FlowLayoutPanel flowSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnAssign;
        private System.Windows.Forms.Button btnCancelOrder;
        private System.Windows.Forms.Button btnDetail;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.FlowLayoutPanel flowActions;
        private CardPanel pnlGridCard;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreated;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSender;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReceiver;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFee;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriver;
        private System.Windows.Forms.Panel pnlPaging;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.FlowLayoutPanel flowPaging;
        private System.Windows.Forms.ComboBox cboPageSize;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Label lblPage;
        private System.Windows.Forms.Button btnNext;
    }
}
