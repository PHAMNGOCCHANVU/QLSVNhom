namespace QLSVNhom.Core.Data.Auth;

public sealed record LoginRequest(string MaNhanVien, byte[] MatKhauSha1);
