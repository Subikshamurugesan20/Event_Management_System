using EMS.Features.Client.DTOs;
using EMS.Infrastructure.Database;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EMS.Infrastructure.StoredProcedures;

public sealed class ClientStoredProcedureRepository
{
    public async Task<List<ClientProfile>> GetAllClientsAsync() => await ReadClientsAsync("usp_Client_GetAll");

    public async Task<ClientProfile?> GetClientByIdAsync(int clientId)
    {
        List<ClientProfile> clients = await ReadClientsAsync("usp_Client_GetById", new SqlParameter("@ClientId", clientId));
        return clients.Count == 0 ? null : clients[0];
    }

    public async Task<int> InsertClientAsync(ClientProfile client)
    {
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand("usp_Client_Insert", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddClientParameters(command, client);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task<int> UpdateClientAsync(ClientProfile client)
    {
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand("usp_Client_Update", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ClientId", client.ClientId);
                AddClientParameters(command, client);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task<int> DeleteClientAsync(int clientId) => await ExecuteIdAsync("usp_Client_Delete", "@ClientId", clientId);

    private static async Task<List<ClientProfile>> ReadClientsAsync(string procedureName, params SqlParameter[] parameters)
    {
        List<ClientProfile> clients = new List<ClientProfile>();
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddRange(parameters);
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync()) clients.Add(Map(reader));
                }
            }
        }
        return clients;
    }

    private static void AddClientParameters(SqlCommand command, ClientProfile client)
    {
        command.Parameters.AddWithValue("@Name", client.Name);
        command.Parameters.AddWithValue("@CompanyName", client.CompanyName);
        command.Parameters.AddWithValue("@Email", client.Email);
        command.Parameters.AddWithValue("@Mobile", client.Mobile);
        command.Parameters.AddWithValue("@City", client.City);
        command.Parameters.AddWithValue("@Username", client.Username);
        command.Parameters.AddWithValue("@Password", client.Password);
    }

    private static async Task<int> ExecuteIdAsync(string procedureName, string parameterName, int id)
    {
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue(parameterName, id);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }

    private static ClientProfile Map(SqlDataReader reader)
    {
        return new ClientProfile
        {
            ClientId = reader.GetInt32(reader.GetOrdinal("ClientId")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            CompanyName = reader.GetString(reader.GetOrdinal("CompanyName")),
            Email = reader.GetString(reader.GetOrdinal("Email")),
            Mobile = reader.GetString(reader.GetOrdinal("Mobile")),
            City = reader.GetString(reader.GetOrdinal("City")),
            Username = reader.GetString(reader.GetOrdinal("Username")),
            Password = reader.GetString(reader.GetOrdinal("Password"))
        };
    }
}
