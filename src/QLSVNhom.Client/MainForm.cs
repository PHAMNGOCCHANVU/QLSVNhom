using System.Text;
using QLSVNhom.Core.Data.Academic;
using QLSVNhom.Core.Data.Staff;
using QLSVNhom.Core.Security;

namespace QLSVNhom.Client;

public sealed class MainForm : Form
{
    private readonly AppRuntime _runtime;
    private readonly AppSession _session;

    private readonly DataGridView _dgvStaff = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true };
    private readonly TextBox _txtStaffMa = new();
    private readonly TextBox _txtStaffHoTen = new();
    private readonly TextBox _txtStaffEmail = new();
    private readonly TextBox _txtStaffLuong = new();
    private readonly TextBox _txtStaffTenDn = new();
    private readonly TextBox _txtStaffMatKhau = new();
    private readonly TextBox _txtStaffPublic = new() { Multiline = true, Height = 80, ScrollBars = ScrollBars.Vertical };
    private readonly TextBox _txtStaffPrivateGenerated = new() { Multiline = true, Height = 80, ReadOnly = true, ScrollBars = ScrollBars.Vertical };

    private readonly DataGridView _dgvLop = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true };
    private readonly TextBox _txtLopMa = new();
    private readonly TextBox _txtLopTen = new();

    private readonly ComboBox _cbLopSinhVien = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DataGridView _dgvSinhVien = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true };
    private readonly TextBox _txtSvMa = new();
    private readonly TextBox _txtSvHoTen = new();
    private readonly DateTimePicker _dtSvNgaySinh = new() { Format = DateTimePickerFormat.Short };
    private readonly TextBox _txtSvDiaChi = new();

    private readonly ComboBox _cbSinhVienDiem = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DataGridView _dgvBangDiem = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true };
    private readonly TextBox _txtDiemMaHp = new();
    private readonly TextBox _txtDiemThi = new();

    private List<NhanVienDto> _staffRows = [];
    private List<LopDto> _lopRows = [];
    private List<SinhVienDto> _sinhVienRows = [];

    public MainForm(AppRuntime runtime, AppSession session)
    {
        _runtime = runtime;
        _session = session;

        Text = $"QLSVNhom - Dang nhap: {session.MaNhanVien} - {session.HoTen}";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 1200;
        Height = 760;

        Controls.Add(BuildLayout());
        Shown += async (_, _) => await LoadAllAsync();
    }

    private Control BuildLayout()
    {
        var tabs = new TabControl { Dock = DockStyle.Fill };

        tabs.TabPages.Add(BuildStaffTab());
        tabs.TabPages.Add(BuildLopTab());
        tabs.TabPages.Add(BuildSinhVienTab());
        tabs.TabPages.Add(BuildBangDiemTab());

        return tabs;
    }

    private TabPage BuildStaffTab()
    {
        var tab = new TabPage("Quan ly nhan vien");

        var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 620 };
        split.Panel1.Controls.Add(_dgvStaff);

        var form = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, AutoScroll = true, Padding = new Padding(10) };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddField(form, "MANV", _txtStaffMa);
        AddField(form, "HOTEN", _txtStaffHoTen);
        AddField(form, "EMAIL", _txtStaffEmail);
        AddField(form, "LUONG (plain)", _txtStaffLuong);
        AddField(form, "TENDN", _txtStaffTenDn);
        _txtStaffMatKhau.PasswordChar = '*';
        AddField(form, "MATKHAU", _txtStaffMatKhau);
        AddField(form, "PUBKEY", _txtStaffPublic);
        AddField(form, "Private key cap cho NV", _txtStaffPrivateGenerated);

        var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        var btnLoad = NewButton("Tai lai", () => LoadStaffAsync());
        var btnGenKey = NewButton("Tao cap khoa RSA", () =>
        {
            GenerateStaffKeyPair();
            return Task.CompletedTask;
        });
        var btnAdd = NewButton("Them", () => InsertStaffAsync());
        var btnUpdate = NewButton("Sua", () => UpdateStaffAsync());
        var btnDelete = NewButton("Xoa", () => DeleteStaffAsync());
        buttonPanel.Controls.AddRange([btnLoad, btnGenKey, btnAdd, btnUpdate, btnDelete]);

        form.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        form.Controls.Add(buttonPanel, 1, form.RowCount);
        form.RowCount += 1;

        split.Panel2.Controls.Add(form);
        tab.Controls.Add(split);

        _dgvStaff.SelectionChanged += (_, _) => BindSelectedStaffToInputs();
        return tab;
    }

    private TabPage BuildLopTab()
    {
        var tab = new TabPage("Quan ly lop hoc");
        var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 700 };
        split.Panel1.Controls.Add(_dgvLop);

        var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10) };
        right.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddField(right, "MALOP", _txtLopMa);
        AddField(right, "TENLOP", _txtLopTen);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        buttons.Controls.AddRange([
            NewButton("Tai lai", () => LoadLopAsync()),
            NewButton("Them", () => InsertLopAsync()),
            NewButton("Sua", () => UpdateLopAsync()),
            NewButton("Xoa", () => DeleteLopAsync())
        ]);

        right.Controls.Add(buttons, 1, right.RowCount);
        right.RowCount += 1;

        split.Panel2.Controls.Add(right);
        tab.Controls.Add(split);

        _dgvLop.SelectionChanged += (_, _) => BindSelectedLopToInputs();
        return tab;
    }

    private TabPage BuildSinhVienTab()
    {
        var tab = new TabPage("Quan ly sinh vien");
        var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 700 };
        split.Panel1.Controls.Add(_dgvSinhVien);

        var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10) };
        right.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddField(right, "Lop", _cbLopSinhVien);
        AddField(right, "MASV", _txtSvMa);
        AddField(right, "HOTEN", _txtSvHoTen);
        AddField(right, "NGAYSINH", _dtSvNgaySinh);
        AddField(right, "DIACHI", _txtSvDiaChi);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        buttons.Controls.AddRange([
            NewButton("Tai lai", () => LoadSinhVienAsync()),
            NewButton("Them", () => InsertSinhVienAsync()),
            NewButton("Sua", () => UpdateSinhVienAsync()),
            NewButton("Xoa", () => DeleteSinhVienAsync())
        ]);

        right.Controls.Add(buttons, 1, right.RowCount);
        right.RowCount += 1;

        split.Panel2.Controls.Add(right);
        tab.Controls.Add(split);

        _cbLopSinhVien.SelectedIndexChanged += async (_, _) => await LoadSinhVienAsync();
        _dgvSinhVien.SelectionChanged += (_, _) => BindSelectedSinhVienToInputs();
        return tab;
    }

    private TabPage BuildBangDiemTab()
    {
        var tab = new TabPage("Nhap bang diem");
        var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 700 };
        split.Panel1.Controls.Add(_dgvBangDiem);

        var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10) };
        right.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddField(right, "Sinh vien", _cbSinhVienDiem);
        AddField(right, "MAHP", _txtDiemMaHp);
        AddField(right, "DIEMTHI (plain)", _txtDiemThi);

        var note = new Label
        {
            Text = "Diem thi duoc ma hoa bang Public Key cua nhan vien dang nhap.",
            AutoSize = true,
            ForeColor = Color.DimGray
        };
        right.Controls.Add(note, 1, right.RowCount);
        right.RowCount += 1;

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        buttons.Controls.AddRange([
            NewButton("Tai lai", () => LoadBangDiemAsync()),
            NewButton("Luu diem", () => UpsertBangDiemAsync()),
            NewButton("Xoa diem", () => DeleteBangDiemAsync())
        ]);

        right.Controls.Add(buttons, 1, right.RowCount);
        right.RowCount += 1;

        split.Panel2.Controls.Add(right);
        tab.Controls.Add(split);

        _cbSinhVienDiem.SelectedIndexChanged += async (_, _) => await LoadBangDiemAsync();
        _dgvBangDiem.SelectionChanged += (_, _) => BindSelectedBangDiemToInputs();
        return tab;
    }

    private async Task LoadAllAsync()
    {
        try
        {
            await LoadStaffAsync();
            await LoadLopAsync();
            await LoadSinhVienAsync();
            await LoadBangDiemAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Khong the tai du lieu: {ex.Message}", "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task LoadStaffAsync()
    {
        _staffRows = (await _runtime.StaffRepository.GetNhanViensAsync()).ToList();
        _dgvStaff.DataSource = _staffRows
            .Select(x => new
            {
                x.MaNhanVien,
                x.HoTen,
                x.Email,
                x.TenDangNhap,
                LuongEncrypted = Convert.ToBase64String(x.LuongEncrypted),
                x.PublicKey
            })
            .ToList();
    }

    private async Task InsertStaffAsync()
    {
        var dto = BuildStaffDto(requirePassword: true);
        await _runtime.StaffRepository.InsertNhanVienAsync(dto);
        MessageBox.Show("Them nhan vien thanh cong. Hay giao private key cho nhan vien.", "Thong bao");
        await LoadStaffAsync();
    }

    private async Task UpdateStaffAsync()
    {
        var dto = BuildStaffDto(requirePassword: false);
        await _runtime.StaffRepository.UpdateNhanVienAsync(dto);
        MessageBox.Show("Cap nhat nhan vien thanh cong.", "Thong bao");
        await LoadStaffAsync();
    }

    private async Task DeleteStaffAsync()
    {
        if (string.IsNullOrWhiteSpace(_txtStaffMa.Text))
        {
            throw new InvalidOperationException("Vui long chon nhan vien can xoa.");
        }

        await _runtime.StaffRepository.DeleteNhanVienAsync(_txtStaffMa.Text.Trim());
        await LoadStaffAsync();
    }

    private NhanVienDto BuildStaffDto(bool requirePassword)
    {
        var ma = _txtStaffMa.Text.Trim();
        var hoTen = _txtStaffHoTen.Text.Trim();
        var email = _txtStaffEmail.Text.Trim();
        var luongPlain = _txtStaffLuong.Text.Trim();
        var tenDn = _txtStaffTenDn.Text.Trim();
        var mk = _txtStaffMatKhau.Text;
        var pub = _txtStaffPublic.Text.Trim();

        if (string.IsNullOrWhiteSpace(ma) || string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(luongPlain) || string.IsNullOrWhiteSpace(tenDn) || string.IsNullOrWhiteSpace(pub))
        {
            throw new InvalidOperationException("Thong tin nhan vien chua day du.");
        }

        if (requirePassword && string.IsNullOrWhiteSpace(mk))
        {
            throw new InvalidOperationException("Can nhap MATKHAU khi them moi nhan vien.");
        }

        var selected = _staffRows.FirstOrDefault(x => x.MaNhanVien.Equals(ma, StringComparison.OrdinalIgnoreCase));
        var matKhauSha1 = string.IsNullOrWhiteSpace(mk)
            ? selected?.MatKhauSha1 ?? throw new InvalidOperationException("Khong tim thay mat khau hien tai cua nhan vien.")
            : Sha1Hasher.ComputeHash(mk);

        var luongEncrypted = _runtime.Rsa.Encrypt(Encoding.UTF8.GetBytes(luongPlain), pub);

        return new NhanVienDto(ma, hoTen, email, luongEncrypted, tenDn, matKhauSha1, pub);
    }

    private void GenerateStaffKeyPair()
    {
        var keys = _runtime.Rsa.GenerateKeyPair();
        _txtStaffPublic.Text = keys.PublicKeyPem;
        _txtStaffPrivateGenerated.Text = keys.PrivateKeyPem;
    }

    private async Task LoadLopAsync()
    {
        _lopRows = (await _runtime.AcademicRepository.GetLopsByNhanVienAsync(_session.MaNhanVien)).ToList();
        _dgvLop.DataSource = _lopRows;

        _cbLopSinhVien.DataSource = _lopRows.ToList();
        _cbLopSinhVien.DisplayMember = nameof(LopDto.TenLop);
        _cbLopSinhVien.ValueMember = nameof(LopDto.MaLop);
    }

    private async Task InsertLopAsync()
    {
        var dto = new LopDto(_txtLopMa.Text.Trim(), _txtLopTen.Text.Trim(), _session.MaNhanVien);
        await _runtime.AcademicRepository.InsertLopAsync(dto);
        await LoadLopAsync();
    }

    private async Task UpdateLopAsync()
    {
        var dto = new LopDto(_txtLopMa.Text.Trim(), _txtLopTen.Text.Trim(), _session.MaNhanVien);
        await _runtime.AcademicRepository.UpdateLopAsync(dto);
        await LoadLopAsync();
    }

    private async Task DeleteLopAsync()
    {
        await _runtime.AcademicRepository.DeleteLopAsync(_txtLopMa.Text.Trim());
        await LoadLopAsync();
    }

    private async Task LoadSinhVienAsync()
    {
        if (_cbLopSinhVien.SelectedItem is not LopDto lop)
        {
            _dgvSinhVien.DataSource = null;
            return;
        }

        if (!lop.MaNhanVien.Equals(_session.MaNhanVien, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Ban chi duoc thao tac sinh vien trong lop minh quan ly.");
        }

        _sinhVienRows = (await _runtime.AcademicRepository.GetSinhViensByLopAsync(lop.MaLop)).ToList();
        _dgvSinhVien.DataSource = _sinhVienRows;

        _cbSinhVienDiem.DataSource = _sinhVienRows.ToList();
        _cbSinhVienDiem.DisplayMember = nameof(SinhVienDto.HoTen);
        _cbSinhVienDiem.ValueMember = nameof(SinhVienDto.MaSinhVien);
    }

    private async Task InsertSinhVienAsync()
    {
        var lop = _cbLopSinhVien.SelectedItem as LopDto ?? throw new InvalidOperationException("Hay chon lop.");
        EnsureManagedClass(lop);

        var dto = new SinhVienDto(_txtSvMa.Text.Trim(), _txtSvHoTen.Text.Trim(), _dtSvNgaySinh.Value, _txtSvDiaChi.Text.Trim(), lop.MaLop);
        await _runtime.AcademicRepository.InsertSinhVienAsync(dto);
        await LoadSinhVienAsync();
    }

    private async Task UpdateSinhVienAsync()
    {
        var lop = _cbLopSinhVien.SelectedItem as LopDto ?? throw new InvalidOperationException("Hay chon lop.");
        EnsureManagedClass(lop);

        var dto = new SinhVienDto(_txtSvMa.Text.Trim(), _txtSvHoTen.Text.Trim(), _dtSvNgaySinh.Value, _txtSvDiaChi.Text.Trim(), lop.MaLop);
        await _runtime.AcademicRepository.UpdateSinhVienAsync(dto);
        await LoadSinhVienAsync();
    }

    private async Task DeleteSinhVienAsync()
    {
        await _runtime.AcademicRepository.DeleteSinhVienAsync(_txtSvMa.Text.Trim());
        await LoadSinhVienAsync();
    }

    private async Task LoadBangDiemAsync()
    {
        if (_cbSinhVienDiem.SelectedItem is not SinhVienDto sv)
        {
            _dgvBangDiem.DataSource = null;
            return;
        }

        var rows = await _runtime.AcademicRepository.GetBangDiemBySinhVienAsync(sv.MaSinhVien);
        _dgvBangDiem.DataSource = rows
            .Select(x => new
            {
                x.MaSinhVien,
                x.MaHocPhan,
                DiemThi = TryDecryptScore(x.DiemThiEncrypted)
            })
            .ToList();
    }

    private async Task UpsertBangDiemAsync()
    {
        if (_cbSinhVienDiem.SelectedItem is not SinhVienDto sv)
        {
            throw new InvalidOperationException("Hay chon sinh vien.");
        }

        var maHp = _txtDiemMaHp.Text.Trim();
        var diemPlain = _txtDiemThi.Text.Trim();

        if (string.IsNullOrWhiteSpace(maHp) || string.IsNullOrWhiteSpace(diemPlain))
        {
            throw new InvalidOperationException("Vui long nhap MAHP va DIEMTHI.");
        }

        var encrypted = _runtime.Rsa.Encrypt(Encoding.UTF8.GetBytes(diemPlain), _session.PublicKeyPem);
        await _runtime.AcademicRepository.UpsertBangDiemAsync(new BangDiemDto(sv.MaSinhVien, maHp, encrypted));
        await LoadBangDiemAsync();
    }

    private async Task DeleteBangDiemAsync()
    {
        if (_cbSinhVienDiem.SelectedItem is not SinhVienDto sv)
        {
            throw new InvalidOperationException("Hay chon sinh vien.");
        }

        var maHp = _txtDiemMaHp.Text.Trim();
        await _runtime.AcademicRepository.DeleteBangDiemAsync(sv.MaSinhVien, maHp);
        await LoadBangDiemAsync();
    }

    private string TryDecryptScore(byte[] encrypted)
    {
        try
        {
            var bytes = _runtime.Rsa.Decrypt(encrypted, _session.PrivateKeyPem);
            return Encoding.UTF8.GetString(bytes);
        }
        catch
        {
            return "<cannot decrypt with current private key>";
        }
    }

    private void EnsureManagedClass(LopDto lop)
    {
        if (!lop.MaNhanVien.Equals(_session.MaNhanVien, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Ban khong duoc sua sinh vien ngoai lop minh quan ly.");
        }
    }

    private void BindSelectedStaffToInputs()
    {
        if (_dgvStaff.CurrentRow?.DataBoundItem is null)
        {
            return;
        }

        var ma = _dgvStaff.CurrentRow.Cells[nameof(NhanVienDto.MaNhanVien)]?.Value?.ToString();
        if (string.IsNullOrWhiteSpace(ma))
        {
            return;
        }

        var selected = _staffRows.FirstOrDefault(x => x.MaNhanVien.Equals(ma, StringComparison.OrdinalIgnoreCase));
        if (selected is null)
        {
            return;
        }

        _txtStaffMa.Text = selected.MaNhanVien;
        _txtStaffHoTen.Text = selected.HoTen;
        _txtStaffEmail.Text = selected.Email;
        _txtStaffTenDn.Text = selected.TenDangNhap;
        _txtStaffPublic.Text = selected.PublicKey;
        _txtStaffMatKhau.Text = string.Empty;
    }

    private void BindSelectedLopToInputs()
    {
        if (_dgvLop.CurrentRow?.DataBoundItem is LopDto lop)
        {
            _txtLopMa.Text = lop.MaLop;
            _txtLopTen.Text = lop.TenLop;
        }
    }

    private void BindSelectedSinhVienToInputs()
    {
        if (_dgvSinhVien.CurrentRow?.DataBoundItem is SinhVienDto sv)
        {
            _txtSvMa.Text = sv.MaSinhVien;
            _txtSvHoTen.Text = sv.HoTen;
            _dtSvNgaySinh.Value = sv.NgaySinh;
            _txtSvDiaChi.Text = sv.DiaChi;
        }
    }

    private void BindSelectedBangDiemToInputs()
    {
        if (_dgvBangDiem.CurrentRow?.DataBoundItem is null)
        {
            return;
        }

        _txtDiemMaHp.Text = _dgvBangDiem.CurrentRow.Cells["MaHocPhan"]?.Value?.ToString() ?? string.Empty;
        _txtDiemThi.Text = _dgvBangDiem.CurrentRow.Cells["DiemThi"]?.Value?.ToString() ?? string.Empty;
    }

    private Button NewButton(string text, Func<Task> onClick)
    {
        var button = new Button { Text = text, AutoSize = true };
        button.Click += async (_, _) => await RunSafeAsync(onClick);
        return button;
    }

    private static async Task RunSafeAsync(Func<Task> onClick)
    {
        try
        {
            await onClick();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void AddField(TableLayoutPanel panel, string label, Control control)
    {
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(3, 8, 3, 3) }, 0, panel.RowCount);
        control.Dock = DockStyle.Top;
        panel.Controls.Add(control, 1, panel.RowCount);
        panel.RowCount += 1;
    }
}
