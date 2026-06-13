using EMS.Infrastructure.Database;
using EMS.Shared.Common;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EMS.Infrastructure.StoredProcedures;

public sealed class OrganizerStoredProcedureRepository
{
    public async Task<List<SystemUser>> GetAllOrganizersAsync() => await ReadOrganizersAsync("usp_Organizer_GetAll");
    public async Task<SystemUser?> GetOrganizerByIdAsync(int organizerId)
    {
        List<SystemUser> organizers = await ReadOrganizersAsync("usp_Organizer_GetById", new SqlParameter("@OrganizerId", organizerId));
        return organizers.Count == 0 ? null : organizers[0];
    }
    public async Task<int> InsertOrganizerAsync(SystemUser organizer) => await WriteOrganizerAsync("usp_Organizer_Insert", organizer, false);
    public async Task<int> UpdateOrganizerAsync(SystemUser organizer) => await WriteOrganizerAsync("usp_Organizer_Update", organizer, true);
    public async Task<int> DeleteOrganizerAsync(int organizerId)
    {
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand("usp_Organizer_Delete", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@OrganizerId", organizerId);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }

    private static async Task<int> WriteOrganizerAsync(string procedureName, SystemUser organizer, bool includeId)
    {
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                if (includeId) command.Parameters.AddWithValue("@OrganizerId", organizer.UserId);
                command.Parameters.AddWithValue("@Name", organizer.Name);
                command.Parameters.AddWithValue("@Username", organizer.Username);
                command.Parameters.AddWithValue("@Email", organizer.Email);
                command.Parameters.AddWithValue("@Mobile", organizer.Mobile);
                command.Parameters.AddWithValue("@Password", organizer.Password);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }

    private static async Task<List<SystemUser>> ReadOrganizersAsync(string procedureName, params SqlParameter[] parameters)
    {
        List<SystemUser> rows = new List<SystemUser>();
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddRange(parameters);
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        rows.Add(new SystemUser { UserId = reader.GetInt32(0), Name = reader.GetString(1), Username = reader.GetString(2), Email = reader.GetString(3), Mobile = reader.GetString(4), Password = reader.GetString(5), Role = "Organizer" });
                    }
                }
            }
        }
        return rows;
    }
}
