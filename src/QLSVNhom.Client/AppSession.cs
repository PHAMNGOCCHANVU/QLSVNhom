namespace QLSVNhom.Client;

public sealed record AppSession(
    string MaNhanVien,
    string HoTen,
    string Email,
    string PublicKeyPem,
    string PrivateKeyPem);
