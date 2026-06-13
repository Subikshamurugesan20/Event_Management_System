using EMS.Features.Venues.Models;
using EMS.Infrastructure.Database;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EMS.Infrastructure.StoredProcedures;

public sealed class VenueStoredProcedureRepository
{
    public async Task<List<Venue>> GetAllVenuesAsync() => await ReadVenuesAsync("usp_Venue_GetAll");
    public async Task<int> InsertVenueAsync(Venue venue) => await WriteVenueAsync("usp_Venue_Insert", venue, false);
    public async Task<int> UpdateVenueAsync(Venue venue) => await WriteVenueAsync("usp_Venue_Update", venue, true);
    public async Task<int> DeleteVenueAsync(int venueId) => await ExecuteIdAsync("usp_Venue_Delete", "@VenueId", venueId);

    private static async Task<int> WriteVenueAsync(string procedureName, Venue venue, bool includeId)
    {
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                if (includeId) command.Parameters.AddWithValue("@VenueId", venue.VenueId);
                command.Parameters.AddWithValue("@VenueName", venue.VenueName);
                command.Parameters.AddWithValue("@Capacity", venue.Capacity);
                command.Parameters.AddWithValue("@Location", venue.Location);
                command.Parameters.AddWithValue("@BookingStatus", venue.BookingStatus);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }

    private static async Task<List<Venue>> ReadVenuesAsync(string procedureName, params SqlParameter[] parameters)
    {
        List<Venue> rows = new List<Venue>();
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddRange(parameters);
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync()) rows.Add(new Venue { VenueId = reader.GetInt32(reader.GetOrdinal("VenueId")), VenueName = reader.GetString(reader.GetOrdinal("VenueName")), Capacity = reader.GetInt32(reader.GetOrdinal("Capacity")), Location = reader.GetString(reader.GetOrdinal("Location")), BookingStatus = reader.GetString(reader.GetOrdinal("BookingStatus")) });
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
}
