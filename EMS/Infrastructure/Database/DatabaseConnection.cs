using Microsoft.Data.SqlClient;

namespace EMS.Infrastructure.Database;

public static class DatabaseConnection
{
    private static readonly string ConnectionString =
        @"Server=SUBIKSHA;Database=EMS_DB;Trusted_Connection=True;TrustServerCertificate=True";

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(ConnectionString);
    }
}
