namespace Bai5_1;
public sealed class FormRegister : Form
{
    private readonly TextBox txtUsername = new() { Name = "txtUsername" };
    private readonly TextBox txtPassword = new() { Name = "txtPassword", UseSystemPasswordChar = true };
    private readonly TextBox txtConfirmPassword = new() { Name = "txtConfirmPassword", UseSystemPasswordChar = true };
    private readonly DateTimePicker dtpBirthDate = new() { Name = "dtpBirthDate", Format = DateTimePickerFormat.Short };
    private readonly RadioButton rdoMale = new() { Name = "rdoMale", Text = "Nam", Checked = true, AutoSize = true };
    private readonly RadioButton rdoFemale = new() { Name = "rdoFemale", Text = "Nữ", AutoSize = true };
    private readonly CheckBox chkTerms = new() { Name = "chkTerms", Text = "Tôi đồng ý điều khoản dịch vụ", AutoSize = true };
    private readonly ErrorProvider epCheck = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };

    public FormRegister()
    {
        Ui.Setup(this, "Bài 5.1 - Đăng ký tài khoản", 650, 515);
        epCheck.ContainerControl = this;
        dtpBirthDate.MaxDate = DateTime.Today;
        dtpBirthDate.Value = DateTime.Today;
        var personal = new GroupBox { Text = "Thông tin cá nhân", Dock = DockStyle.Fill };
        var fields = Ui.Fields(3);
        Ui.Row(fields, 0, "Tên đăng nhập", txtUsername);
        Ui.Row(fields, 1, "Mật khẩu", txtPassword);
        Ui.Row(fields, 2, "Xác nhận mật khẩu", txtConfirmPassword);
        personal.Controls.Add(fields);
        var extra = new GroupBox { Text = "Thông tin bổ sung", Dock = DockStyle.Fill };
        var more = Ui.Fields(3);
        var gender = new FlowLayoutPanel { WrapContents = false };
        gender.Controls.AddRange(new Control[] { rdoMale, rdoFemale });
        Ui.Row(more, 0, "Ngày sinh", dtpBirthDate);
        Ui.Row(more, 1, "Giới tính", gender);
        Ui.Row(more, 2, "Điều khoản", chkTerms);
        extra.Controls.Add(more);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var register = Ui.Button("btnRegister", "Đăng ký", Register);
        actions.Controls.Add(register);
        actions.Controls.Add(Ui.Button("btnClear", "Làm mới", (_, _) => ClearForm()));
        AcceptButton = register;
        var body = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, Padding = new Padding(20, 10, 20, 10) };
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        body.Controls.Add(personal, 0, 0); body.Controls.Add(extra, 0, 1); body.Controls.Add(actions, 0, 2);
        Controls.Add(body); Controls.Add(Ui.Header("ĐĂNG KÝ TÀI KHOẢN"));
    }
    private void Register(object? sender, EventArgs e)
    {
        epCheck.Clear();
        bool valid = true;
        void Check(bool condition, Control control, string message)
        {
            if (!condition) { epCheck.SetError(control, message); valid = false; }
        }
        Check(!string.IsNullOrWhiteSpace(txtUsername.Text), txtUsername, "Tên đăng nhập không được trống.");
        Check(!string.IsNullOrWhiteSpace(txtPassword.Text), txtPassword, "Mật khẩu không được trống.");
        Check(!string.IsNullOrWhiteSpace(txtConfirmPassword.Text) && txtConfirmPassword.Text == txtPassword.Text,
            txtConfirmPassword, "Mật khẩu xác nhận phải khớp.");
        DateTime birth = dtpBirthDate.Value.Date;
        DateTime today = DateTime.Today;
        int age = today.Year - birth.Year;
        if (birth.AddYears(age) > today) age--;
        Check(age >= 18, dtpBirthDate, "Bạn phải đủ 18 tuổi.");
        Check(chkTerms.Checked, chkTerms, "Bạn phải đồng ý điều khoản dịch vụ.");
        if (valid) MessageBox.Show(this, "Đăng ký tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
    private void ClearForm()
    {
        epCheck.Clear(); txtUsername.Clear(); txtPassword.Clear(); txtConfirmPassword.Clear();
        dtpBirthDate.Value = DateTime.Today; rdoMale.Checked = true; chkTerms.Checked = false; txtUsername.Focus();
    }
    protected override void Dispose(bool disposing)
    { if (disposing) epCheck.Dispose(); base.Dispose(disposing); }
}
