#nullable disable
using DeliveryManagement.GUI.Widgets;

namespace DeliveryManagement.GUI.Views
{
    partial class ucDashboard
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.flowFilters = new System.Windows.Forms.FlowLayoutPanel();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.cboPeriod = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.tlpKpi = new System.Windows.Forms.TableLayoutPanel();
            this.kpiTotal = new DeliveryManagement.GUI.Widgets.KpiCard();
            this.kpiDelivering = new DeliveryManagement.GUI.Widgets.KpiCard();
            this.kpiDelivered = new DeliveryManagement.GUI.Widgets.KpiCard();
            this.kpiFailed = new DeliveryManagement.GUI.Widgets.KpiCard();
            this.kpiCod = new DeliveryManagement.GUI.Widgets.KpiCard();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.tlpCharts = new System.Windows.Forms.TableLayoutPanel();
            this.cardOrders = new DeliveryManagement.GUI.Widgets.CardPanel();
            this.chartOrders = new DeliveryManagement.GUI.Widgets.SimpleChart();
            this.lblOrdersTitle = new System.Windows.Forms.Label();
            this.cardRevenue = new DeliveryManagement.GUI.Widgets.CardPanel();
            this.chartRevenue = new DeliveryManagement.GUI.Widgets.SimpleChart();
            this.lblRevenueTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.tmrAutoRefresh = new System.Windows.Forms.Timer(this.components);
            this.pnlTop.SuspendLayout();
            this.flowFilters.SuspendLayout();
            this.tlpKpi.SuspendLayout();
            this.tlpCharts.SuspendLayout();
            this.cardOrders.SuspendLayout();
            this.cardRevenue.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlTop
            //
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.flowFilters);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1000, 52);
            this.pnlTop.TabIndex = 4;
            //
            // lblTitle
            //
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Số liệu theo ngày";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // flowFilters
            //
            this.flowFilters.AutoSize = true;
            this.flowFilters.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowFilters.Controls.Add(this.dtpDate);
            this.flowFilters.Controls.Add(this.cboPeriod);
            this.flowFilters.Controls.Add(this.btnRefresh);
            this.flowFilters.Dock = System.Windows.Forms.DockStyle.Right;
            this.flowFilters.Name = "flowFilters";
            this.flowFilters.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.flowFilters.TabIndex = 1;
            this.flowFilters.WrapContents = false;
            //
            // dtpDate
            //
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(120, 25);
            this.dtpDate.TabIndex = 0;
            //
            // cboPeriod
            //
            this.cboPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPeriod.FormattingEnabled = true;
            this.cboPeriod.Items.AddRange(new object[] { "14 ngày gần nhất", "30 ngày gần nhất", "12 tháng trong năm" });
            this.cboPeriod.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
            this.cboPeriod.Name = "cboPeriod";
            this.cboPeriod.Size = new System.Drawing.Size(170, 25);
            this.cboPeriod.TabIndex = 1;
            //
            // btnRefresh
            //
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 32);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "↻  Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = true;
            //
            // tlpKpi
            //
            this.tlpKpi.ColumnCount = 5;
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpKpi.Controls.Add(this.kpiTotal, 0, 0);
            this.tlpKpi.Controls.Add(this.kpiDelivering, 1, 0);
            this.tlpKpi.Controls.Add(this.kpiDelivered, 2, 0);
            this.tlpKpi.Controls.Add(this.kpiFailed, 3, 0);
            this.tlpKpi.Controls.Add(this.kpiCod, 4, 0);
            this.tlpKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpKpi.Name = "tlpKpi";
            this.tlpKpi.RowCount = 1;
            this.tlpKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpi.Size = new System.Drawing.Size(1000, 118);
            this.tlpKpi.TabIndex = 3;
            //
            // kpiTotal
            //
            this.kpiTotal.AccentColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.kpiTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiTotal.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.kpiTotal.Name = "kpiTotal";
            this.kpiTotal.TabIndex = 0;
            this.kpiTotal.Title = "Tổng đơn hôm nay";
            //
            // kpiDelivering
            //
            this.kpiDelivering.AccentColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.kpiDelivering.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiDelivering.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.kpiDelivering.Name = "kpiDelivering";
            this.kpiDelivering.TabIndex = 1;
            this.kpiDelivering.Title = "Đang giao";
            //
            // kpiDelivered
            //
            this.kpiDelivered.AccentColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.kpiDelivered.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiDelivered.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.kpiDelivered.Name = "kpiDelivered";
            this.kpiDelivered.TabIndex = 2;
            this.kpiDelivered.Title = "Giao thành công";
            //
            // kpiFailed
            //
            this.kpiFailed.AccentColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.kpiFailed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiFailed.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.kpiFailed.Name = "kpiFailed";
            this.kpiFailed.TabIndex = 3;
            this.kpiFailed.Title = "Giao thất bại";
            //
            // kpiCod
            //
            this.kpiCod.AccentColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.kpiCod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiCod.Margin = new System.Windows.Forms.Padding(0);
            this.kpiCod.Name = "kpiCod";
            this.kpiCod.TabIndex = 4;
            this.kpiCod.Title = "Tổng tiền COD cần thu";
            //
            // pnlSpacer
            //
            this.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer.Name = "pnlSpacer";
            this.pnlSpacer.Size = new System.Drawing.Size(1000, 16);
            this.pnlSpacer.TabIndex = 2;
            //
            // tlpCharts
            //
            this.tlpCharts.ColumnCount = 2;
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCharts.Controls.Add(this.cardOrders, 0, 0);
            this.tlpCharts.Controls.Add(this.cardRevenue, 1, 0);
            this.tlpCharts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCharts.Name = "tlpCharts";
            this.tlpCharts.RowCount = 1;
            this.tlpCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCharts.TabIndex = 0;
            //
            // cardOrders
            //
            this.cardOrders.Controls.Add(this.chartOrders);
            this.cardOrders.Controls.Add(this.lblOrdersTitle);
            this.cardOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardOrders.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cardOrders.Name = "cardOrders";
            this.cardOrders.TabIndex = 0;
            //
            // chartOrders
            //
            this.chartOrders.AccentColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.chartOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartOrders.Kind = DeliveryManagement.GUI.Widgets.ChartKind.Bar;
            this.chartOrders.MinNiceMax = 4m;
            this.chartOrders.Name = "chartOrders";
            this.chartOrders.TabIndex = 1;
            //
            // lblOrdersTitle
            //
            this.lblOrdersTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblOrdersTitle.Name = "lblOrdersTitle";
            this.lblOrdersTitle.Size = new System.Drawing.Size(100, 30);
            this.lblOrdersTitle.TabIndex = 0;
            this.lblOrdersTitle.Text = "Số lượng đơn hàng";
            this.lblOrdersTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cardRevenue
            //
            this.cardRevenue.Controls.Add(this.chartRevenue);
            this.cardRevenue.Controls.Add(this.lblRevenueTitle);
            this.cardRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardRevenue.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.cardRevenue.Name = "cardRevenue";
            this.cardRevenue.TabIndex = 1;
            //
            // chartRevenue
            //
            this.chartRevenue.AccentColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.chartRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartRevenue.Kind = DeliveryManagement.GUI.Widgets.ChartKind.Line;
            this.chartRevenue.Name = "chartRevenue";
            this.chartRevenue.TabIndex = 1;
            //
            // lblRevenueTitle
            //
            this.lblRevenueTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRevenueTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblRevenueTitle.Name = "lblRevenueTitle";
            this.lblRevenueTitle.Size = new System.Drawing.Size(100, 30);
            this.lblRevenueTitle.TabIndex = 0;
            this.lblRevenueTitle.Text = "Doanh thu (phí vận chuyển)";
            this.lblRevenueTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblStatus
            //
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(1000, 28);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // tmrAutoRefresh
            //
            this.tmrAutoRefresh.Interval = 60000;
            this.tmrAutoRefresh.Tick += new System.EventHandler(this.TmrAutoRefresh_Tick);
            //
            // ucDashboard  (control thêm sau được dock trước: pnlTop nằm trên cùng, tlpCharts lấp phần còn lại)
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this.tlpCharts);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.pnlSpacer);
            this.Controls.Add(this.tlpKpi);
            this.Controls.Add(this.pnlTop);
            this.Name = "ucDashboard";
            this.Size = new System.Drawing.Size(1000, 640);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.flowFilters.ResumeLayout(false);
            this.tlpKpi.ResumeLayout(false);
            this.tlpCharts.ResumeLayout(false);
            this.cardOrders.ResumeLayout(false);
            this.cardRevenue.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.FlowLayoutPanel flowFilters;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox cboPeriod;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TableLayoutPanel tlpKpi;
        private KpiCard kpiTotal;
        private KpiCard kpiDelivering;
        private KpiCard kpiDelivered;
        private KpiCard kpiFailed;
        private KpiCard kpiCod;
        private System.Windows.Forms.Panel pnlSpacer;
        private System.Windows.Forms.TableLayoutPanel tlpCharts;
        private CardPanel cardOrders;
        private SimpleChart chartOrders;
        private System.Windows.Forms.Label lblOrdersTitle;
        private CardPanel cardRevenue;
        private SimpleChart chartRevenue;
        private System.Windows.Forms.Label lblRevenueTitle;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Timer tmrAutoRefresh;
    }
}
