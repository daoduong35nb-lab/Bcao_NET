#nullable disable
using DeliveryManagement.GUI.Widgets;

namespace DeliveryManagement.GUI.Views
{
    partial class ucCustomerManagement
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
            this.flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.chkInactive = new System.Windows.Forms.CheckBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnToggleActive = new System.Windows.Forms.Button();
            this.lblCount = new System.Windows.Forms.Label();
            this.tlpBody = new System.Windows.Forms.TableLayoutPanel();
            this.cardCustomers = new DeliveryManagement.GUI.Widgets.CardPanel();
            this.gridCustomers = new System.Windows.Forms.DataGridView();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLastOrder = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cardHistory = new DeliveryManagement.GUI.Widgets.CardPanel();
            this.gridHistory = new System.Windows.Forms.DataGridView();
            this.hColCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hColCreated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hColReceiver = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hColAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hColFee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hColCod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hColStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblHistoryTitle = new System.Windows.Forms.Label();
            this.tmrHistory = new System.Windows.Forms.Timer(this.components);
            this.pnlFilter.SuspendLayout();
            this.flowFilter.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            this.tlpBody.SuspendLayout();
            this.cardCustomers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCustomers)).BeginInit();
            this.cardHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridHistory)).BeginInit();
            this.SuspendLayout();
            //
            // pnlFilter
            //
            this.pnlFilter.Controls.Add(this.flowFilter);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Padding = new System.Windows.Forms.Padding(16, 14, 16, 8);
            this.pnlFilter.Size = new System.Drawing.Size(1000, 66);
            this.pnlFilter.TabIndex = 2;
            //
            // flowFilter
            //
            this.flowFilter.Controls.Add(this.txtSearch);
            this.flowFilter.Controls.Add(this.chkInactive);
            this.flowFilter.Controls.Add(this.btnSearch);
            this.flowFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowFilter.Name = "flowFilter";
            this.flowFilter.TabIndex = 0;
            this.flowFilter.WrapContents = false;
            //
            // txtSearch
            //
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 4, 14, 0);
            this.txtSearch.MaxLength = 50;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Tìm theo tên, SĐT hoặc mã khách hàng...";
            this.txtSearch.Size = new System.Drawing.Size(340, 25);
            this.txtSearch.TabIndex = 0;
            //
            // chkInactive
            //
            this.chkInactive.AutoSize = true;
            this.chkInactive.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.chkInactive.Margin = new System.Windows.Forms.Padding(0, 6, 16, 0);
            this.chkInactive.Name = "chkInactive";
            this.chkInactive.TabIndex = 1;
            this.chkInactive.Text = "Hiện cả khách hàng đã ngừng";
            this.chkInactive.UseVisualStyleBackColor = true;
            //
            // btnSearch
            //
            this.btnSearch.Margin = new System.Windows.Forms.Padding(0);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 34);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = true;
            //
            // pnlToolbar
            //
            this.pnlToolbar.Controls.Add(this.flowToolbar);
            this.pnlToolbar.Controls.Add(this.lblCount);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Padding = new System.Windows.Forms.Padding(0, 12, 0, 8);
            this.pnlToolbar.Size = new System.Drawing.Size(1000, 56);
            this.pnlToolbar.TabIndex = 1;
            //
            // flowToolbar
            //
            this.flowToolbar.Controls.Add(this.btnAdd);
            this.flowToolbar.Controls.Add(this.btnEdit);
            this.flowToolbar.Controls.Add(this.btnToggleActive);
            this.flowToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowToolbar.Name = "flowToolbar";
            this.flowToolbar.TabIndex = 0;
            this.flowToolbar.WrapContents = false;
            //
            // buttons
            //
            this.btnAdd.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(140, 36);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "＋ Thêm khách hàng";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnEdit.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(86, 36);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "✎ Sửa";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnToggleActive.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnToggleActive.Name = "btnToggleActive";
            this.btnToggleActive.Size = new System.Drawing.Size(150, 36);
            this.btnToggleActive.TabIndex = 2;
            this.btnToggleActive.Text = "Ngừng hoạt động";
            this.btnToggleActive.UseVisualStyleBackColor = true;
            //
            // lblCount
            //
            this.lblCount.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(260, 36);
            this.lblCount.TabIndex = 1;
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // tlpBody
            //
            this.tlpBody.ColumnCount = 1;
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBody.Controls.Add(this.cardCustomers, 0, 0);
            this.tlpBody.Controls.Add(this.cardHistory, 0, 1);
            this.tlpBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBody.Name = "tlpBody";
            this.tlpBody.RowCount = 2;
            this.tlpBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpBody.TabIndex = 0;
            //
            // cardCustomers
            //
            this.cardCustomers.Controls.Add(this.gridCustomers);
            this.cardCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardCustomers.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cardCustomers.Name = "cardCustomers";
            this.cardCustomers.Padding = new System.Windows.Forms.Padding(1);
            this.cardCustomers.TabIndex = 0;
            //
            // gridCustomers
            //
            this.gridCustomers.AutoGenerateColumns = false;
            this.gridCustomers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colCode, this.colName, this.colPhone, this.colEmail, this.colAddress,
                this.colOrderCount, this.colLastOrder, this.colActive });
            this.gridCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCustomers.Name = "gridCustomers";
            this.gridCustomers.TabIndex = 0;
            //
            // customer columns
            //
            this.colCode.DataPropertyName = "CustomerCode";
            this.colCode.HeaderText = "Mã KH";
            this.colCode.Name = "colCode";
            this.colCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCode.Width = 80;
            this.colName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colName.DataPropertyName = "FullName";
            this.colName.FillWeight = 60F;
            this.colName.HeaderText = "Tên khách hàng";
            this.colName.MinimumWidth = 120;
            this.colName.Name = "colName";
            this.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPhone.DataPropertyName = "Phone";
            this.colPhone.HeaderText = "Số điện thoại";
            this.colPhone.Name = "colPhone";
            this.colPhone.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPhone.Width = 120;
            this.colEmail.DataPropertyName = "Email";
            this.colEmail.HeaderText = "Email";
            this.colEmail.Name = "colEmail";
            this.colEmail.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colEmail.Width = 170;
            this.colAddress.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colAddress.DataPropertyName = "Address";
            this.colAddress.FillWeight = 100F;
            this.colAddress.HeaderText = "Địa chỉ";
            this.colAddress.MinimumWidth = 140;
            this.colAddress.Name = "colAddress";
            this.colAddress.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colOrderCount.DataPropertyName = "OrderCount";
            this.colOrderCount.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colOrderCount.HeaderText = "Số đơn";
            this.colOrderCount.Name = "colOrderCount";
            this.colOrderCount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colOrderCount.Width = 80;
            this.colLastOrder.DataPropertyName = "LastOrderAt";
            this.colLastOrder.DefaultCellStyle.Format = "dd/MM/yyyy";
            this.colLastOrder.HeaderText = "Đơn gần nhất";
            this.colLastOrder.Name = "colLastOrder";
            this.colLastOrder.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colLastOrder.Width = 110;
            this.colActive.DataPropertyName = "IsActive";
            this.colActive.HeaderText = "Trạng thái";
            this.colActive.Name = "colActive";
            this.colActive.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colActive.Width = 100;
            //
            // cardHistory
            //
            this.cardHistory.Controls.Add(this.gridHistory);
            this.cardHistory.Controls.Add(this.lblHistoryTitle);
            this.cardHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardHistory.Name = "cardHistory";
            this.cardHistory.Padding = new System.Windows.Forms.Padding(16, 12, 16, 8);
            this.cardHistory.TabIndex = 1;
            //
            // gridHistory
            //
            this.gridHistory.AutoGenerateColumns = false;
            this.gridHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.hColCode, this.hColCreated, this.hColReceiver, this.hColAddress,
                this.hColFee, this.hColCod, this.hColStatus });
            this.gridHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHistory.Name = "gridHistory";
            this.gridHistory.TabIndex = 1;
            //
            // history columns
            //
            this.hColCode.DataPropertyName = "TrackingCode";
            this.hColCode.HeaderText = "Mã vận đơn";
            this.hColCode.Name = "hColCode";
            this.hColCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.hColCode.Width = 140;
            this.hColCreated.DataPropertyName = "CreatedAt";
            this.hColCreated.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            this.hColCreated.HeaderText = "Ngày gửi";
            this.hColCreated.Name = "hColCreated";
            this.hColCreated.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.hColCreated.Width = 140;
            this.hColReceiver.DataPropertyName = "ReceiverName";
            this.hColReceiver.HeaderText = "Người nhận";
            this.hColReceiver.Name = "hColReceiver";
            this.hColReceiver.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.hColReceiver.Width = 160;
            this.hColAddress.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.hColAddress.DataPropertyName = "ReceiverAddress";
            this.hColAddress.HeaderText = "Địa chỉ nhận";
            this.hColAddress.MinimumWidth = 140;
            this.hColAddress.Name = "hColAddress";
            this.hColAddress.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.hColFee.DataPropertyName = "ShippingFee";
            this.hColFee.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.hColFee.DefaultCellStyle.Format = "N0";
            this.hColFee.HeaderText = "Phí VC";
            this.hColFee.Name = "hColFee";
            this.hColFee.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.hColFee.Width = 90;
            this.hColCod.DataPropertyName = "CodAmount";
            this.hColCod.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.hColCod.DefaultCellStyle.Format = "N0";
            this.hColCod.HeaderText = "COD";
            this.hColCod.Name = "hColCod";
            this.hColCod.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.hColCod.Width = 100;
            this.hColStatus.DataPropertyName = "StatusName";
            this.hColStatus.HeaderText = "Trạng thái";
            this.hColStatus.Name = "hColStatus";
            this.hColStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.hColStatus.Width = 130;
            //
            // lblHistoryTitle
            //
            this.lblHistoryTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHistoryTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblHistoryTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblHistoryTitle.Name = "lblHistoryTitle";
            this.lblHistoryTitle.Size = new System.Drawing.Size(100, 30);
            this.lblHistoryTitle.TabIndex = 0;
            this.lblHistoryTitle.Text = "Lịch sử gửi hàng";
            this.lblHistoryTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tmrHistory
            //
            this.tmrHistory.Interval = 250;
            this.tmrHistory.Tick += new System.EventHandler(this.TmrHistory_Tick);
            //
            // ucCustomerManagement
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this.tlpBody);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlFilter);
            this.Name = "ucCustomerManagement";
            this.Size = new System.Drawing.Size(1000, 640);
            this.pnlFilter.ResumeLayout(false);
            this.flowFilter.ResumeLayout(false);
            this.flowFilter.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.flowToolbar.ResumeLayout(false);
            this.tlpBody.ResumeLayout(false);
            this.cardCustomers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridCustomers)).EndInit();
            this.cardHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridHistory)).EndInit();
            this.ResumeLayout(false);
        }

        private CardPanel pnlFilter;
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.CheckBox chkInactive;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnToggleActive;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.TableLayoutPanel tlpBody;
        private CardPanel cardCustomers;
        private System.Windows.Forms.DataGridView gridCustomers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLastOrder;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActive;
        private CardPanel cardHistory;
        private System.Windows.Forms.DataGridView gridHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn hColCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn hColCreated;
        private System.Windows.Forms.DataGridViewTextBoxColumn hColReceiver;
        private System.Windows.Forms.DataGridViewTextBoxColumn hColAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn hColFee;
        private System.Windows.Forms.DataGridViewTextBoxColumn hColCod;
        private System.Windows.Forms.DataGridViewTextBoxColumn hColStatus;
        private System.Windows.Forms.Label lblHistoryTitle;
        private System.Windows.Forms.Timer tmrHistory;
    }
}
