using EMS.Features.AuditLogs.Services;
using EMS.Infrastructure.Database;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EMS.Infrastructure.StoredProcedures;

public sealed class AuditLogStoredProcedureRepository
{
    public async Task<List<AuditLogEntry>> GetAllAuditLogsAsync()
    {
        List<AuditLogEntry> rows = new List<AuditLogEntry>();
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand("usp_AuditLog_GetAll", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        rows.Add(new AuditLogEntry { LogId = reader.GetInt32(reader.GetOrdinal("LogId")), User = reader.GetString(reader.GetOrdinal("UserName")), Action = reader.GetString(reader.GetOrdinal("ActionName")), DateTime = reader.GetDateTime(reader.GetOrdinal("CreatedAt")) });
                    }
                }
            }
        }
        return rows;
    }

    public async Task<int> InsertAuditLogAsync(AuditLogEntry log)
    {
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand("usp_AuditLog_Insert", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserName", log.User);
                command.Parameters.AddWithValue("@ActionName", log.Action);
                command.Parameters.AddWithValue("@CreatedAt", log.DateTime);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }
}
