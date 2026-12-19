using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class frmLogin : Form
    {
private Label lblTitle = null!;
        private Label lblUser = null!;
        private Label lblPass = null!;
        private TextBox txtUser = null!;
        private TextBox txtPass = null!;
        private Button btnLogin = null!;

        public frmLogin()
        {
            InitializeComponent();
            BuildLoginUI();
        }

        private void BuildLoginUI()
        {
            Text = "Đăng nhập - Sunny MiniMart";
            Size = new Size(760, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            BackColor = Color.FromArgb(244, 246, 250);
            Font = new Font("Segoe UI", 10F);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 255));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var brand = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(24, 30, 48), Padding = new Padding(28) };
            var brandTitle = new Label
            {
                Text = "🛒\nSUNNY\nMINIMART",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 165,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var brandText = new Label { Text = "HỆ THỐNG QUẢN LÝ\nBÁN LẺ & TỒN KHO", Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(190, 205, 230), AutoSize = false, Dock = DockStyle.Top, Height = 70 };
            brand.Controls.Add(brandText);
            brand.Controls.Add(brandTitle);
            layout.Controls.Add(brand, 0, 0);

            var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(48, 38, 48, 28), BackColor = Color.White };
            layout.Controls.Add(content, 1, 0);
            Controls.Add(layout);
            lblTitle = new Label { Text = "Chào mừng trở lại", Font = new Font("Segoe UI", 21F, FontStyle.Bold), ForeColor = Color.FromArgb(24, 30, 48), AutoSize = true, Location = new Point(48, 34) };
            var subtitle = new Label { Text = "Đăng nhập bằng tài khoản nhân viên của bạn.", Font = new Font("Segoe UI", 10F), ForeColor = Color.DimGray, AutoSize = true, Location = new Point(50, 78) };
            lblUser = new Label
            {
                Text = "TÊN ĐĂNG NHẬP",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(75, 85, 99),
                AutoSize = true,
                Location = new Point(50, 132)
            };

            txtUser = new TextBox
            {
                Name = "txtUser",
                Font = new Font("Segoe UI", 11F),
                Location = new Point(50, 156),
                Size = new Size(350, 34),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblPass = new Label
            {
                Text = "MẬT KHẨU",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(75, 85, 99),
                AutoSize = true,
                Location = new Point(50, 211)
            };

            txtPass = new TextBox
            {
                Name = "txtPass",
                Font = new Font("Segoe UI", 11F),
                Location = new Point(50, 235),
                Size = new Size(350, 34),
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true
            };

            btnLogin = new Button
            {
                Name = "btnLogin",
                Text = "ĐĂNG NHẬP",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(50, 294),
                Size = new Size(350, 44),
                BackColor = Color.FromArgb(41, 100, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += btnLogin_Click;
            txtPass.KeyDown += (_, args) => { if (args.KeyCode == Keys.Enter) { args.SuppressKeyPress = true; btnLogin.PerformClick(); } };

            var hint = new Label { Text = "Tài khoản mẫu: admin, cashier hoặc cashier2\nMật khẩu: 123456", Font = new Font("Segoe UI", 9F), ForeColor = Color.Gray, AutoSize = true, Location = new Point(50, 357) };
            content.Controls.Add(lblTitle);
            content.Controls.Add(subtitle);
            content.Controls.Add(lblUser);
            content.Controls.Add(txtUser);
            content.Controls.Add(lblPass);
            content.Controls.Add(txtPass);
            content.Controls.Add(btnLogin);
            content.Controls.Add(hint);
            AcceptButton = btnLogin;
        }

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            try
            {
                if (!await ApiClientService.LoginAsync(username, password))
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show($"Đăng nhập thành công với quyền: {SessionManager.CurrentRole}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Hide();
                using var mainForm = new Form1();
                mainForm.ShowDialog();

                if (mainForm.LogoutRequested)
                {
                    SessionManager.Clear();
                    txtPass.Clear();
                    Show();
                    txtUser.Focus();
                    return;
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) btnLogin.Enabled = true;
            }
        }
    }
}




