using System.Globalization;
using System.Text;
using QLSVNhom.Core.Data.Staff;
using QLSVNhom.Core.Security;

namespace QLSVNhom.Client;

public sealed class DangKyNhanVienForm : Form
{
    private readonly AppRuntime _runtime;

    private readonly TextBox _txtMaNv = new() { Width = 300 };
    private readonly TextBox _txtHoTen = new() { Width = 300 };
    private readonly TextBox _txtEmail = new() { Width = 300 };
    private readonly TextBox _txtTenDn = new() { Width = 300 };
    private readonly TextBox _txtMatKhau = new() { Width = 300, PasswordChar = '*' };
    private readonly TextBox _txtXacNhanMk = new() { Width = 300, PasswordChar = '*' };
    private readonly TextBox _txtLuong = new() { Width = 300 };
    private readonly TextBox _txtPubKey = new() { Width = 560, Height = 80, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
    private readonly TextBox _txtPrivateKey = new() { Width = 560, Height = 100, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
    private readonly Label _lblStatus = new() { AutoSize = true, ForeColor = Color.DarkRed };

    private readonly Button _btnTaoKhoa = new() { Text = "Tao cap khoa", Width = 130 };
    private readonly Button _btnLuuPrivateKey = new() { Text = "Luu Private Key", Width = 130, Enabled = false };
    private readonly Button _btnTaoTaiKhoan = new() { Text = "Tao tai khoan", Width = 130 };

    private RsaKeyPair? _keyPair;
    private bool _privateKeySaved;

    public DangKyNhanVienForm(AppRuntime runtime)
    {
        _runtime = runtime;

        Text = "Dang ky nhan vien";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 840;
        Height = 640;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 13,
            Padding = new Padding(12)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddField(layout, "MANV", _txtMaNv);
        AddField(layout, "HOTEN", _txtHoTen);
        AddField(layout, "EMAIL", _txtEmail);
        AddField(layout, "TENDN", _txtTenDn);
        AddField(layout, "MATKHAU", _txtMatKhau);
        AddField(layout, "Xac nhan MK", _txtXacNhanMk);
        AddField(layout, "LUONG (plain)", _txtLuong);
        AddField(layout, "PUBKEY", _txtPubKey);
        AddField(layout, "Private Key PEM", _txtPrivateKey);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        actions.Controls.AddRange([_btnTaoKhoa, _btnLuuPrivateKey, _btnTaoTaiKhoan]);
        layout.Controls.Add(actions, 1, layout.RowCount);
        layout.RowCount += 1;

        var warning = new Label
        {
            Text = "Canh bao: mat private key se khong giai ma du lieu cu duoc.",
            ForeColor = Color.DarkRed,
            AutoSize = true
        };
        layout.Controls.Add(warning, 1, layout.RowCount);
        layout.RowCount += 1;

        layout.Controls.Add(_lblStatus, 1, layout.RowCount);

        _btnTaoKhoa.Click += (_, _) => TaoCapKhoa();
        _btnLuuPrivateKey.Click += OnLuuPrivateKeyClick;
        _btnTaoTaiKhoan.Click += async (_, _) => await OnTaoTaiKhoanClickAsync();

        Controls.Add(layout);
    }

    private static void AddField(TableLayoutPanel panel, string label, Control control)
    {
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(3, 8, 3, 3) }, 0, panel.RowCount);
        control.Dock = DockStyle.Top;
        panel.Controls.Add(control, 1, panel.RowCount);
        panel.RowCount += 1;
    }

    private void TaoCapKhoa()
    {
        _keyPair = _runtime.Rsa.GenerateKeyPair(512);
        _txtPubKey.Text = _keyPair.PublicKeyPem;
        _txtPrivateKey.Text = _keyPair.PrivateKeyPem;
        _privateKeySaved = false;
        _btnLuuPrivateKey.Enabled = true;
        _lblStatus.ForeColor = Color.DarkGreen;
        _lblStatus.Text = "Da tao cap khoa RSA. Hay luu private key truoc khi tao tai khoan.";
    }

    private void OnLuuPrivateKeyClick(object? sender, EventArgs e)
    {
        if (_keyPair is null)
        {
            _lblStatus.ForeColor = Color.DarkRed;
            _lblStatus.Text = "Ban chua tao cap khoa.";
            return;
        }

        var suggestedName = string.IsNullOrWhiteSpace(_txtMaNv.Text) ? "private_key.pem" : $"{_txtMaNv.Text.Trim()}_private.pem";
        using var saveDialog = new SaveFileDialog
        {
            Filter = "PEM files (*.pem)|*.pem|Text files (*.txt)|*.txt|All files (*.*)|*.*",
            FileName = suggestedName,
            Title = "Luu private key"
        };

        if (saveDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        File.WriteAllText(saveDialog.FileName, _keyPair.PrivateKeyPem);
        _privateKeySaved = true;
        _lblStatus.ForeColor = Color.DarkGreen;
        _lblStatus.Text = $"Da luu private key tai: {saveDialog.FileName}";
    }

    private async Task OnTaoTaiKhoanClickAsync()
    {
        _btnTaoTaiKhoan.Enabled = false;
        try
        {
            ValidateInput();

            var normalizedSalary = decimal.Parse(_txtLuong.Text.Trim(), CultureInfo.InvariantCulture)
                .ToString(CultureInfo.InvariantCulture);

            var dto = new NhanVienDto(
                MaNhanVien: _txtMaNv.Text.Trim(),
                HoTen: _txtHoTen.Text.Trim(),
                Email: _txtEmail.Text.Trim(),
                LuongEncrypted: _runtime.Rsa.Encrypt(Encoding.UTF8.GetBytes(normalizedSalary), _keyPair!.PublicKeyPem),
                TenDangNhap: _txtTenDn.Text.Trim(),
                MatKhauSha1: Sha1Hasher.ComputeHash(_txtMatKhau.Text),
                PublicKey: _keyPair.PublicKeyPem);

            await _runtime.StaffRepository.InsertNhanVienAsync(dto);

            _lblStatus.ForeColor = Color.DarkGreen;
            _lblStatus.Text = "Tao tai khoan thanh cong. Hay dang nhap bang MANV/MATKHAU va private key da luu.";
            MessageBox.Show(this, "Dang ky thanh cong.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            _lblStatus.ForeColor = Color.DarkRed;
            _lblStatus.Text = ex.Message;
        }
        finally
        {
            _btnTaoTaiKhoan.Enabled = true;
        }
    }

    private void ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(_txtMaNv.Text) ||
            string.IsNullOrWhiteSpace(_txtHoTen.Text) ||
            string.IsNullOrWhiteSpace(_txtEmail.Text) ||
            string.IsNullOrWhiteSpace(_txtTenDn.Text) ||
            string.IsNullOrWhiteSpace(_txtMatKhau.Text) ||
            string.IsNullOrWhiteSpace(_txtXacNhanMk.Text) ||
            string.IsNullOrWhiteSpace(_txtLuong.Text))
        {
            throw new InvalidOperationException("Vui long nhap day du thong tin dang ky.");
        }

        if (!string.Equals(_txtMatKhau.Text, _txtXacNhanMk.Text, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Xac nhan MATKHAU khong khop.");
        }

        if (!decimal.TryParse(_txtLuong.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out _))
        {
            throw new InvalidOperationException("LUONG phai la so (dung dau cham cho phan thap phan). ");
        }

        if (_keyPair is null)
        {
            throw new InvalidOperationException("Vui long tao cap khoa RSA truoc.");
        }

        if (!_privateKeySaved)
        {
            throw new InvalidOperationException("Ban phai luu private key truoc khi tao tai khoan.");
        }
    }
}
