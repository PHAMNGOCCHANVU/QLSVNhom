namespace QLSVNhom.Core.Data.Staff;

public sealed record NhanVienDto(
    string MaNhanVien,
    string HoTen,
    string Email,
    byte[] LuongEncrypted,
    string TenDangNhap,
    byte[] MatKhauSha1,
    string PublicKey);
