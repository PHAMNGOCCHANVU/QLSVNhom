using System.Data;
using Microsoft.Data.SqlClient;

namespace QLSVNhom.Core.Data.Academic;

public sealed class SqlAcademicRepository : IAcademicRepository
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public SqlAcademicRepository(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<LopDto>> GetLopsByNhanVienAsync(string maNhanVien, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(maNhanVien);

        var rows = new List<LopDto>();
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(StoredProcedureNames.LopSelectByNhanVien, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(new SqlParameter("@MANV", SqlDbType.VarChar, 20) { Value = maNhanVien });

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            rows.Add(new LopDto(
                MaLop: reader.GetString(reader.GetOrdinal("MALOP")),
                TenLop: reader.GetString(reader.GetOrdinal("TENLOP")),
                MaNhanVien: reader.GetString(reader.GetOrdinal("MANV"))));
        }

        return rows;
    }

    public async Task InsertLopAsync(LopDto lop, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(lop);

        await ExecuteNonQueryAsync(
            StoredProcedureNames.LopInsert,
            cancellationToken,
            new SqlParameter("@MALOP", SqlDbType.VarChar, 20) { Value = lop.MaLop },
            new SqlParameter("@TENLOP", SqlDbType.NVarChar, 100) { Value = lop.TenLop },
            new SqlParameter("@MANV", SqlDbType.VarChar, 20) { Value = lop.MaNhanVien });
    }

    public async Task UpdateLopAsync(LopDto lop, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(lop);

        await ExecuteNonQueryAsync(
            StoredProcedureNames.LopUpdate,
            cancellationToken,
            new SqlParameter("@MALOP", SqlDbType.VarChar, 20) { Value = lop.MaLop },
            new SqlParameter("@TENLOP", SqlDbType.NVarChar, 100) { Value = lop.TenLop },
            new SqlParameter("@MANV", SqlDbType.VarChar, 20) { Value = lop.MaNhanVien });
    }

    public async Task DeleteLopAsync(string maLop, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(maLop);

        await ExecuteNonQueryAsync(
            StoredProcedureNames.LopDelete,
            cancellationToken,
            new SqlParameter("@MALOP", SqlDbType.VarChar, 20) { Value = maLop });
    }

    public async Task<IReadOnlyList<SinhVienDto>> GetSinhViensByLopAsync(string maLop, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(maLop);

        var rows = new List<SinhVienDto>();
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(StoredProcedureNames.SinhVienSelectByLop, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(new SqlParameter("@MALOP", SqlDbType.VarChar, 20) { Value = maLop });

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            rows.Add(new SinhVienDto(
                MaSinhVien: reader.GetString(reader.GetOrdinal("MASV")),
                HoTen: reader.GetString(reader.GetOrdinal("HOTEN")),
                NgaySinh: reader.GetDateTime(reader.GetOrdinal("NGAYSINH")),
                DiaChi: reader.GetString(reader.GetOrdinal("DIACHI")),
                MaLop: reader.GetString(reader.GetOrdinal("MALOP"))));
        }

        return rows;
    }

    public async Task InsertSinhVienAsync(SinhVienDto sinhVien, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sinhVien);

        await ExecuteNonQueryAsync(
            StoredProcedureNames.SinhVienInsert,
            cancellationToken,
            new SqlParameter("@MASV", SqlDbType.VarChar, 20) { Value = sinhVien.MaSinhVien },
            new SqlParameter("@HOTEN", SqlDbType.NVarChar, 100) { Value = sinhVien.HoTen },
            new SqlParameter("@NGAYSINH", SqlDbType.DateTime) { Value = sinhVien.NgaySinh },
            new SqlParameter("@DIACHI", SqlDbType.NVarChar, 200) { Value = sinhVien.DiaChi },
            new SqlParameter("@MALOP", SqlDbType.VarChar, 20) { Value = sinhVien.MaLop });
    }

    public async Task UpdateSinhVienAsync(SinhVienDto sinhVien, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sinhVien);

        await ExecuteNonQueryAsync(
            StoredProcedureNames.SinhVienUpdate,
            cancellationToken,
            new SqlParameter("@MASV", SqlDbType.VarChar, 20) { Value = sinhVien.MaSinhVien },
            new SqlParameter("@HOTEN", SqlDbType.NVarChar, 100) { Value = sinhVien.HoTen },
            new SqlParameter("@NGAYSINH", SqlDbType.DateTime) { Value = sinhVien.NgaySinh },
            new SqlParameter("@DIACHI", SqlDbType.NVarChar, 200) { Value = sinhVien.DiaChi },
            new SqlParameter("@MALOP", SqlDbType.VarChar, 20) { Value = sinhVien.MaLop });
    }

    public async Task DeleteSinhVienAsync(string maSinhVien, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(maSinhVien);

        await ExecuteNonQueryAsync(
            StoredProcedureNames.SinhVienDelete,
            cancellationToken,
            new SqlParameter("@MASV", SqlDbType.VarChar, 20) { Value = maSinhVien });
    }

    public async Task<IReadOnlyList<BangDiemDto>> GetBangDiemBySinhVienAsync(string maSinhVien, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(maSinhVien);

        var rows = new List<BangDiemDto>();
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(StoredProcedureNames.BangDiemSelectBySinhVien, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(new SqlParameter("@MASV", SqlDbType.VarChar, 20) { Value = maSinhVien });

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            rows.Add(new BangDiemDto(
                MaSinhVien: reader.GetString(reader.GetOrdinal("MASV")),
                MaHocPhan: reader.GetString(reader.GetOrdinal("MAHP")),
                DiemThiEncrypted: (byte[])reader["DIEMTHI"]));
        }

        return rows;
    }

    public async Task UpsertBangDiemAsync(BangDiemDto bangDiem, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(bangDiem);

        await ExecuteNonQueryAsync(
            StoredProcedureNames.BangDiemUpsert,
            cancellationToken,
            new SqlParameter("@MASV", SqlDbType.VarChar, 20) { Value = bangDiem.MaSinhVien },
            new SqlParameter("@MAHP", SqlDbType.VarChar, 20) { Value = bangDiem.MaHocPhan },
            new SqlParameter("@DIEMTHI", SqlDbType.VarBinary, -1) { Value = bangDiem.DiemThiEncrypted });
    }

    public async Task DeleteBangDiemAsync(string maSinhVien, string maHocPhan, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(maSinhVien);
        ArgumentException.ThrowIfNullOrWhiteSpace(maHocPhan);

        await ExecuteNonQueryAsync(
            StoredProcedureNames.BangDiemDelete,
            cancellationToken,
            new SqlParameter("@MASV", SqlDbType.VarChar, 20) { Value = maSinhVien },
            new SqlParameter("@MAHP", SqlDbType.VarChar, 20) { Value = maHocPhan });
    }

    private async Task ExecuteNonQueryAsync(string storedProcedureName, CancellationToken cancellationToken, params SqlParameter[] parameters)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(storedProcedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.AddRange(parameters);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
