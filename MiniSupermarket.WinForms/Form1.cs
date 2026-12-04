using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class Form1 : Form
    {
        private FormCategoryManagement? _categoryForm;
        private FormCustomerManagement? _customerForm;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Hệ Thống Quản Lý Siêu Thị Mini";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(440, 270);
            this.BackColor = Color.WhiteSmoke;

            Button btnCategory = new Button
            {
                Text = "1. Quản lý Nhóm Hàng Hóa",
                Location = new Point(65, 45),
                Size = new Size(295, 52),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 123, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCategory.FlatAppearance.BorderSize = 0;
            btnCategory.Click += BtnCategory_Click;

            Button btnCustomer = new Button
            {
                Text = "2. Quản lý Khách Hàng",
                Location = new Point(65, 118),
                Size = new Size(295, 52),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCustomer.FlatAppearance.BorderSize = 0;
            btnCustomer.Click += BtnCustomer_Click;

            this.Controls.Add(btnCategory);
            this.Controls.Add(btnCustomer);
        }

        private void BtnCategory_Click(object? sender, EventArgs e)
        {
            if (_categoryForm == null || _categoryForm.IsDisposed)
            {
                _categoryForm = new FormCategoryManagement();
                _categoryForm.FormClosed += (s, args) => _categoryForm = null;
                _categoryForm.Show();
            }
            else
            {
                _categoryForm.BringToFront();
                _categoryForm.Focus();
            }
        }

        private void BtnCustomer_Click(object? sender, EventArgs e)
        {
            if (_customerForm == null || _customerForm.IsDisposed)
            {
                _customerForm = new FormCustomerManagement();
                _customerForm.FormClosed += (s, args) => _customerForm = null;
                _customerForm.Show();
            }
            else
            {
                _customerForm.BringToFront();
                _customerForm.Focus();
            }
        }
    }
}