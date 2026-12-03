namespace Bai5_2;
public sealed class FormServiceBilling : Form
{
    private readonly ComboBox cboCategory = new() { Name = "cboCategory", DropDownStyle = ComboBoxStyle.DropDownList, Width = 270 };
    private readonly ListBox lstAvailableServices = new() { Name = "lstAvailableServices", Dock = DockStyle.Fill, SelectionMode = SelectionMode.MultiExtended };
    private readonly ListBox lstSelectedServices = new() { Name = "lstSelectedServices", Dock = DockStyle.Fill, SelectionMode = SelectionMode.MultiExtended };
    private readonly NumericUpDown numDiscount = new() { Name = "numDiscount", Maximum = 100, DecimalPlaces = 2, Increment = 1 };
    private readonly TextBox txtDiscountCode = new() { Name = "txtDiscountCode", Width = 130, PlaceholderText = "VD: GIAM10" };
    private readonly Label lblSubtotal = new() { Name = "lblSubtotal", TextAlign = ContentAlignment.MiddleLeft };
    private readonly Label lblTotal = new() { Name = "lblTotal", TextAlign = ContentAlignment.MiddleLeft, ForeColor = Ui.Blue, Font = new Font("Segoe UI", 13F, FontStyle.Bold) };
    // Dữ liệu và giá minh họa, không phải bảng giá y tế thực tế.
    private readonly List<Service> services = new()
    {
        new("KB01", "Khám tổng quát", "Khám bệnh", 150000), new("KB02", "Khám chuyên khoa", "Khám bệnh", 250000),
        new("XN01", "Xét nghiệm máu", "Xét nghiệm", 180000), new("XN02", "Xét nghiệm nước tiểu", "Xét nghiệm", 100000),
        new("XQ01", "X-Quang ngực", "Chụp X-Quang", 200000), new("XQ02", "X-Quang tay", "Chụp X-Quang", 180000),
        new("VX01", "Vắc-xin cúm", "Vắc-xin", 350000), new("VX02", "Vắc-xin viêm gan B", "Vắc-xin", 300000)
    };
    private readonly Dictionary<string, decimal> codes = new(StringComparer.OrdinalIgnoreCase) { ["GIAM10"] = 10, ["GIAM20"] = 20 };
    public FormServiceBilling()
    {
        Ui.Setup(this, "Bài 5.2 - Tính tiền dịch vụ", 1000, 670);
        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(15) };
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 242));
        var filter = new FlowLayoutPanel { Dock = DockStyle.Fill };
        filter.Controls.Add(new Label { Text = "Loại dịch vụ:", AutoSize = true, Padding = new Padding(0, 7, 5, 0) });
        filter.Controls.Add(cboCategory);
        var lists = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        lists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        lists.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112));
        lists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        var left = new GroupBox { Text = "Dịch vụ có sẵn", Dock = DockStyle.Fill, Padding = new Padding(10) };
        var right = new GroupBox { Text = "Dịch vụ đã chọn", Dock = DockStyle.Fill, Padding = new Padding(10) };
        left.Controls.Add(lstAvailableServices); right.Controls.Add(lstSelectedServices);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(0, 35, 0, 0) };
        buttons.Controls.Add(Ui.Button("btnSelect", ">", (_, _) => SelectServices()));
        buttons.Controls.Add(Ui.Button("btnRemove", "<", (_, _) => RemoveServices()));
        buttons.Controls.Add(Ui.Button("btnClearAll", "<<", (_, _) => { lstSelectedServices.Items.Clear(); LoadCategory(); Calculate(); }));
        lists.Controls.Add(left, 0, 0); lists.Controls.Add(buttons, 1, 0); lists.Controls.Add(right, 2, 0);
        var billing = new GroupBox { Text = "Tính tiền", Dock = DockStyle.Fill };
        var fields = Ui.Fields(4);
        fields.RowStyles[0].Height = 54;
        var promo = new FlowLayoutPanel { WrapContents = false };
        promo.Controls.Add(txtDiscountCode);
        var apply = Ui.Button("btnApplyCode", "Áp dụng", (_, _) => ApplyCode());
        apply.MinimumSize = new Size(96, 28); apply.Margin = new Padding(5, 0, 0, 0);
        promo.Controls.Add(apply);
        Ui.Row(fields, 0, "Mã giảm giá", promo);
        Ui.Row(fields, 1, "Tổng chưa giảm", lblSubtotal);
        Ui.Row(fields, 2, "Chiết khấu (%)", numDiscount);
        Ui.Row(fields, 3, "Thành tiền", lblTotal);
        billing.Controls.Add(fields);
        body.Controls.Add(filter, 0, 0); body.Controls.Add(lists, 0, 1); body.Controls.Add(billing, 0, 2);
        Controls.Add(body); Controls.Add(Ui.Header("BẢNG TÍNH TIỀN DỊCH VỤ"));
        cboCategory.SelectedIndexChanged += (_, _) => LoadCategory();
        lstAvailableServices.DoubleClick += (_, _) => SelectServices();
        lstSelectedServices.DoubleClick += (_, _) => RemoveServices();
        numDiscount.ValueChanged += (_, _) => Calculate();
        cboCategory.Items.AddRange(new object[] { "Khám bệnh", "Xét nghiệm", "Chụp X-Quang", "Vắc-xin" });
        cboCategory.SelectedIndex = 0;
        Calculate();
    }
    private void LoadCategory()
    {
        lstAvailableServices.Items.Clear();
        foreach (var s in services.Where(s => s.Category == cboCategory.Text && !lstSelectedServices.Items.Contains(s)))
            lstAvailableServices.Items.Add(s);
    }
    private void SelectServices()
    {
        foreach (var s in lstAvailableServices.SelectedItems.Cast<Service>().ToArray())
            if (!lstSelectedServices.Items.Contains(s)) lstSelectedServices.Items.Add(s);
        LoadCategory(); Calculate();
    }
    private void RemoveServices()
    {
        foreach (var s in lstSelectedServices.SelectedItems.Cast<Service>().ToArray()) lstSelectedServices.Items.Remove(s);
        LoadCategory(); Calculate();
    }
    private void Calculate()
    {
        decimal subtotal = lstSelectedServices.Items.Cast<Service>().Sum(s => s.Price);
        lblSubtotal.Text = $"{subtotal:N0} đ";
        lblTotal.Text = $"{subtotal * (1 - numDiscount.Value / 100):N0} đ";
    }
    private void ApplyCode()
    {
        if (codes.TryGetValue(txtDiscountCode.Text.Trim(), out decimal rate)) numDiscount.Value = rate;
        else MessageBox.Show(this, "Mã không hợp lệ. Dùng GIAM10 hoặc GIAM20 để thử.", "Chiết khấu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
