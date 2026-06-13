using EMS.Features.Events.Models;
using EMS.Infrastructure.Database;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EMS.Infrastructure.StoredProcedures;

public sealed class EventCategoryStoredProcedureRepository
{
    public async Task<List<EventCategory>> GetAllEventCategoriesAsync() => await ReadCategoriesAsync("usp_EventCategory_GetAll");
    
    public async Task<EventCategory?> GetEventCategoryByIdAsync(int id)
    {
        List<EventCategory> list = await ReadCategoriesAsync("usp_EventCategory_GetById", new SqlParameter("@EventCategoryId", id));
        return list.Count == 0 ? null : list[0];
    }
    
    public async Task<int> InsertEventCategoryAsync(EventCategory category) => await WriteCategoryAsync("usp_EventCategory_Insert", category, false);
    
    public async Task<int> UpdateEventCategoryAsync(EventCategory category) => await WriteCategoryAsync("usp_EventCategory_Update", category, true);
    
    public async Task<int> DeleteEventCategoryAsync(int id) => await ExecuteIdAsync("usp_EventCategory_Delete", "@EventCategoryId", id);

    private static async Task<int> WriteCategoryAsync(string procedureName, EventCategory category, bool includeId)
    {
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                if (includeId) command.Parameters.AddWithValue("@EventCategoryId", category.EventCategoryId);
                command.Parameters.AddWithValue("@EventType", category.EventType);
                command.Parameters.AddWithValue("@Description", category.Description);
                command.Parameters.AddWithValue("@HourlyPrice", category.HourlyPrice);
                command.Parameters.AddWithValue("@GstPercentage", category.GstPercentage);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }

    private static async Task<List<EventCategory>> ReadCategoriesAsync(string procedureName, params SqlParameter[] parameters)
    {
        List<EventCategory> rows = new List<EventCategory>();
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddRange(parameters);
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync()) rows.Add(Map(reader));
                }
            }
        }
        return rows;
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

    private static EventCategory Map(SqlDataReader reader)
    {
        return new EventCategory
        {
            EventCategoryId = reader.GetInt32(reader.GetOrdinal("EventCategoryId")),
            EventType = reader.GetString(reader.GetOrdinal("EventType")),
            Description = reader.GetString(reader.GetOrdinal("Description")),
            HourlyPrice = reader.GetDecimal(reader.GetOrdinal("HourlyPrice")),
            GstPercentage = reader.GetDecimal(reader.GetOrdinal("GstPercentage"))
        };
    }
}
