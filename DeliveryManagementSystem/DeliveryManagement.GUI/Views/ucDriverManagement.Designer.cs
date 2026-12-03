#nullable disable
using DeliveryManagement.GUI.Widgets;

namespace DeliveryManagement.GUI.Views
{
    partial class ucDriverManagement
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
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.chkInactive = new System.Windows.Forms.CheckBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnSetReady = new System.Windows.Forms.Button();
            this.btnSetOff = new System.Windows.Forms.Button();
            this.btnToggleActive = new System.Windows.Forms.Button();
            this.pnlGridCard = new DeliveryManagement.GUI.Widgets.CardPanel();
            this.grid = new System.Windows.Forms.DataGridView();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPlate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colZone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActiveOrders = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsActive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSummary = new System.Windows.Forms.Label();
            this.pnlFilter.SuspendLayout();
            this.flowFilter.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            this.pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            //
            // pnlFilter
            //
            this.pnlFilter.Controls.Add(this.flowFilter);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Padding = new System.Windows.Forms.Padding(16, 14, 16, 8);
            this.pnlFilter.Size = new System.Drawing.Size(1000, 66);
            this.pnlFilter.TabIndex = 3;
            //
            // flowFilter
            //
            this.flowFilter.Controls.Add(this.txtSearch);
            this.flowFilter.Controls.Add(this.cboStatus);
            this.flowFilter.Controls.Add(this.chkInactive);
            this.flowFilter.Controls.Add(this.btnSearch);
            this.flowFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowFilter.Name = "flowFilter";
            this.flowFilter.TabIndex = 0;
            this.flowFilter.WrapContents = false;
            //
            // txtSearch
            //
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
            this.txtSearch.MaxLength = 50;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Tìm theo tên, SĐT, biển số, mã...";
            this.txtSearch.Size = new System.Drawing.Size(280, 25);
            this.txtSearch.TabIndex = 0;
            //
            // cboStatus
            //
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Margin = new System.Windows.Forms.Padding(0, 4, 14, 0);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(170, 25);
            this.cboStatus.TabIndex = 1;
            //
            // chkInactive
            //
            this.chkInactive.AutoSize = true;
            this.chkInactive.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.chkInactive.Margin = new System.Windows.Forms.Padding(0, 6, 16, 0);
            this.chkInactive.Name = "chkInactive";
            this.chkInactive.TabIndex = 2;
            this.chkInactive.Text = "Hiện cả tài xế đã ngừng hoạt động";
            this.chkInactive.UseVisualStyleBackColor = true;
            //
            // btnSearch
            //
            this.btnSearch.Margin = new System.Windows.Forms.Padding(0);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 34);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = true;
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
            this.flowToolbar.Controls.Add(this.btnAdd);
            this.flowToolbar.Controls.Add(this.btnEdit);
            this.flowToolbar.Controls.Add(this.btnSetReady);
            this.flowToolbar.Controls.Add(this.btnSetOff);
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
            this.btnAdd.Size = new System.Drawing.Size(120, 36);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "＋ Thêm tài xế";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnEdit.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(86, 36);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "✎ Sửa";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnSetReady.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSetReady.Name = "btnSetReady";
            this.btnSetReady.Size = new System.Drawing.Size(120, 36);
            this.btnSetReady.TabIndex = 2;
            this.btnSetReady.Text = "Đặt Sẵn sàng";
            this.btnSetReady.UseVisualStyleBackColor = true;
            this.btnSetOff.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSetOff.Name = "btnSetOff";
            this.btnSetOff.Size = new System.Drawing.Size(100, 36);
            this.btnSetOff.TabIndex = 3;
            this.btnSetOff.Text = "Đặt Nghỉ";
            this.btnSetOff.UseVisualStyleBackColor = true;
            this.btnToggleActive.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnToggleActive.Name = "btnToggleActive";
            this.btnToggleActive.Size = new System.Drawing.Size(150, 36);
            this.btnToggleActive.TabIndex = 4;
            this.btnToggleActive.Text = "Ngừng hoạt động";
            this.btnToggleActive.UseVisualStyleBackColor = true;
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
                this.colCode, this.colName, this.colPhone, this.colPlate, this.colVehicle,
                this.colZone, this.colStatus, this.colActiveOrders, this.colUser, this.colIsActive });
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Name = "grid";
            this.grid.TabIndex = 0;
            //
            // columns
            //
            this.colCode.DataPropertyName = "DriverCode";
            this.colCode.HeaderText = "Mã TX";
            this.colCode.Name = "colCode";
            this.colCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCode.Width = 80;
            this.colName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colName.DataPropertyName = "FullName";
            this.colName.FillWeight = 100F;
            this.colName.HeaderText = "Họ tên";
            this.colName.MinimumWidth = 120;
            this.colName.Name = "colName";
            this.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPhone.DataPropertyName = "Phone";
            this.colPhone.HeaderText = "Số điện thoại";
            this.colPhone.Name = "colPhone";
            this.colPhone.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPhone.Width = 120;
            this.colPlate.DataPropertyName = "LicensePlate";
            this.colPlate.HeaderText = "Biển số";
            this.colPlate.Name = "colPlate";
            this.colPlate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPlate.Width = 110;
            this.colVehicle.DataPropertyName = "VehicleType";
            this.colVehicle.HeaderText = "Loại xe";
            this.colVehicle.Name = "colVehicle";
            this.colVehicle.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colVehicle.Width = 110;
            this.colZone.DataPropertyName = "ZoneName";
            this.colZone.HeaderText = "Khu vực";
            this.colZone.Name = "colZone";
            this.colZone.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colZone.Width = 120;
            this.colStatus.DataPropertyName = "StatusName";
            this.colStatus.HeaderText = "Trạng thái";
            this.colStatus.Name = "colStatus";
            this.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colStatus.Width = 110;
            this.colActiveOrders.DataPropertyName = "ActiveOrderCount";
            this.colActiveOrders.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colActiveOrders.HeaderText = "Đơn đang xử lý";
            this.colActiveOrders.Name = "colActiveOrders";
            this.colActiveOrders.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colActiveOrders.Width = 120;
            this.colUser.DataPropertyName = "Username";
            this.colUser.HeaderText = "Tài khoản";
            this.colUser.Name = "colUser";
            this.colUser.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colUser.Width = 110;
            this.colIsActive.DataPropertyName = "IsActive";
            this.colIsActive.HeaderText = "Hoạt động";
            this.colIsActive.Name = "colIsActive";
            this.colIsActive.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colIsActive.Width = 100;
            //
            // lblSummary
            //
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(1000, 34);
            this.lblSummary.TabIndex = 1;
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // ucDriverManagement
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this.pnlGridCard);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlFilter);
            this.Name = "ucDriverManagement";
            this.Size = new System.Drawing.Size(1000, 640);
            this.pnlFilter.ResumeLayout(false);
            this.flowFilter.ResumeLayout(false);
            this.flowFilter.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.flowToolbar.ResumeLayout(false);
            this.pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }

        private CardPanel pnlFilter;
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.CheckBox chkInactive;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnSetReady;
        private System.Windows.Forms.Button btnSetOff;
        private System.Windows.Forms.Button btnToggleActive;
        private CardPanel pnlGridCard;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActiveOrders;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIsActive;
        private System.Windows.Forms.Label lblSummary;
    }
}
