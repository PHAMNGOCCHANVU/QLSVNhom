using System.Data;
using Microsoft.Data.SqlClient;

namespace QLSVNhom.Core.Data.Auth;

public sealed class SqlAuthRepository : IAuthRepository
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public SqlAuthRepository(ISqlConnectionFactory connectionFactory)
    {
        ArgumentNullException.ThrowIfNull(connectionFactory);
        _connectionFactory = connectionFactory;
    }

    public async Task<AuthenticatedEmployee?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.MaNhanVien);
        ArgumentNullException.ThrowIfNull(request.MatKhauSha1);

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        try
        {
            return await LoginByStoredProcedureAsync(connection, request.MaNhanVien, request.MatKhauSha1, cancellationToken);
        }
        catch (SqlException ex) when (ex.Number == 201)
        {
            // Some databases define login SP with @TENDN instead of @MANV.
            return await LoginByStoredProcedureAsync(connection, request.MaNhanVien, request.MatKhauSha1, cancellationToken, useTenDnParameter: true);
        }
        catch (SqlException ex) when (ex.Number == 2812)
        {
            // Fallback for databases without the login SP but with expected NHANVIEN schema.
            return await LoginByDirectQueryAsync(connection, request.MaNhanVien, request.MatKhauSha1, cancellationToken);
        }
    }

    private static async Task<AuthenticatedEmployee?> LoginByStoredProcedureAsync(
        SqlConnection connection,
        string userCode,
        byte[] passwordHash,
        CancellationToken cancellationToken,
        bool useTenDnParameter = false)
    {
        await using var command = new SqlCommand(StoredProcedureNames.LoginNhanVien, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(new SqlParameter(useTenDnParameter ? "@TENDN" : "@MANV", SqlDbType.NVarChar, 100)
        {
            Value = userCode
        });

        command.Parameters.Add(new SqlParameter("@MK", SqlDbType.VarBinary, 20)
        {
            Value = passwordHash
        });

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new AuthenticatedEmployee(
            MaNhanVien: reader.GetString(reader.GetOrdinal("MANV")),
            HoTen: reader.GetString(reader.GetOrdinal("HOTEN")),
            Email: reader.GetString(reader.GetOrdinal("EMAIL")),
            LuongEncrypted: (byte[])reader["LUONG"],
            PublicKey: reader.HasColumn("PUBKEY") ? reader["PUBKEY"] as string : null);
    }

    private static async Task<AuthenticatedEmployee?> LoginByDirectQueryAsync(
        SqlConnection connection,
        string userCode,
        byte[] passwordHash,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT TOP 1 MANV, HOTEN, EMAIL, LUONG, PUBKEY
            FROM NHANVIEN
            WHERE (MANV = @USER OR TENDN = @USER)
              AND MATKHAU = @MK
            """;

        await using var command = new SqlCommand(sql, connection)
        {
            CommandType = CommandType.Text
        };

        command.Parameters.Add(new SqlParameter("@USER", SqlDbType.NVarChar, 100) { Value = userCode });
        command.Parameters.Add(new SqlParameter("@MK", SqlDbType.VarBinary, 20) { Value = passwordHash });

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new AuthenticatedEmployee(
            MaNhanVien: reader.GetString(reader.GetOrdinal("MANV")),
            HoTen: reader.GetString(reader.GetOrdinal("HOTEN")),
            Email: reader.GetString(reader.GetOrdinal("EMAIL")),
            LuongEncrypted: (byte[])reader["LUONG"],
            PublicKey: reader.HasColumn("PUBKEY") ? reader["PUBKEY"] as string : null);
    }
}

internal static class SqlDataReaderExtensions
{
    public static bool HasColumn(this SqlDataReader reader, string columnName)
    {
        for (var i = 0; i < reader.FieldCount; i++)
        {
            if (string.Equals(reader.GetName(i), columnName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
