using System.Data;
using Microsoft.Data.SqlClient;

namespace QLSVNhom.Core.Data.Staff;

public sealed class SqlStaffRepository : IStaffRepository
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public SqlStaffRepository(ISqlConnectionFactory connectionFactory)
    {
        ArgumentNullException.ThrowIfNull(connectionFactory);
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<NhanVienDto>> GetNhanViensAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        try
        {
            return await SelectByStoredProcedureAsync(connection, cancellationToken);
        }
        catch (SqlException ex) when (IsMissingStoredProcedure(ex))
        {
            return await SelectByDirectQueryAsync(connection, cancellationToken);
        }
    }

    public async Task InsertNhanVienAsync(NhanVienDto nhanVien, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(nhanVien);

        try
        {
            await ExecuteStoredProcedureNonQueryAsync(
                StoredProcedureNames.NhanVienInsert,
                cancellationToken,
                new SqlParameter("@MANV", SqlDbType.VarChar, 20) { Value = nhanVien.MaNhanVien },
                new SqlParameter("@HOTEN", SqlDbType.NVarChar, 100) { Value = nhanVien.HoTen },
                new SqlParameter("@EMAIL", SqlDbType.VarChar, 20) { Value = nhanVien.Email },
                new SqlParameter("@LUONG", SqlDbType.VarBinary, -1) { Value = nhanVien.LuongEncrypted },
                new SqlParameter("@TENDN", SqlDbType.NVarChar, 100) { Value = nhanVien.TenDangNhap },
                new SqlParameter("@MK", SqlDbType.VarBinary, 20) { Value = nhanVien.MatKhauSha1 },
                new SqlParameter("@PUB", SqlDbType.NVarChar, -1) { Value = nhanVien.PublicKey });
        }
        catch (SqlException ex) when (IsMissingStoredProcedure(ex))
        {
            const string sql = """
                INSERT INTO NHANVIEN(MANV, HOTEN, EMAIL, LUONG, TENDN, MATKHAU, PUBKEY)
                VALUES (@MANV, @HOTEN, @EMAIL, @LUONG, @TENDN, @MK, @PUB)
                """;

            await ExecuteTextNonQueryAsync(
                sql,
                cancellationToken,
                new SqlParameter("@MANV", SqlDbType.VarChar, 20) { Value = nhanVien.MaNhanVien },
                new SqlParameter("@HOTEN", SqlDbType.NVarChar, 100) { Value = nhanVien.HoTen },
                new SqlParameter("@EMAIL", SqlDbType.VarChar, 20) { Value = nhanVien.Email },
                new SqlParameter("@LUONG", SqlDbType.VarBinary, -1) { Value = nhanVien.LuongEncrypted },
                new SqlParameter("@TENDN", SqlDbType.NVarChar, 100) { Value = nhanVien.TenDangNhap },
                new SqlParameter("@MK", SqlDbType.VarBinary, 20) { Value = nhanVien.MatKhauSha1 },
                new SqlParameter("@PUB", SqlDbType.NVarChar, -1) { Value = nhanVien.PublicKey });
        }
    }

    public async Task UpdateNhanVienAsync(NhanVienDto nhanVien, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(nhanVien);

        try
        {
            await ExecuteStoredProcedureNonQueryAsync(
                StoredProcedureNames.NhanVienUpdate,
                cancellationToken,
                new SqlParameter("@MANV", SqlDbType.VarChar, 20) { Value = nhanVien.MaNhanVien },
                new SqlParameter("@HOTEN", SqlDbType.NVarChar, 100) { Value = nhanVien.HoTen },
                new SqlParameter("@EMAIL", SqlDbType.VarChar, 20) { Value = nhanVien.Email },
                new SqlParameter("@LUONG", SqlDbType.VarBinary, -1) { Value = nhanVien.LuongEncrypted },
                new SqlParameter("@TENDN", SqlDbType.NVarChar, 100) { Value = nhanVien.TenDangNhap },
                new SqlParameter("@MK", SqlDbType.VarBinary, 20) { Value = nhanVien.MatKhauSha1 },
                new SqlParameter("@PUB", SqlDbType.NVarChar, -1) { Value = nhanVien.PublicKey });
        }
        catch (SqlException ex) when (IsMissingStoredProcedure(ex))
        {
            const string sql = """
                UPDATE NHANVIEN
                SET HOTEN = @HOTEN,
                    EMAIL = @EMAIL,
                    LUONG = @LUONG,
                    TENDN = @TENDN,
                    MATKHAU = @MK,
                    PUBKEY = @PUB
                WHERE MANV = @MANV
                """;

            await ExecuteTextNonQueryAsync(
                sql,
                cancellationToken,
                new SqlParameter("@MANV", SqlDbType.VarChar, 20) { Value = nhanVien.MaNhanVien },
                new SqlParameter("@HOTEN", SqlDbType.NVarChar, 100) { Value = nhanVien.HoTen },
                new SqlParameter("@EMAIL", SqlDbType.VarChar, 20) { Value = nhanVien.Email },
                new SqlParameter("@LUONG", SqlDbType.VarBinary, -1) { Value = nhanVien.LuongEncrypted },
                new SqlParameter("@TENDN", SqlDbType.NVarChar, 100) { Value = nhanVien.TenDangNhap },
                new SqlParameter("@MK", SqlDbType.VarBinary, 20) { Value = nhanVien.MatKhauSha1 },
                new SqlParameter("@PUB", SqlDbType.NVarChar, -1) { Value = nhanVien.PublicKey });
        }
    }

    public async Task DeleteNhanVienAsync(string maNhanVien, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(maNhanVien);

        try
        {
            await ExecuteStoredProcedureNonQueryAsync(
                StoredProcedureNames.NhanVienDelete,
                cancellationToken,
                new SqlParameter("@MANV", SqlDbType.VarChar, 20) { Value = maNhanVien });
        }
        catch (SqlException ex) when (IsMissingStoredProcedure(ex))
        {
            const string sql = "DELETE FROM NHANVIEN WHERE MANV = @MANV";
            await ExecuteTextNonQueryAsync(
                sql,
                cancellationToken,
                new SqlParameter("@MANV", SqlDbType.VarChar, 20) { Value = maNhanVien });
        }
    }

    private static bool IsMissingStoredProcedure(SqlException exception) => exception.Number == 2812;

    private async Task<IReadOnlyList<NhanVienDto>> SelectByStoredProcedureAsync(SqlConnection connection, CancellationToken cancellationToken)
    {
        await using var command = new SqlCommand(StoredProcedureNames.NhanVienSelectAll, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        return await ReadNhanVienRowsAsync(command, cancellationToken);
    }

    private async Task<IReadOnlyList<NhanVienDto>> SelectByDirectQueryAsync(SqlConnection connection, CancellationToken cancellationToken)
    {
        const string sql = "SELECT MANV, HOTEN, EMAIL, LUONG, TENDN, MATKHAU, PUBKEY FROM NHANVIEN";
        await using var command = new SqlCommand(sql, connection)
        {
            CommandType = CommandType.Text
        };

        return await ReadNhanVienRowsAsync(command, cancellationToken);
    }

    private static async Task<IReadOnlyList<NhanVienDto>> ReadNhanVienRowsAsync(SqlCommand command, CancellationToken cancellationToken)
    {
        var rows = new List<NhanVienDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            rows.Add(new NhanVienDto(
                MaNhanVien: reader.GetString(reader.GetOrdinal("MANV")),
                HoTen: reader.GetString(reader.GetOrdinal("HOTEN")),
                Email: reader.GetString(reader.GetOrdinal("EMAIL")),
                LuongEncrypted: (byte[])reader["LUONG"],
                TenDangNhap: reader.GetString(reader.GetOrdinal("TENDN")),
                MatKhauSha1: (byte[])reader["MATKHAU"],
                PublicKey: reader.GetString(reader.GetOrdinal("PUBKEY"))));
        }

        return rows;
    }

    private async Task ExecuteStoredProcedureNonQueryAsync(string storedProcedureName, CancellationToken cancellationToken, params SqlParameter[] parameters)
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

    private async Task ExecuteTextNonQueryAsync(string sql, CancellationToken cancellationToken, params SqlParameter[] parameters)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection)
        {
            CommandType = CommandType.Text
        };

        command.Parameters.AddRange(parameters);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
