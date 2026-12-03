namespace Bai5_3;
public sealed class FormProductManager : Form
{
    private readonly List<Product> products = new();
    private readonly BindingSource source = new();
    private Product? selected;
    private bool refreshing;
    private readonly TextBox txtProductId = new() { Name = "txtProductId" };
    private readonly TextBox txtProductName = new() { Name = "txtProductName" };
    private readonly TextBox txtUnitPrice = new() { Name = "txtUnitPrice" };
    private readonly NumericUpDown numQuantity = new() { Name = "numQuantity", Maximum = 1000000 };
    private readonly ComboBox cboCategory = new() { Name = "cboCategory", DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox txtSearch = new() { Name = "txtSearch", PlaceholderText = "Nhập tên sản phẩm", Width = 220 };
    private readonly DataGridView dgvProducts = new() { Name = "dgvProducts", Dock = DockStyle.Fill,
        AutoGenerateColumns = false, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = Color.White, RowHeadersVisible = false };
    public FormProductManager()
    {
        Ui.Setup(this, "Bài 5.3 - Quản lý sản phẩm", 1040, 680);
        cboCategory.Items.AddRange(new object[] { "Điện thoại", "Máy tính", "Phụ kiện", "Gia dụng", "Khác" });
        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(15) };
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 275));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 102));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var input = new GroupBox { Text = "Thông tin sản phẩm", Dock = DockStyle.Fill };
        var fields = Ui.Fields(5);
        Ui.Row(fields, 0, "Mã SP", txtProductId); Ui.Row(fields, 1, "Tên SP", txtProductName);
        Ui.Row(fields, 2, "Đơn giá", txtUnitPrice); Ui.Row(fields, 3, "Số lượng", numQuantity); Ui.Row(fields, 4, "Danh mục", cboCategory);
        input.Controls.Add(fields);
        var actions = new GroupBox { Text = "Chức năng", Dock = DockStyle.Fill };
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8) };
        flow.Controls.Add(Ui.Button("btnAdd", "Thêm", (_, _) => AddProduct()));
        flow.Controls.Add(Ui.Button("btnUpdate", "Sửa", (_, _) => UpdateProduct()));
        flow.Controls.Add(Ui.Button("btnDelete", "Xóa", (_, _) => DeleteProduct()));
        flow.Controls.Add(Ui.Button("btnClear", "Làm mới", (_, _) => { txtSearch.Clear(); RefreshGrid(); ClearInput(); }));
        flow.Controls.Add(txtSearch); flow.Controls.Add(Ui.Button("btnSearch", "Tìm kiếm", (_, _) => RefreshGrid()));
        actions.Controls.Add(flow);
        AddColumn("ProductId", "Mã SP", 18); AddColumn("ProductName", "Tên sản phẩm", 32);
        AddColumn("UnitPrice", "Đơn giá (đ)", 20, "N0"); AddColumn("Quantity", "Số lượng", 12); AddColumn("Category", "Danh mục", 18);
        dgvProducts.EnableHeadersVisualStyles = false;
        dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Ui.Blue;
        dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvProducts.RowTemplate.Height = 30;
        dgvProducts.DataSource = source;
        dgvProducts.SelectionChanged += (_, _) => ReadSelection();
        body.Controls.Add(input, 0, 0); body.Controls.Add(actions, 0, 1); body.Controls.Add(dgvProducts, 0, 2);
        Controls.Add(body); Controls.Add(Ui.Header("QUẢN LÝ DANH SÁCH SẢN PHẨM"));
        products.AddRange(new[] {
            new Product { ProductId = "SP01", ProductName = "Điện thoại A", UnitPrice = 5000000, Quantity = 12, Category = "Điện thoại" },
            new Product { ProductId = "SP02", ProductName = "Laptop B", UnitPrice = 12000000, Quantity = 5, Category = "Máy tính" },
            new Product { ProductId = "SP03", ProductName = "Chuột không dây", UnitPrice = 250000, Quantity = 20, Category = "Phụ kiện" }
        });
        RefreshGrid();
    }
    private void AddColumn(string property, string header, float weight, string? format = null)
    {
        var c = new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = header, FillWeight = weight, SortMode = DataGridViewColumnSortMode.NotSortable };
        if (format != null) { c.DefaultCellStyle.Format = format; c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; }
        dgvProducts.Columns.Add(c);
    }
    private void RefreshGrid(Product? focus = null)
    {
        refreshing = true;
        try
        {
            string keyword = txtSearch.Text.Trim();
            // BindingSource dùng List<Product>; lọc chỉ tạo danh sách tham chiếu tới các đối tượng gốc.
            source.DataSource = keyword.Length == 0 ? products : products.Where(p => p.ProductName.Contains(keyword, StringComparison.CurrentCultureIgnoreCase)).ToList();
            source.ResetBindings(false);
            dgvProducts.ClearSelection(); dgvProducts.CurrentCell = null;
            if (focus != null)
                foreach (DataGridViewRow row in dgvProducts.Rows)
                    if (ReferenceEquals(row.DataBoundItem, focus)) { dgvProducts.CurrentCell = row.Cells[0]; row.Selected = true; break; }
        }
        finally { refreshing = false; }
        ReadSelection();
    }
    private void ReadSelection()
    {
        if (refreshing) return;
        selected = dgvProducts.SelectedRows.Count > 0 ? dgvProducts.SelectedRows[0].DataBoundItem as Product : null;
        if (selected == null) { ClearInput(); return; }
        txtProductId.Text = selected.ProductId; txtProductName.Text = selected.ProductName;
        txtUnitPrice.Text = selected.UnitPrice.ToString(); numQuantity.Value = selected.Quantity; cboCategory.SelectedItem = selected.Category;
    }
    private bool TryRead(Product? editing, out Product p)
    {
        p = new Product();
        string id = txtProductId.Text.Trim(), name = txtProductName.Text.Trim();
        if (id.Length == 0 || name.Length == 0 || cboCategory.SelectedIndex < 0)
        { Warn("Vui lòng nhập mã, tên và chọn danh mục."); return false; }
        if (products.Any(x => !ReferenceEquals(x, editing) && x.ProductId.Equals(id, StringComparison.OrdinalIgnoreCase)))
        { Warn("Mã sản phẩm đã tồn tại."); return false; }
        if (!decimal.TryParse(txtUnitPrice.Text, out decimal price) || price < 0)
        { Warn("Đơn giá phải là số không âm."); return false; }
        p = new Product { ProductId = id, ProductName = name, UnitPrice = price, Quantity = (int)numQuantity.Value, Category = cboCategory.Text };
        return true;
    }
    private void AddProduct()
    {
        if (!TryRead(null, out Product p)) return;
        products.Add(p); txtSearch.Clear(); RefreshGrid(p);
    }
    private void UpdateProduct()
    {
        if (selected == null) { Warn("Hãy chọn sản phẩm cần sửa."); return; }
        if (!TryRead(selected, out Product p)) return;
        Product target = selected;
        target.ProductId = p.ProductId; target.ProductName = p.ProductName; target.UnitPrice = p.UnitPrice;
        target.Quantity = p.Quantity; target.Category = p.Category;
        txtSearch.Clear(); RefreshGrid(target);
    }
    private void DeleteProduct()
    {
        if (selected == null) { Warn("Hãy chọn sản phẩm cần xóa."); return; }
        if (MessageBox.Show(this, $"Xóa {selected.ProductName}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        products.Remove(selected); RefreshGrid();
    }
    private void ClearInput()
    {
        selected = null; txtProductId.Clear(); txtProductName.Clear(); txtUnitPrice.Clear(); numQuantity.Value = 0; cboCategory.SelectedIndex = -1;
    }
    private void Warn(string message) => MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    protected override void Dispose(bool disposing)
    { if (disposing) source.Dispose(); base.Dispose(disposing); }
}
