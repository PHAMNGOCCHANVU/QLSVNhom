namespace QLSVNhom.Core.Data.Auth;

public sealed record AuthenticatedEmployee(
    string MaNhanVien,
    string HoTen,
    string Email,
    byte[] LuongEncrypted,
    string? PublicKey);
