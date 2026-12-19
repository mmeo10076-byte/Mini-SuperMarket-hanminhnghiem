using System.Drawing;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms;

/// <summary>Buổi 4 child screen. API-backed POS and checkout are scheduled for Buổi 5.</summary>
public sealed class FormPOS : Form
{
    public FormPOS()
    {
        Text = "Bán hàng POS";
        BackColor = Color.White;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Padding = new Padding(18) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var barcode = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Quét hoặc nhập mã vạch (Enter)" };
        layout.Controls.Add(barcode, 0, 0);
        var cart = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        cart.Columns.Add("Barcode", "Mã SP"); cart.Columns.Add("ProductName", "Tên sản phẩm"); cart.Columns.Add("UnitPrice", "Đơn giá"); cart.Columns.Add("Quantity", "SL"); cart.Columns.Add("LineTotal", "Thành tiền");
        layout.Controls.Add(cart, 0, 1);
        var payment = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(18), WrapContents = false };
        payment.Controls.Add(new Label { Text = "Khách hàng / SĐT", AutoSize = true });
        payment.Controls.Add(new TextBox { Width = 260, PlaceholderText = "Số điện thoại thành viên" });
        payment.Controls.Add(new Label { Text = "Tổng tiền: 0 đ", Font = new Font("Segoe UI", 18, FontStyle.Bold), AutoSize = true, Margin = new Padding(0, 24, 0, 12) });
        payment.Controls.Add(new TextBox { Width = 260, PlaceholderText = "Tiền khách đưa" });
        payment.Controls.Add(new Label { Text = "Tiền thừa: 0 đ", AutoSize = true });
        var note = new Label { Text = "Màn hình POS Buổi 4. API tra cứu barcode và checkout sẽ được kết nối khi hoàn thiện nghiệp vụ Buổi 5.", AutoSize = false, Width = 270, Height = 90, ForeColor = Color.DimGray, Margin = new Padding(0, 26, 0, 0) };
        payment.Controls.Add(note);
        layout.Controls.Add(payment, 1, 1);
        Controls.Add(layout);
    }
}

/// <summary>Product and stock CRUD screen backed by the Products and Categories tables.</summary>
public sealed class FormProductManagement : Form
{
    private readonly DataGridView _products = new();
    private readonly TextBox _searchBarcode = new();
    private readonly TextBox _barcode = new();
    private readonly TextBox _productName = new();
    private readonly TextBox _unit = new();
    private readonly NumericUpDown _costPrice = new();
    private readonly NumericUpDown _sellingPrice = new();
    private readonly NumericUpDown _stock = new();
    private readonly ComboBox _category = new();
    private readonly ComboBox _filterCategory = new();
    private readonly Label _selectedId = new();

    public FormProductManagement()
    {
        Text = "Quản lý sản phẩm";
        BackColor = Color.FromArgb(244, 245, 247);
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(14), BackColor = BackColor };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68)); root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));

        var listPanel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, BackColor = Color.White, Padding = new Padding(8) };
        listPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); listPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var search = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, FlowDirection = FlowDirection.LeftToRight };
        _searchBarcode.Width = 205; _searchBarcode.PlaceholderText = "Tìm theo mã vạch"; _searchBarcode.Margin = new Padding(3, 7, 5, 3);
        _filterCategory.Width = 190; _filterCategory.DropDownStyle = ComboBoxStyle.DropDownList; _filterCategory.Margin = new Padding(3, 6, 5, 3);
        var searchButton = new Button { Text = "Tìm kiếm", Width = 90, Height = 32, Margin = new Padding(3, 5, 3, 3) };
        var refreshButton = new Button { Text = "Tải lại", Width = 75, Height = 32, Margin = new Padding(3, 5, 3, 3) };
        search.Controls.Add(_searchBarcode); search.Controls.Add(_filterCategory); search.Controls.Add(searchButton); search.Controls.Add(refreshButton);
        listPanel.Controls.Add(search, 0, 0);

        _products.Dock = DockStyle.Fill; _products.ReadOnly = true; _products.AllowUserToAddRows = false;
        _products.AllowUserToDeleteRows = false; _products.AutoGenerateColumns = false;
        _products.SelectionMode = DataGridViewSelectionMode.FullRowSelect; _products.MultiSelect = false;
        _products.BackgroundColor = Color.White; _products.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _products.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã", FillWeight = 45 });
        _products.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Barcode", HeaderText = "Mã vạch", FillWeight = 105 });
        _products.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên sản phẩm", FillWeight = 150 });
        _products.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SellingPrice", HeaderText = "Giá bán", FillWeight = 85, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
        _products.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StockQuantity", HeaderText = "Tồn", FillWeight = 50 });
        _products.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CategoryName", HeaderText = "Nhóm hàng", FillWeight = 100 });
        _products.CellClick += ProductSelected;
        listPanel.Controls.Add(_products, 0, 1);
        root.Controls.Add(listPanel, 0, 0);

        var editor = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = Color.White, Padding = new Padding(16) };
        editor.Controls.Add(new Label { Text = "THÔNG TIN SẢN PHẨM", Font = new Font("Segoe UI", 12, FontStyle.Bold), AutoSize = true, Margin = new Padding(0, 0, 0, 8) });
        editor.Controls.Add(new Label { Text = "Mã sản phẩm: (chọn dòng để sửa)", AutoSize = true });
        _selectedId.Text = "Sản phẩm mới"; _selectedId.ForeColor = Color.FromArgb(41, 100, 180); _selectedId.AutoSize = true; editor.Controls.Add(_selectedId);
        AddProductField(editor, "Mã vạch", _barcode);
        AddProductField(editor, "Tên sản phẩm", _productName);
        ConfigureMoney(_costPrice); AddProductField(editor, "Giá nhập", _costPrice);
        ConfigureMoney(_sellingPrice); AddProductField(editor, "Giá bán", _sellingPrice);
        _stock.Minimum = 0; _stock.Maximum = 100000000; _stock.Width = 250; AddProductField(editor, "Tồn kho", _stock);
        AddProductField(editor, "Đơn vị tính", _unit);
        editor.Controls.Add(new Label { Text = "Nhóm hàng", AutoSize = true, Margin = new Padding(0, 7, 0, 3) });
        _category.Width = 250; _category.DropDownStyle = ComboBoxStyle.DropDownList; editor.Controls.Add(_category);
        var add = ProductButton("Thêm mới", Color.FromArgb(34, 150, 82)); add.Click += async (_, _) => await SaveProductAsync(false); editor.Controls.Add(add);
        var update = ProductButton("Cập nhật", Color.FromArgb(41, 100, 180)); update.Click += async (_, _) => await SaveProductAsync(true); editor.Controls.Add(update);
        var delete = ProductButton("Xóa sản phẩm", Color.FromArgb(210, 55, 70)); delete.Click += async (_, _) => await DeleteProductAsync(); editor.Controls.Add(delete);
        var clear = new Button { Text = "Làm mới ô nhập", Width = 250, Height = 36, Margin = new Padding(0, 4, 0, 3) }; clear.Click += (_, _) => ClearProductInputs(); editor.Controls.Add(clear);
        root.Controls.Add(editor, 1, 0);
        Controls.Add(root);
        searchButton.Click += async (_, _) => await LoadProductsAsync();
        refreshButton.Click += async (_, _) => { _searchBarcode.Clear(); if (_filterCategory.Items.Count > 0) _filterCategory.SelectedIndex = 0; await LoadProductsAsync(); };
        _searchBarcode.KeyDown += async (_, args) => { if (args.KeyCode == Keys.Enter) { args.SuppressKeyPress = true; await LoadProductsAsync(); } };
        Shown += async (_, _) => { await LoadCategoriesAsync(); await LoadProductsAsync(); };
    }

    private static Button ProductButton(string text, Color color) => new() { Text = text, Width = 250, Height = 36, BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Margin = new Padding(0, 4, 0, 3) };
    private static void ConfigureMoney(NumericUpDown input) { input.DecimalPlaces = 0; input.Maximum = 999999999; input.ThousandsSeparator = true; input.Width = 250; }
    private static void AddProductField(FlowLayoutPanel panel, string label, Control input)
    {
        panel.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(0, 6, 0, 2) });
        input.Width = 250; panel.Controls.Add(input);
    }

    private async Task LoadCategoriesAsync()
    {
        try
        {
            using var client = ApiClientService.CreateClient();
            var categories = await client.GetFromJsonAsync<List<ProductCategoryDto>>("categories") ?? new();
            var editorItems = categories.ToList();
            _category.DataSource = editorItems; _category.DisplayMember = nameof(ProductCategoryDto.CategoryName); _category.ValueMember = nameof(ProductCategoryDto.CategoryId);
            var filterItems = new List<ProductCategoryDto> { new() { CategoryId = 0, CategoryName = "Tất cả nhóm hàng" } };
            filterItems.AddRange(categories);
            _filterCategory.DataSource = filterItems; _filterCategory.DisplayMember = nameof(ProductCategoryDto.CategoryName); _filterCategory.ValueMember = nameof(ProductCategoryDto.CategoryId);
        }
        catch (Exception ex) { ShowProductError("Không tải được danh mục: " + ex.Message); }
    }

    private async Task LoadProductsAsync()
    {
        try
        {
            using var client = ApiClientService.CreateClient();
            var query = new List<string>();
            if (!string.IsNullOrWhiteSpace(_searchBarcode.Text)) query.Add("barcode=" + Uri.EscapeDataString(_searchBarcode.Text.Trim()));
            if (_filterCategory.SelectedValue is int categoryId && categoryId > 0) query.Add("categoryId=" + categoryId);
            var path = "products" + (query.Count > 0 ? "?" + string.Join("&", query) : string.Empty);
            _products.DataSource = await client.GetFromJsonAsync<List<ProductRow>>(path) ?? new();
        }
        catch (Exception ex) { ShowProductError("Không tải được sản phẩm từ cơ sở dữ liệu. Hãy kiểm tra API và SQL Server.\n" + ex.Message); }
    }

    private void ProductSelected(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || _products.Rows[e.RowIndex].DataBoundItem is not ProductRow item) return;
        _selectedId.Text = item.ProductId.ToString(); _barcode.Text = item.Barcode; _productName.Text = item.ProductName;
        _costPrice.Value = Math.Min(_costPrice.Maximum, item.CostPrice); _sellingPrice.Value = Math.Min(_sellingPrice.Maximum, item.SellingPrice);
        _stock.Value = Math.Min(_stock.Maximum, item.StockQuantity); _unit.Text = item.Unit;
        if (_category.Items.Count > 0) _category.SelectedValue = item.CategoryId;
    }

    private async Task SaveProductAsync(bool update)
    {
        if (string.IsNullOrWhiteSpace(_barcode.Text) || string.IsNullOrWhiteSpace(_productName.Text) || _category.SelectedValue is not int categoryId)
        { MessageBox.Show("Nhập mã vạch, tên sản phẩm và chọn nhóm hàng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (update && !int.TryParse(_selectedId.Text, out _))
        { MessageBox.Show("Hãy chọn sản phẩm trong danh sách cần cập nhật.", "Chưa chọn sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        var payload = new { Barcode = _barcode.Text.Trim(), ProductName = _productName.Text.Trim(), CostPrice = _costPrice.Value, SellingPrice = _sellingPrice.Value, StockQuantity = (int)_stock.Value, Unit = string.IsNullOrWhiteSpace(_unit.Text) ? "Cái" : _unit.Text.Trim(), CategoryId = categoryId };
        try
        {
            using var client = ApiClientService.CreateClient();
            var response = update
                ? await client.PutAsJsonAsync($"products/{_selectedId.Text}", payload)
                : await client.PostAsJsonAsync("products", payload);
            if (!response.IsSuccessStatusCode) { await ShowProductResponseErrorAsync(response, update ? "Cập nhật sản phẩm thất bại" : "Thêm sản phẩm thất bại"); return; }
            await LoadProductsAsync(); ClearProductInputs();
        }
        catch (Exception ex) { ShowProductError("Không kết nối được API: " + ex.Message); }
    }

    private async Task DeleteProductAsync()
    {
        if (!int.TryParse(_selectedId.Text, out int id)) { MessageBox.Show("Hãy chọn sản phẩm cần xóa."); return; }
        if (MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm ID {id}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            using var client = ApiClientService.CreateClient();
            var response = await client.DeleteAsync($"products/{id}");
            if (!response.IsSuccessStatusCode) { await ShowProductResponseErrorAsync(response, "Xóa sản phẩm thất bại"); return; }
            await LoadProductsAsync(); ClearProductInputs();
        }
        catch (Exception ex) { ShowProductError("Không kết nối được API: " + ex.Message); }
    }

    private void ClearProductInputs()
    {
        _selectedId.Text = "Sản phẩm mới"; _barcode.Clear(); _productName.Clear(); _unit.Text = "Cái";
        _costPrice.Value = 0; _sellingPrice.Value = 0; _stock.Value = 0;
        if (_products.CurrentRow is not null) _products.ClearSelection();
    }

    private static void ShowProductError(string message) => MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
    private static async Task ShowProductResponseErrorAsync(HttpResponseMessage response, string title)
    {
        var detail = await response.Content.ReadAsStringAsync();
        MessageBox.Show($"{title} (HTTP {(int)response.StatusCode}).\n{detail}", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    private sealed class ProductRow
    {
        public int ProductId { get; set; } public string Barcode { get; set; } = string.Empty; public string ProductName { get; set; } = string.Empty;
        public decimal CostPrice { get; set; } public decimal SellingPrice { get; set; } public int StockQuantity { get; set; }
        public string Unit { get; set; } = "Cái"; public int CategoryId { get; set; } public string CategoryName { get; set; } = string.Empty;
    }
    private sealed class ProductCategoryDto { public int CategoryId { get; set; } public string CategoryName { get; set; } = string.Empty; }
}

/// <summary>Account management surface; user administration API is not present yet.</summary>
public sealed class FormUserManagement : Form
{
    private readonly DataGridView _users = new();
    private readonly TextBox _username = new();
    private readonly TextBox _fullName = new();
    private readonly TextBox _password = new();
    private readonly ComboBox _role = new();
    private readonly Button _toggleLock = new();

    public FormUserManagement()
    {
        Text = "Quản trị tài khoản";
        BackColor = Color.FromArgb(244, 245, 247);
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(14), BackColor = BackColor };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68)); root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        var listPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 12, 0) };
        var refresh = new Button { Text = "Tải lại danh sách", Dock = DockStyle.Top, Height = 38 };
        refresh.Click += async (_, _) => await LoadUsersAsync();
        _users.Dock = DockStyle.Fill;
        _users.ReadOnly = true;
        _users.AllowUserToAddRows = false;
        _users.AllowUserToDeleteRows = false;
        _users.AutoGenerateColumns = false;
        _users.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _users.MultiSelect = false;
        _users.BackgroundColor = Color.White;
        _users.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Username", HeaderText = "Tên đăng nhập", Width = 130 });
        _users.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FullName", HeaderText = "Họ tên", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _users.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Role", HeaderText = "Vai trò", Width = 100 });
        _users.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "IsActive", HeaderText = "Hoạt động", Width = 85 });
        _users.SelectionChanged += (_, _) => UpdateLockButton();
        listPanel.Controls.Add(_users); listPanel.Controls.Add(refresh);
        root.Controls.Add(listPanel, 0, 0);

        var editor = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = Color.White, Padding = new Padding(16) };
        editor.Controls.Add(new Label { Text = "TẠO TÀI KHOẢN", Font = new Font("Segoe UI", 12, FontStyle.Bold), AutoSize = true, Margin = new Padding(0, 0, 0, 12) });
        AddField(editor, "Tên đăng nhập", _username);
        AddField(editor, "Họ tên nhân viên", _fullName);
        _password.UseSystemPasswordChar = true;
        AddField(editor, "Mật khẩu ban đầu", _password);
        editor.Controls.Add(new Label { Text = "Vai trò", AutoSize = true, Margin = new Padding(0, 10, 0, 3) });
        _role.Width = 250; _role.DropDownStyle = ComboBoxStyle.DropDownList;
        _role.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" }); _role.SelectedIndex = 1; editor.Controls.Add(_role);
        var create = new Button { Text = "Tạo tài khoản", Width = 250, Height = 38, BackColor = Color.FromArgb(41, 100, 180), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Margin = new Padding(0, 14, 0, 4) };
        create.Click += async (_, _) => await CreateUserAsync(); editor.Controls.Add(create);
        var reset = new Button { Text = "Đặt lại mật khẩu cho dòng đã chọn", Width = 250, Height = 42 };
        reset.Click += async (_, _) => await ResetPasswordAsync(); editor.Controls.Add(reset);
        _toggleLock.Text = "Khóa / Mở khóa tài khoản"; _toggleLock.Width = 250; _toggleLock.Height = 38;
        _toggleLock.Click += async (_, _) => await ToggleLockAsync(); editor.Controls.Add(_toggleLock);
        root.Controls.Add(editor, 1, 0);
        Controls.Add(root);
        Shown += async (_, _) => await LoadUsersAsync();
    }

    private static void AddField(FlowLayoutPanel panel, string label, TextBox input)
    {
        panel.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(0, 8, 0, 3) });
        input.Width = 250; panel.Controls.Add(input);
    }

    private async Task LoadUsersAsync()
    {
        try
        {
            using var client = ApiClientService.CreateClient();
            var users = await client.GetFromJsonAsync<List<UserRow>>("users");
            _users.DataSource = users;
            UpdateLockButton();
        }
        catch (Exception ex) { ShowError("Không tải được danh sách tài khoản từ cơ sở dữ liệu. Hãy kiểm tra API và SQL Server.\n" + ex.Message); }
    }

    private async Task CreateUserAsync()
    {
        if (string.IsNullOrWhiteSpace(_username.Text) || string.IsNullOrWhiteSpace(_fullName.Text) || string.IsNullOrWhiteSpace(_password.Text))
        { MessageBox.Show("Vui lòng nhập tên đăng nhập, họ tên và mật khẩu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        try
        {
            using var client = ApiClientService.CreateClient();
            var response = await client.PostAsJsonAsync("users", new { Username = _username.Text.Trim(), FullName = _fullName.Text.Trim(), Password = _password.Text, Role = _role.SelectedItem?.ToString() ?? "Cashier" });
            if (!response.IsSuccessStatusCode) { await ShowResponseErrorAsync(response, "Tạo tài khoản thất bại"); return; }
            _username.Clear(); _fullName.Clear(); _password.Clear();
            await LoadUsersAsync();
        }
        catch (Exception ex) { ShowError("Không kết nối được API: " + ex.Message); }
    }

    private async Task ResetPasswordAsync()
    {
        var selected = SelectedUser();
        if (selected is null) { MessageBox.Show("Hãy chọn tài khoản cần đặt lại mật khẩu."); return; }
        var password = PromptPassword();
        if (string.IsNullOrWhiteSpace(password)) return;
        try
        {
            using var client = ApiClientService.CreateClient();
            var response = await client.PutAsJsonAsync($"users/{selected.Id}/password", new { Password = password });
            if (!response.IsSuccessStatusCode) { await ShowResponseErrorAsync(response, "Đặt lại mật khẩu thất bại"); return; }
            MessageBox.Show($"Đã cập nhật mật khẩu cho {selected.Username}.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { ShowError("Không kết nối được API: " + ex.Message); }
    }

    private async Task ToggleLockAsync()
    {
        var selected = SelectedUser();
        if (selected is null) { MessageBox.Show("Hãy chọn tài khoản cần khóa hoặc mở khóa."); return; }
        try
        {
            using var client = ApiClientService.CreateClient();
            var response = await client.PutAsync($"users/{selected.Id}/lock", null);
            if (!response.IsSuccessStatusCode) { await ShowResponseErrorAsync(response, "Không đổi được trạng thái tài khoản"); return; }
            await LoadUsersAsync();
        }
        catch (Exception ex) { ShowError("Không kết nối được API: " + ex.Message); }
    }

    private UserRow? SelectedUser() => _users.CurrentRow?.DataBoundItem as UserRow;
    private void UpdateLockButton() => _toggleLock.Text = SelectedUser()?.IsActive == true ? "Khóa tài khoản đã chọn" : "Mở khóa tài khoản đã chọn";
    private static string? PromptPassword()
    {
        using var dialog = new Form { Text = "Đặt lại mật khẩu", Width = 360, Height = 150, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false };
        var box = new TextBox { Left = 16, Top = 16, Width = 310, UseSystemPasswordChar = true };
        var ok = new Button { Text = "Cập nhật", Left = 226, Top = 55, Width = 100, DialogResult = DialogResult.OK };
        dialog.Controls.Add(box); dialog.Controls.Add(ok); dialog.AcceptButton = ok;
        return dialog.ShowDialog() == DialogResult.OK ? box.Text : null;
    }
    private static void ShowError(string message) => MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
    private static async Task ShowResponseErrorAsync(HttpResponseMessage response, string title)
    {
        var detail = await response.Content.ReadAsStringAsync();
        MessageBox.Show($"{title} (HTTP {(int)response.StatusCode}).\n{detail}", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    private sealed class UserRow
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}

/// <summary>Quick report UI; report endpoint will be implemented with Buổi 5 data access.</summary>
public sealed class FormQuickReport : Form
{
    public FormQuickReport()
    {
        Text = "Báo cáo doanh thu";
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 3, RowCount = 3 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56)); root.RowStyles.Add(new RowStyle(SizeType.Absolute, 150)); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var date = new DateTimePicker { Dock = DockStyle.Left, Width = 220, Format = DateTimePickerFormat.Short };
        root.Controls.Add(date, 0, 0);
        root.Controls.Add(new Button { Text = "Xem báo cáo", AutoSize = true }, 1, 0);
        var cards = new[] { "Tổng số hóa đơn\n—", "Tổng doanh thu\n—", "Mặt hàng bán chạy nhất\n—" };
        for (int i = 0; i < cards.Length; i++) root.Controls.Add(new Label { Text = cards[i], Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.White, Font = new Font("Segoe UI", 13, FontStyle.Bold), Margin = new Padding(8) }, i, 1);
        root.Controls.Add(new Label { Text = "Report API chưa được triển khai; báo cáo sẽ đọc SQL/Stored Procedure ở Buổi 5.", AutoSize = true, ForeColor = Color.DimGray, Margin = new Padding(8, 18, 0, 0) }, 0, 2);
        root.SetColumnSpan(root.GetControlFromPosition(0, 2)!, 3);
        Controls.Add(root);
    }
}
