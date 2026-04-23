using Microsoft.Data.SqlClient;

namespace QLSVNhom.Core.Data;

public interface ISqlConnectionFactory
{
    SqlConnection CreateConnection();
}
