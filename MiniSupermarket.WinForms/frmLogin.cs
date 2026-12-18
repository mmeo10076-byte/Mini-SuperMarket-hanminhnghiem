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
            this.Text = "Đăng nhập hệ thống - Văn phòng phẩm Sunny";
            this.Size = new Size(400, 260);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            lblTitle = new Label
            {
                Text = "ĐĂNG NHẬP HỆ THỐNG",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(95, 18)
            };

            lblUser = new Label
            {
                Text = "Tài khoản:",
                Font = new Font("Segoe UI", 10F),
                AutoSize = true,
                Location = new Point(35, 68)
            };

            txtUser = new TextBox
            {
                Name = "txtUser",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(140, 65),
                Size = new Size(205, 27)
            };

            lblPass = new Label
            {
                Text = "Mật khẩu:",
                Font = new Font("Segoe UI", 10F),
                AutoSize = true,
                Location = new Point(35, 112)
            };

            txtPass = new TextBox
            {
                Name = "txtPass",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(140, 109),
                Size = new Size(205, 27),
                UseSystemPasswordChar = true
            };

            btnLogin = new Button
            {
                Name = "btnLogin",
                Text = "Đăng nhập hệ thống",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(140, 158),
                Size = new Size(205, 36)
            };
            btnLogin.Click += btnLogin_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUser);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPass);
            this.Controls.Add(btnLogin);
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




