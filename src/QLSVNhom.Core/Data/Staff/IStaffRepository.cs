namespace QLSVNhom.Core.Data.Staff;

public interface IStaffRepository
{
    Task<IReadOnlyList<NhanVienDto>> GetNhanViensAsync(CancellationToken cancellationToken = default);
    Task InsertNhanVienAsync(NhanVienDto nhanVien, CancellationToken cancellationToken = default);
    Task UpdateNhanVienAsync(NhanVienDto nhanVien, CancellationToken cancellationToken = default);
    Task DeleteNhanVienAsync(string maNhanVien, CancellationToken cancellationToken = default);
}
