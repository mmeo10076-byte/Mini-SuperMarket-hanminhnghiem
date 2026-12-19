using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms;

/// <summary>Single-form application shell for Buổi 4.</summary>
public partial class Form1 : Form
{
    private readonly Panel _sidebar = new();
    private readonly Panel _contentHost = new();
    private readonly Panel _workspace = new();
    private readonly Label _title = new();
    private readonly Label _userInfo = new();
    private readonly Dictionary<string, Button> _menu = new();
    private readonly HashSet<string> _allowedMenuKeys = new(StringComparer.OrdinalIgnoreCase);
    private Form? _activeForm;
    public bool LogoutRequested { get; private set; }

    public Form1()
    {
        InitializeComponent();
        BuildShell();
        ApplyRolePermissions();
        OpenDefaultScreen();
    }

    private void BuildShell()
    {
        Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1280, 720);
        MinimumSize = new Size(1000, 600);
        BackColor = Color.FromArgb(244, 245, 247);

        var shell = new Panel { Dock = DockStyle.Fill, BackColor = BackColor };
        Controls.Add(shell);

        _sidebar.Dock = DockStyle.None;
        _sidebar.BackColor = Color.FromArgb(24, 30, 48);
        _contentHost.Dock = DockStyle.None;
        shell.Controls.Add(_contentHost);
        shell.Controls.Add(_sidebar);
        _sidebar.BringToFront();

        var logo = new Label { Text = "🛒 MiniMart POS", ForeColor = Color.White, Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Dock = DockStyle.Top, Height = 72, TextAlign = ContentAlignment.MiddleCenter };
        _sidebar.Controls.Add(logo);
        var footer = new Panel { Dock = DockStyle.Bottom, Height = 62, BackColor = _sidebar.BackColor };
        _sidebar.Controls.Add(footer);
        var logout = MakeButton("🚪  Đăng xuất");
        logout.Dock = DockStyle.Fill;
        logout.Click += Logout_Click;
        footer.Controls.Add(logout);

        var nav = new FlowLayoutPanel { Dock = DockStyle.None, FlowDirection = FlowDirection.TopDown, WrapContents = false,
            AutoScroll = true, BackColor = _sidebar.BackColor, Padding = new Padding(8, 8, 8, 0) };
        _sidebar.Controls.Add(nav);
        AddNavigation(nav, "POS", "🛒  Bán hàng (POS)", () => OpenChild(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", "POS"));
        AddNavigation(nav, "Category", "📁  Quản lý Danh mục", () => OpenChild(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", "Category"));
        AddNavigation(nav, "Product", "📦  Quản lý Sản phẩm", () => OpenChild(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", "Product"));
        AddNavigation(nav, "Customer", "👥  Quản lý Khách hàng", () => OpenChild(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", "Customer"));
        AddNavigation(nav, "Reports", "📊  Báo cáo Doanh thu", () => OpenReports());
        AddNavigation(nav, "Users", "🛡  Quản trị Tài khoản", () => OpenChild(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN", "Users"));

        var header = new Panel { Dock = DockStyle.None, BackColor = Color.White, Padding = new Padding(22, 0, 22, 0) };
        _contentHost.Controls.Add(_workspace);
        _contentHost.Controls.Add(header);
        header.BringToFront();
        _title.Text = "BÀN LÀM VIỆC HỆ THỐNG";
        _title.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        _title.AutoSize = false;
        _title.Dock = DockStyle.None;
        _title.TextAlign = ContentAlignment.MiddleLeft;
        header.Controls.Add(_title);
        _userInfo.Text = $"Nhân viên: {SessionManager.CurrentUsername} | Vai trò: [{SessionManager.CurrentRole}]";
        _userInfo.Font = new Font("Segoe UI", 10);
        _userInfo.AutoSize = false;
        _userInfo.Dock = DockStyle.None;
        _userInfo.TextAlign = ContentAlignment.MiddleRight;
        header.Controls.Add(_userInfo);

        _workspace.Dock = DockStyle.None;
        _workspace.BackColor = Color.FromArgb(244, 245, 247);
        _workspace.Padding = new Padding(12);

        void LayoutShell()
        {
            const int sidebarWidth = 230;
            const int headerHeight = 60;
            _sidebar.SetBounds(0, 0, sidebarWidth, shell.ClientSize.Height);
            nav.SetBounds(0, 72, sidebarWidth, Math.Max(0, shell.ClientSize.Height - 72 - 62));
            _contentHost.SetBounds(sidebarWidth, 0, Math.Max(0, shell.ClientSize.Width - sidebarWidth), shell.ClientSize.Height);
            header.SetBounds(0, 0, _contentHost.ClientSize.Width, headerHeight);
            int userInfoWidth = TextRenderer.MeasureText(_userInfo.Text, _userInfo.Font).Width;
            _title.SetBounds(header.Padding.Left, 0, Math.Max(0, header.ClientSize.Width - userInfoWidth - header.Padding.Horizontal - 12), headerHeight);
            _userInfo.SetBounds(Math.Max(header.Padding.Left, header.ClientSize.Width - header.Padding.Right - userInfoWidth), 0, userInfoWidth, headerHeight);
            _workspace.SetBounds(0, headerHeight, _contentHost.ClientSize.Width, Math.Max(0, _contentHost.ClientSize.Height - headerHeight));
        }

        shell.Resize += (_, _) => LayoutShell();
        _contentHost.Resize += (_, _) => LayoutShell();
        LayoutShell();
    }

    private static Button MakeButton(string text) => new()
    {
        Text = text, Height = 45, Width = 206, TextAlign = ContentAlignment.MiddleLeft,
        Font = new Font("Segoe UI", 9.5F), ForeColor = Color.White, BackColor = Color.FromArgb(24, 30, 48),
        FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Margin = new Padding(0, 2, 0, 2), Padding = new Padding(10, 0, 0, 0)
    };

    private void AddNavigation(FlowLayoutPanel nav, string key, string label, Action action)
    {
        var button = MakeButton(label);
        button.Click += (_, _) => action();
        _menu[key] = button;
        nav.Controls.Add(button);
    }

    private void ApplyRolePermissions()
    {
        var role = SessionManager.CurrentRole.Trim();
        var allowed = role.ToUpperInvariant() switch
        {
            "ADMIN" => new[] { "POS", "Category", "Product", "Customer", "Reports", "Users" },
            "CASHIER" => new[] { "POS", "Customer" },
            "WAREHOUSE" => new[] { "Category", "Product" },
            _ => Array.Empty<string>()
        };
        if (allowed.Length == 0)
        {
            MessageBox.Show("Tài khoản chưa được cấp quyền hạn hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            BeginInvoke(Close);
            return;
        }
        _allowedMenuKeys.Clear();
        _allowedMenuKeys.UnionWith(allowed);
        foreach (var pair in _menu) pair.Value.Visible = allowed.Contains(pair.Key);
    }

    private void OpenDefaultScreen()
    {
        switch (SessionManager.CurrentRole.Trim().ToUpperInvariant())
        {
            case "ADMIN": OpenChild(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", "Category"); break;
            case "CASHIER": OpenChild(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", "POS"); break;
            case "WAREHOUSE": OpenChild(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", "Product"); break;
        }
    }

    private void OpenChild(Form child, string title, string key)
    {
        if (!IsAllowed(key)) { DenyAccess(); child.Dispose(); return; }
        _activeForm?.Close();
        _activeForm?.Dispose();
        foreach (var button in _menu.Values) button.BackColor = Color.FromArgb(24, 30, 48);
        _menu[key].BackColor = Color.FromArgb(41, 100, 180);
        _activeForm = child;
        child.TopLevel = false;
        child.FormBorderStyle = FormBorderStyle.None;
        child.Dock = DockStyle.Fill;
        _workspace.Controls.Clear();
        _workspace.Controls.Add(child);
        _title.Text = title;
        child.Show();
    }

    private bool IsAllowed(string key) => _allowedMenuKeys.Contains(key);
    private void DenyAccess() => MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);

    private void OpenReports()
    {
        if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase)) { DenyAccess(); return; }
        OpenChild(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT", "Reports");
    }

    private void Logout_Click(object? sender, EventArgs e)
    {
        if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất phiên làm việc?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        SessionManager.Clear();
        LogoutRequested = true;
        Close();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _activeForm?.Dispose();
        base.OnFormClosed(e);
    }
}
