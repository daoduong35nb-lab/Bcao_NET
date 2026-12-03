using System.Drawing.Drawing2D;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;
using DeliveryManagement.GUI.Views;
using DeliveryManagement.GUI.Widgets;

namespace DeliveryManagement.GUI.Forms;

/// <summary>
/// Màn hình chính: sidebar bên trái + vùng nội dung. Mỗi mục menu nạp một UserControl;
/// UserControl được giữ lại (cache) và chỉ ẩn/hiện nên chuyển màn hình rất mượt, không nhấp nháy.
/// </summary>
public partial class MainForm : Form
{
    /// <summary>Mô tả một mục menu / màn hình. Key dùng để cache, IsAllowed quyết định có hiện mục này không.</summary>
    private sealed record ModuleDef(string Key, string Title, string Icon, Func<bool> IsAllowed, Func<Control> Factory);

    private readonly AuthService _auth = new();
    private readonly Dictionary<string, Control> _views = new();
    private readonly Dictionary<string, SidebarButton> _buttons = new();
    private readonly List<ModuleDef> _modules;

    /// <summary>true nếu người dùng bấm "Thoát" (đăng xuất) để quay lại màn hình đăng nhập.</summary>
    public bool LogoutRequested { get; private set; }

    public MainForm()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) { _modules = new(); return; }

        _modules = BuildModules();

        StyleSidebarButton(btnChangePassword);
        StyleSidebarButton(btnLogout);
        btnChangePassword.Click += (_, _) => OpenChangePassword();
        btnLogout.Click += BtnLogout_Click;
        FormClosing += MainForm_FormClosing;
        Shown += (_, _) => OpenFirstModule();

        MakeAvatarRound();
        ApplyUserInfo();
        BuildMenu();

        TmrClock_Tick(this, EventArgs.Empty);
        tmrClock.Start();
    }

    // ------------------------------------------------------------------
    // Danh sách màn hình (menu). Muốn thêm màn hình mới chỉ cần thêm một dòng ModuleDef.
    // ------------------------------------------------------------------
    private static List<ModuleDef> BuildModules() => new()
    {
        new("dashboard", "Tổng quan", "📊",
            () => SessionContext.Has(Permission.ViewDashboard),
            () => new ucDashboard()),

        new("orders", "Quản lý đơn hàng", "📦",
            () => SessionContext.Has(Permission.ViewOrders) || SessionContext.Has(Permission.ViewOwnOrders),
            () => new ucOrderManagement()),

        new("customers", "Khách hàng", "👥",
            () => SessionContext.Has(Permission.ManageCustomers),
            () => new ucCustomerManagement()),

        new("drivers", "Tài xế", "🚚",
            () => SessionContext.Has(Permission.ViewDrivers),
            () => new ucDriverManagement()),

        new("cod", "Đối soát COD", "💰",
            () => SessionContext.Has(Permission.ViewCodReport) || SessionContext.Has(Permission.ViewOwnCod),
            () => new ucCodReport())
    };

    // ------------------------------------------------------------------
    // Sidebar
    // ------------------------------------------------------------------

    private void BuildMenu()
    {
        // Nút dùng Dock = Top: control thêm sau nằm phía trên, nên duyệt ngược để thứ tự hiển thị đúng.
        foreach (var module in Enumerable.Reverse(_modules.Where(m => m.IsAllowed())))
        {
            var button = new SidebarButton
            {
                Dock = DockStyle.Top,
                Text = module.Title,
                IconText = module.Icon,
                Tag = module.Key
            };
            button.Click += (_, _) => ShowModule(module.Key);

            _buttons[module.Key] = button;
            pnlMenu.Controls.Add(button);
        }
    }

    private void OpenFirstModule()
    {
        var first = _modules.FirstOrDefault(m => m.IsAllowed());
        if (first is null)
        {
            lblPageTitle.Text = "Không có chức năng nào được cấp quyền";
            return;
        }

        ShowModule(first.Key);
    }

    private void ShowModule(string key)
    {
        var module = _modules.First(m => m.Key == key);

        if (!_views.TryGetValue(key, out var view))
        {
            view = module.Factory();
            view.Dock = DockStyle.Fill;
            view.Visible = false;
            pnlContent.Controls.Add(view);
            _views[key] = view;
        }

        foreach (var (otherKey, other) in _views)
            other.Visible = otherKey == key;

        view.BringToFront();

        foreach (var (buttonKey, button) in _buttons)
            button.Selected = buttonKey == key;

        lblPageTitle.Text = module.Title;

        if (view is IRefreshableView refreshable)
            _ = RefreshSafeAsync(refreshable);
    }

    private async Task RefreshSafeAsync(IRefreshableView view)
    {
        try
        {
            await view.RefreshDataAsync();
        }
        catch (Exception ex)
        {
            if (!IsDisposed) UiMessage.ShowError(this, ex);
        }
    }

    // ------------------------------------------------------------------
    // Thông tin người dùng, đăng xuất, đổi mật khẩu
    // ------------------------------------------------------------------

    private void ApplyUserInfo()
    {
        var user = SessionContext.CurrentUser;
        if (user is null) return;

        lblUserName.Text = user.FullName;
        lblUserRole.Text = user.RoleName;

        var lastWord = user.FullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).LastOrDefault();
        lblAvatar.Text = string.IsNullOrEmpty(lastWord) ? "?" : lastWord[..1].ToUpperInvariant();
    }

    private void MakeAvatarRound()
    {
        using var path = new GraphicsPath();
        path.AddEllipse(0, 0, lblAvatar.Width, lblAvatar.Height);
        lblAvatar.Region = new Region(path);
    }

    private static void StyleSidebarButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#334155");
        button.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#475569");
        button.UseVisualStyleBackColor = false;
        button.BackColor = ColorTranslator.FromHtml("#273449");
        button.ForeColor = FlatTheme.SidebarText;
        button.Font = FlatTheme.SmallFont;
        button.Cursor = Cursors.Hand;
    }

    private void OpenChangePassword()
    {
        using var dialog = new ChangePasswordForm();
        dialog.ShowDialog(this);
    }

    private void BtnLogout_Click(object? sender, EventArgs e)
    {
        if (!UiMessage.Confirm(this, "Bạn có chắc muốn đăng xuất?")) return;

        _auth.Logout();
        LogoutRequested = true;
        Close();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        // Bấm nút X của cửa sổ: hỏi xác nhận trước khi thoát hẳn ứng dụng.
        if (!LogoutRequested && e.CloseReason == CloseReason.UserClosing &&
            !UiMessage.Confirm(this, "Bạn có chắc muốn thoát ứng dụng?"))
        {
            e.Cancel = true;
        }
    }

    // ------------------------------------------------------------------
    // Header
    // ------------------------------------------------------------------

    private void TmrClock_Tick(object? sender, EventArgs e) =>
        lblClock.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy  HH:mm:ss", UiFormat.Vi);

    /// <summary>Vẽ đường kẻ mảnh dưới thanh tiêu đề để tách khỏi vùng nội dung.</summary>
    private void PnlHeader_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(FlatTheme.Border);
        e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
    }
}
