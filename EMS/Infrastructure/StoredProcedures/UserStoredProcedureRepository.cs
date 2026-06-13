using EMS.Infrastructure.Database;
using EMS.Shared.Common;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EMS.Infrastructure.StoredProcedures;

public sealed class UserStoredProcedureRepository
{
    public async Task<List<SystemUser>> GetAllUsersAsync()
    {
        return await ReadUsersAsync("usp_User_GetAll");
    }

    public async Task<SystemUser?> GetUserByIdAsync(int userId)
    {
        List<SystemUser> users = await ReadUsersAsync("usp_User_GetById", new SqlParameter("@UserId", userId));
        return users.Count == 0 ? null : users[0];
    }

    public async Task<SystemUser?> LoginAsync(string usernameOrEmail, string password)
    {
        List<SystemUser> users = await ReadUsersAsync(
            "usp_User_Login",
            new SqlParameter("@UsernameOrEmail", usernameOrEmail),
            new SqlParameter("@Password", password));

        return users.Count == 0 ? null : users[0];
    }
    public async Task<int> InsertUserAsync(SystemUser user)
    {
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand("usp_User_Insert", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Name", user.Name);
                command.Parameters.AddWithValue("@Username", user.Username);
                command.Parameters.AddWithValue("@Email", user.Email);
                command.Parameters.AddWithValue("@Mobile", user.Mobile);
                command.Parameters.AddWithValue("@Password", user.Password);
                command.Parameters.AddWithValue("@Role", user.Role);
                command.Parameters.AddWithValue("@ClientId", user.ClientId == 0 ? DBNull.Value : user.ClientId);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task<int> UpdateUserAsync(SystemUser user)
    {
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand("usp_User_Update", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserId", user.UserId);
                command.Parameters.AddWithValue("@Name", user.Name);
                command.Parameters.AddWithValue("@Email", user.Email);
                command.Parameters.AddWithValue("@Mobile", user.Mobile);
                command.Parameters.AddWithValue("@Password", user.Password);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task<int> DeleteUserAsync(int userId)
    {
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand("usp_User_Delete", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserId", userId);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }

    private static async Task<List<SystemUser>> ReadUsersAsync(string procedureName, params SqlParameter[] parameters)
    {
        List<SystemUser> users = new List<SystemUser>();
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddRange(parameters);
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync()) users.Add(Map(reader));
                }
            }
        }
        return users;
    }

    private static SystemUser Map(SqlDataReader reader)
    {
        return new SystemUser
        {
            UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            Username = reader.GetString(reader.GetOrdinal("Username")),
            Email = reader.GetString(reader.GetOrdinal("Email")),
            Mobile = reader.GetString(reader.GetOrdinal("Mobile")),
            Password = reader.GetString(reader.GetOrdinal("Password")),
            Role = reader.GetString(reader.GetOrdinal("Role")),
            ClientId = reader.IsDBNull(reader.GetOrdinal("ClientId")) ? 0 : reader.GetInt32(reader.GetOrdinal("ClientId"))
        };
    }
}
