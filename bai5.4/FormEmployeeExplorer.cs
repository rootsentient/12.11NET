namespace Bai5_4;
public sealed class FormEmployeeExplorer : Form
{
    private readonly TreeView tvDepartments = new() { Name = "tvDepartments", Dock = DockStyle.Fill, HideSelection = false };
    private readonly ListView lsvEmployees = new() { Name = "lsvEmployees", Dock = DockStyle.Fill, FullRowSelect = true, GridLines = true, View = View.Details, HideSelection = false };
    private readonly ComboBox cboView = new() { Name = "cboView", DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
    private readonly Label lblCount = new() { AutoSize = true, Padding = new Padding(10, 7, 0, 0) };
    private readonly ImageList smallIcons = new() { ImageSize = new Size(20, 20), ColorDepth = ColorDepth.Depth32Bit };
    private readonly ImageList largeIcons = new() { ImageSize = new Size(48, 48), ColorDepth = ColorDepth.Depth32Bit };
    private readonly List<Employee> employees = new()
    {
        new("NV01", "Nguyễn Văn An", "Trưởng nhóm", new DateTime(2022, 3, 1), "IT_DEV"),
        new("NV02", "Trần Thị Bình", "Lập trình viên", new DateTime(2023, 7, 12), "IT_DEV"),
        new("NV03", "Lê Minh Đức", "Kiểm thử viên", new DateTime(2024, 1, 15), "IT_QA"),
        new("NV04", "Phạm Thu Hà", "Trưởng nhóm", new DateTime(2021, 8, 4), "HR_REC"),
        new("NV05", "Vũ Hoàng Nam", "Chuyên viên tuyển dụng", new DateTime(2024, 6, 3), "HR_REC"),
        new("NV06", "Đỗ Thị Lan", "Chuyên viên nhân sự", new DateTime(2023, 9, 20), "HR_ADMIN"),
        new("NV07", "Bùi Quang Huy", "Nhân viên kinh doanh", new DateTime(2025, 2, 10), "SALE_B2B"),
        new("NV08", "Hoàng Mai Anh", "Tư vấn viên", new DateTime(2025, 4, 7), "SALE_B2C")
    };
    public FormEmployeeExplorer()
    {
        Ui.Setup(this, "Bài 5.4 - Quản lý phòng ban và nhân viên", 1050, 630);
        CreateIcons(smallIcons); CreateIcons(largeIcons);
        tvDepartments.ImageList = smallIcons;
        lsvEmployees.SmallImageList = smallIcons; lsvEmployees.LargeImageList = largeIcons;
        lsvEmployees.Columns.Add("Mã NV", 85); lsvEmployees.Columns.Add("Họ tên", 190);
        lsvEmployees.Columns.Add("Chức vụ", 200); lsvEmployees.Columns.Add("Ngày vào làm", 130);
        lsvEmployees.TileSize = new Size(290, 80);
        var split = new SplitContainer { Dock = DockStyle.Fill, Size = new Size(1000, 480), SplitterDistance = 275, Panel1MinSize = 180, Panel2MinSize = 400 };
        var left = new GroupBox { Text = "Cơ cấu tổ chức", Dock = DockStyle.Fill, Padding = new Padding(10) };
        var right = new GroupBox { Text = "Danh sách nhân viên", Dock = DockStyle.Fill, Padding = new Padding(10) };
        left.Controls.Add(tvDepartments); right.Controls.Add(lsvEmployees);
        split.Panel1.Controls.Add(left); split.Panel2.Controls.Add(right);
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(10, 6, 0, 0) };
        bar.Controls.Add(new Label { Text = "Chế độ xem:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) });
        bar.Controls.Add(cboView); bar.Controls.Add(lblCount);
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        body.Controls.Add(split); body.Controls.Add(bar);
        Controls.Add(body); Controls.Add(Ui.Header("QUẢN LÝ PHÒNG BAN VÀ NHÂN VIÊN"));
        tvDepartments.AfterSelect += (_, e) => LoadEmployees(e.Node);
        cboView.Items.AddRange(new object[] { "Details", "SmallIcon", "LargeIcon", "Tile", "List" });
        cboView.SelectedIndexChanged += (_, _) => { if (Enum.TryParse<View>(cboView.Text, out var view)) lsvEmployees.View = view; };
        cboView.SelectedIndex = 0;
        BuildTree();
    }
    private static void CreateIcons(ImageList list)
    {
        // Tạo icon ngay trong code, không phụ thuộc file ảnh bên ngoài.
        foreach (var (key, symbol, color) in new[] {
            ("company", "C", Color.FromArgb(32, 78, 142)), ("department", "P", Color.FromArgb(208, 143, 28)),
            ("group", "N", Color.FromArgb(35, 140, 104)), ("employee", "NV", Color.FromArgb(80, 105, 171)) })
        {
            var bmp = new Bitmap(list.ImageSize.Width, list.ImageSize.Height);
            using var g = Graphics.FromImage(bmp);
            g.Clear(Color.Transparent); g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(color);
            g.FillEllipse(brush, 1, 1, bmp.Width - 2, bmp.Height - 2);
            using var font = new Font("Segoe UI", bmp.Width * 0.29f, FontStyle.Bold, GraphicsUnit.Pixel);
            using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(symbol, font, Brushes.White, new RectangleF(0, 0, bmp.Width, bmp.Height), format);
            list.Images.Add(key, bmp);
            // ImageList giữ ảnh; bitmap được quản lý cùng ImageList trong suốt vòng đời Form.
        }
    }
    private static TreeNode Node(string name, string icon, string? group = null) => new(name) { ImageKey = icon, SelectedImageKey = icon, Tag = group };
    private void BuildTree()
    {
        var company = Node("Công ty ABC", "company");
        var it = Node("Phòng Công nghệ", "department");
        it.Nodes.Add(Node("Nhóm phát triển", "group", "IT_DEV")); it.Nodes.Add(Node("Nhóm kiểm thử", "group", "IT_QA"));
        var hr = Node("Phòng Nhân sự", "department");
        hr.Nodes.Add(Node("Nhóm tuyển dụng", "group", "HR_REC")); hr.Nodes.Add(Node("Nhóm hành chính", "group", "HR_ADMIN"));
        var sale = Node("Phòng Kinh doanh", "department");
        sale.Nodes.Add(Node("Nhóm khách doanh nghiệp", "group", "SALE_B2B")); sale.Nodes.Add(Node("Nhóm khách cá nhân", "group", "SALE_B2C"));
        company.Nodes.AddRange(new[] { it, hr, sale }); tvDepartments.Nodes.Add(company);
        tvDepartments.ExpandAll(); tvDepartments.SelectedNode = company;
        LoadEmployees(company);
    }
    private static IEnumerable<string> GroupKeys(TreeNode node)
    {
        if (node.Tag is string key) yield return key;
        foreach (TreeNode child in node.Nodes)
            foreach (string childKey in GroupKeys(child)) yield return childKey;
    }
    private void LoadEmployees(TreeNode? node)
    {
        if (node == null) return;
        var groups = GroupKeys(node).ToHashSet();
        lsvEmployees.BeginUpdate();
        try
        {
            lsvEmployees.Items.Clear();
            foreach (var emp in employees.Where(x => groups.Contains(x.Group)))
            {
                var item = new ListViewItem(emp.EmployeeId, "employee") { Tag = emp };
                item.SubItems.Add(emp.FullName); item.SubItems.Add(emp.Position); item.SubItems.Add(emp.StartDate.ToString("dd/MM/yyyy"));
                lsvEmployees.Items.Add(item);
            }
            lblCount.Text = $"{node.Text} | {lsvEmployees.Items.Count} nhân viên";
        }
        finally { lsvEmployees.EndUpdate(); }
    }
    protected override void Dispose(bool disposing)
    { if (disposing) { smallIcons.Dispose(); largeIcons.Dispose(); } base.Dispose(disposing); }
}
