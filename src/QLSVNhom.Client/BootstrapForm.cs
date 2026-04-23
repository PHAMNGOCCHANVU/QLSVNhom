namespace QLSVNhom.Client;

public sealed class BootstrapForm : Form
{
    private readonly AppRuntime _runtime;
    private readonly Label _lblStatus = new() { AutoSize = true, ForeColor = Color.DarkRed };
    private readonly CheckBox _chkDb = new() { Text = "Kiem tra ket noi DB", Checked = true, AutoSize = true };

    public BootstrapForm(AppRuntime runtime)
    {
        _runtime = runtime;

        Text = "Khoi dong he thong";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 420;
        Height = 230;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            Padding = new Padding(14)
        };

        var lblTitle = new Label
        {
            Text = "Chon thao tac khoi dong",
            Font = new Font(Font, FontStyle.Bold),
            AutoSize = true
        };

        var btnRegister = new Button { Text = "Dang ky lan dau", Width = 180, Height = 32 };
        var btnLogin = new Button { Text = "Dang nhap", Width = 180, Height = 32 };

        btnRegister.Click += (_, _) => SetActionAndClose(BootstrapAction.Register);
        btnLogin.Click += (_, _) => SetActionAndClose(BootstrapAction.Login);

        panel.Controls.Add(lblTitle, 0, 0);
        panel.Controls.Add(_chkDb, 0, 1);
        panel.Controls.Add(btnRegister, 0, 2);
        panel.Controls.Add(btnLogin, 0, 3);
        panel.Controls.Add(_lblStatus, 0, 4);

        Controls.Add(panel);
        Shown += async (_, _) => await CheckDbConnectionAsync();
    }

    public BootstrapAction SelectedAction { get; private set; }

    private async Task CheckDbConnectionAsync()
    {
        if (!_chkDb.Checked)
        {
            _lblStatus.Text = string.Empty;
            return;
        }

        try
        {
            var rows = await _runtime.StaffRepository.GetNhanViensAsync();
            _lblStatus.ForeColor = Color.DarkGreen;
            _lblStatus.Text = $"Ket noi DB OK. So nhan vien hien co: {rows.Count}";
        }
        catch (Exception ex)
        {
            _lblStatus.ForeColor = Color.DarkRed;
            _lblStatus.Text = $"Loi DB: {ex.Message}";
        }
    }

    private void SetActionAndClose(BootstrapAction action)
    {
        SelectedAction = action;
        DialogResult = DialogResult.OK;
        Close();
    }
}
