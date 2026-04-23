using QLSVNhom.Core.Data.Auth;
using QLSVNhom.Core.Security;

namespace QLSVNhom.Client;

public sealed class LoginForm : Form
{
    private readonly AppRuntime _runtime;
    private readonly TextBox _txtMaNhanVien = new() { Width = 280 };
    private readonly TextBox _txtMatKhau = new() { Width = 280, PasswordChar = '*' };
    private readonly TextBox _txtPrivateKey = new() { Width = 520, Height = 120, Multiline = true, ScrollBars = ScrollBars.Vertical };
    private readonly Button _btnChonPrivateKey = new() { Text = "Chon file private key", Width = 180 };
    private readonly Button _btnDangNhap = new() { Text = "Dang nhap", Width = 120 };
    private readonly Label _lblStatus = new() { AutoSize = true, ForeColor = Color.DarkRed };

    public LoginForm(AppRuntime runtime)
    {
        _runtime = runtime;

        Text = "Dang nhap he thong";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 640;
        Height = 380;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 7,
            Padding = new Padding(12)
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        layout.Controls.Add(new Label { Text = "MANV", AutoSize = true }, 0, 0);
        layout.Controls.Add(_txtMaNhanVien, 1, 0);

        layout.Controls.Add(new Label { Text = "MATKHAU", AutoSize = true }, 0, 1);
        layout.Controls.Add(_txtMatKhau, 1, 1);

        layout.Controls.Add(new Label { Text = "Private Key PEM", AutoSize = true }, 0, 2);
        layout.Controls.Add(_txtPrivateKey, 1, 2);

        _btnChonPrivateKey.Click += OnChonPrivateKeyClick;
        layout.Controls.Add(_btnChonPrivateKey, 1, 3);

        var note = new Label
        {
            Text = "Yeu cau bai tap: can private key de giai ma diem o client.",
            AutoSize = true,
            ForeColor = Color.DimGray
        };
        layout.Controls.Add(note, 1, 4);

        _btnDangNhap.Click += OnDangNhapClickAsync;
        layout.Controls.Add(_btnDangNhap, 1, 5);
        layout.Controls.Add(_lblStatus, 1, 6);

        Controls.Add(layout);
    }

    public AppSession? Session { get; private set; }

    private void OnChonPrivateKeyClick(object? sender, EventArgs e)
    {
        using var openFileDialog = new OpenFileDialog
        {
            Filter = "PEM files (*.pem)|*.pem|Text files (*.txt)|*.txt|All files (*.*)|*.*",
            Title = "Chon private key"
        };

        if (openFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _txtPrivateKey.Text = File.ReadAllText(openFileDialog.FileName);
    }

    private async void OnDangNhapClickAsync(object? sender, EventArgs e)
    {
        _btnDangNhap.Enabled = false;
        _lblStatus.Text = string.Empty;

        try
        {
            var maNhanVien = _txtMaNhanVien.Text.Trim();
            var matKhau = _txtMatKhau.Text;
            var privateKey = _txtPrivateKey.Text.Trim();

            if (string.IsNullOrWhiteSpace(maNhanVien) || string.IsNullOrWhiteSpace(matKhau))
            {
                _lblStatus.Text = "Vui long nhap MANV va MATKHAU.";
                return;
            }

            if (string.IsNullOrWhiteSpace(privateKey))
            {
                _lblStatus.Text = "Vui long nhap private key de dap ung yeu cau giai ma o client.";
                return;
            }

            var request = new LoginRequest(maNhanVien, Sha1Hasher.ComputeHash(matKhau));
            var employee = await _runtime.AuthRepository.LoginAsync(request);
            if (employee is null)
            {
                _lblStatus.Text = "Dang nhap that bai. Kiem tra MANV/MATKHAU.";
                return;
            }

            var derivedPublic = _runtime.Rsa.ExportPublicKeyFromPrivateKey(privateKey);
            var publicKey = string.IsNullOrWhiteSpace(employee.PublicKey) ? derivedPublic : employee.PublicKey;

            if (!string.Equals(derivedPublic.Trim(), publicKey.Trim(), StringComparison.Ordinal))
            {
                _lblStatus.Text = "Private key khong khop voi public key cua nhan vien.";
                return;
            }

            Session = new AppSession(employee.MaNhanVien, employee.HoTen, employee.Email, publicKey, privateKey);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            _lblStatus.Text = $"Loi: {ex.Message}";
        }
        finally
        {
            _btnDangNhap.Enabled = true;
        }
    }
}
