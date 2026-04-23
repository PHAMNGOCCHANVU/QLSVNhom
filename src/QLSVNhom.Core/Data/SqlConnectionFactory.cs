using Microsoft.Data.SqlClient;

namespace QLSVNhom.Core.Data;

public sealed class SqlConnectionFactory : ISqlConnectionFactory
{
    private readonly string _connectionString;

    public SqlConnectionFactory(DatabaseOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentException.ThrowIfNullOrWhiteSpace(options.ConnectionString);

        _connectionString = options.ConnectionString;
    }

    public SqlConnection CreateConnection() => new(_connectionString);
}
