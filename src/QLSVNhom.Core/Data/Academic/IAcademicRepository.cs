namespace QLSVNhom.Core.Data.Academic;

public interface IAcademicRepository
{
    Task<IReadOnlyList<LopDto>> GetLopsByNhanVienAsync(string maNhanVien, CancellationToken cancellationToken = default);
    Task InsertLopAsync(LopDto lop, CancellationToken cancellationToken = default);
    Task UpdateLopAsync(LopDto lop, CancellationToken cancellationToken = default);
    Task DeleteLopAsync(string maLop, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SinhVienDto>> GetSinhViensByLopAsync(string maLop, CancellationToken cancellationToken = default);
    Task InsertSinhVienAsync(SinhVienDto sinhVien, CancellationToken cancellationToken = default);
    Task UpdateSinhVienAsync(SinhVienDto sinhVien, CancellationToken cancellationToken = default);
    Task DeleteSinhVienAsync(string maSinhVien, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BangDiemDto>> GetBangDiemBySinhVienAsync(string maSinhVien, CancellationToken cancellationToken = default);
    Task UpsertBangDiemAsync(BangDiemDto bangDiem, CancellationToken cancellationToken = default);
    Task DeleteBangDiemAsync(string maSinhVien, string maHocPhan, CancellationToken cancellationToken = default);
}
