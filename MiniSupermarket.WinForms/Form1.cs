using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class Form1 : Form
    {
        public bool LogoutRequested { get; private set; }

        public Form1()
        {
            InitializeComponent();
            BuildRoleMenu();
        }

        private void BuildRoleMenu()
        {
            bool isAdmin = SessionManager.CurrentRole == "Admin";
            Text = $"MiniSupermarket - {SessionManager.CurrentRole}";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(480, 380);
            BackColor = Color.WhiteSmoke;

            var title = new Label
            {
                Text = isAdmin ? "BẢNG ĐIỀU KHIỂN QUẢN TRỊ" : "MÀN HÌNH NHÂN VIÊN THU NGÂN",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(65, 25)
            };
            Controls.Add(title);

            int y = 85;
            AddMenuButton(
                isAdmin ? "Quản lý Nhóm hàng hóa" : "Xem danh sách nhóm hàng hóa",
                y,
                () => OpenForm(new FormCategoryManagement()));
            y += 65;
            AddMenuButton("Quản lý Khách hàng thân thiết", y, () => OpenForm(new FormCustomerManagement()));

            var label = new Label
            {
                Text = isAdmin
                    ? "Admin: toàn quyền quản lý danh mục và khách hàng."
                    : "Cashier: xem nhóm hàng; xem, tìm, thêm, sửa khách hàng; không được xóa.",
                AutoSize = false,
                Size = new Size(410, 42),
                Location = new Point(28, y + 58),
                ForeColor = Color.DimGray
            };
            Controls.Add(label);

            var btnLogout = new Button
            {
                Text = "Đăng xuất / Đổi tài khoản",
                Location = new Point(65, y + 105),
                Size = new Size(330, 40),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += btnLogout_Click;
            Controls.Add(btnLogout);
        }

        private void AddMenuButton(string text, int y, Action onClick)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(65, y),
                Size = new Size(330, 48),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 123, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += (_, _) => onClick();
            Controls.Add(button);
        }

        private void OpenForm(Form form)
        {
            using (form) form.ShowDialog(this);
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn muốn đăng xuất để đăng nhập bằng tài khoản khác?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            LogoutRequested = true;
            Close();
        }
    }
}
