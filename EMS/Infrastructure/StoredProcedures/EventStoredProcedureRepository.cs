using EMS.Features.Events.Models;
using EMS.Infrastructure.Database;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EMS.Infrastructure.StoredProcedures;

public sealed class EventStoredProcedureRepository
{
    public async Task<List<EventItem>> GetAllEventsAsync() => await ReadEventsAsync("usp_Event_GetAll");
    public async Task<EventItem?> GetEventByIdAsync(int eventId)
    {
        List<EventItem> events = await ReadEventsAsync("usp_Event_GetById", new SqlParameter("@EventId", eventId));
        return events.Count == 0 ? null : events[0];
    }
    public async Task<int> InsertEventAsync(EventItem item) => await WriteEventAsync("usp_Event_Insert", item, false);
    public async Task<int> UpdateEventAsync(EventItem item) => await WriteEventAsync("usp_Event_Update", item, true);
    public async Task<int> DeleteEventAsync(int eventId) => await ExecuteIdAsync("usp_Event_Delete", "@EventId", eventId);

    private static async Task<int> WriteEventAsync(string procedureName, EventItem item, bool includeId)
    {
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                if (includeId) command.Parameters.AddWithValue("@EventId", item.EventId);
                command.Parameters.AddWithValue("@EventName", item.EventName);
                command.Parameters.AddWithValue("@EventCategory", item.Category);
                command.Parameters.AddWithValue("@EventDate", item.EventDate);
                command.Parameters.AddWithValue("@VenueName", item.VenueName);
                command.Parameters.AddWithValue("@VendorName", item.VendorName);
                command.Parameters.AddWithValue("@BasePrice", item.BasePrice);
                command.Parameters.AddWithValue("@AvailableSlots", item.AvailableSlots);
                command.Parameters.AddWithValue("@Status", item.Status);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }

    private static async Task<List<EventItem>> ReadEventsAsync(string procedureName, params SqlParameter[] parameters)
    {
        List<EventItem> rows = new List<EventItem>();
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

    private static EventItem Map(SqlDataReader reader)
    {
        return new EventItem
        {
            EventId = reader.GetInt32(reader.GetOrdinal("EventId")),
            EventName = reader.GetString(reader.GetOrdinal("EventName")),
            Category = reader.GetString(reader.GetOrdinal("EventCategory")),
            EventDate = reader.GetDateTime(reader.GetOrdinal("EventDate")),
            VenueName = reader.GetString(reader.GetOrdinal("VenueName")),
            VendorName = reader.GetString(reader.GetOrdinal("VendorName")),
            BasePrice = reader.GetDecimal(reader.GetOrdinal("BasePrice")),
            AvailableSlots = reader.GetInt32(reader.GetOrdinal("AvailableSlots")),
            Status = reader.GetString(reader.GetOrdinal("Status"))
        };
    }
}
