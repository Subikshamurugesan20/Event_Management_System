using EMS.Features.Bookings.Models;
using EMS.Infrastructure.Database;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EMS.Infrastructure.StoredProcedures;

public sealed class BookingStoredProcedureRepository
{
    public async Task<List<Booking>> GetAllBookingsAsync() => await ReadBookingsAsync("usp_Booking_GetAll");
    public async Task<Booking?> GetBookingByIdAsync(int bookingId)
    {
        List<Booking> bookings = await ReadBookingsAsync("usp_Booking_GetById", new SqlParameter("@BookingId", bookingId));
        return bookings.Count == 0 ? null : bookings[0];
    }
    public async Task<int> InsertBookingAsync(Booking booking) => await WriteBookingAsync("usp_Booking_Insert", booking, false);
    public async Task<int> UpdateBookingAsync(Booking booking) => await WriteBookingAsync("usp_Booking_Update", booking, true);
    public async Task<int> DeleteBookingAsync(int bookingId) => await ExecuteIdAsync("usp_Booking_Delete", "@BookingId", bookingId);

    private static async Task<int> WriteBookingAsync(string procedureName, Booking booking, bool includeId)
    {
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                if (includeId) command.Parameters.AddWithValue("@BookingId", booking.BookingId);
                command.Parameters.AddWithValue("@ClientId", booking.ClientId);
                command.Parameters.AddWithValue("@EventId", booking.EventId);
                command.Parameters.AddWithValue("@VenueId", booking.VenueId);
                command.Parameters.AddWithValue("@ClientName", booking.ClientName);
                command.Parameters.AddWithValue("@EventName", booking.EventName);
                command.Parameters.AddWithValue("@EventCategory", booking.EventCategory);
                command.Parameters.AddWithValue("@BookingDate", booking.BookingDate);
                command.Parameters.AddWithValue("@EventDate", booking.EventDate);
                command.Parameters.AddWithValue("@VenueName", booking.VenueName);
                command.Parameters.AddWithValue("@Guests", booking.Guests);
                command.Parameters.AddWithValue("@Hours", booking.Hours);
                command.Parameters.AddWithValue("@HourlyRate", booking.HourlyRate);
                command.Parameters.AddWithValue("@GstPercentage", booking.GstPercentage);
                command.Parameters.AddWithValue("@BaseAmount", booking.BaseAmount);
                command.Parameters.AddWithValue("@GstAmount", booking.GstAmount);
                command.Parameters.AddWithValue("@GrandTotal", booking.GrandTotal);
                command.Parameters.AddWithValue("@AdvancePaid", booking.AdvancePaid);
                command.Parameters.AddWithValue("@RemainingAmount", booking.RemainingAmount);
                command.Parameters.AddWithValue("@PaymentType", booking.PaymentType);
                command.Parameters.AddWithValue("@SpecialRequest", booking.SpecialRequest);
                command.Parameters.AddWithValue("@Status", booking.Status);
                command.Parameters.AddWithValue("@PaymentStatus", booking.PaymentStatus);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }

    private static async Task<List<Booking>> ReadBookingsAsync(string procedureName, params SqlParameter[] parameters)
    {
        List<Booking> rows = new List<Booking>();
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

    private static Booking Map(SqlDataReader reader)
    {
        return new Booking
        {
            BookingId = reader.GetInt32(reader.GetOrdinal("BookingId")),
            ClientId = reader.GetInt32(reader.GetOrdinal("ClientId")),
            EventId = reader.IsDBNull(reader.GetOrdinal("EventId")) ? 0 : reader.GetInt32(reader.GetOrdinal("EventId")),
            VenueId = reader.IsDBNull(reader.GetOrdinal("VenueId")) ? 0 : reader.GetInt32(reader.GetOrdinal("VenueId")),
            ClientName = reader.GetString(reader.GetOrdinal("ClientName")),
            EventName = reader.GetString(reader.GetOrdinal("EventName")),
            EventCategory = reader.GetString(reader.GetOrdinal("EventCategory")),
            BookingDate = reader.GetDateTime(reader.GetOrdinal("BookingDate")),
            EventDate = reader.GetDateTime(reader.GetOrdinal("EventDate")),
            VenueName = reader.GetString(reader.GetOrdinal("VenueName")),
            Guests = reader.GetInt32(reader.GetOrdinal("Guests")),
            Hours = reader.GetInt32(reader.GetOrdinal("Hours")),
            HourlyRate = reader.GetDecimal(reader.GetOrdinal("HourlyRate")),
            GstPercentage = reader.GetDecimal(reader.GetOrdinal("GstPercentage")),
            BaseAmount = reader.GetDecimal(reader.GetOrdinal("BaseAmount")),
            GstAmount = reader.GetDecimal(reader.GetOrdinal("GstAmount")),
            GrandTotal = reader.GetDecimal(reader.GetOrdinal("GrandTotal")),
            AdvancePaid = reader.GetDecimal(reader.GetOrdinal("AdvancePaid")),
            RemainingAmount = reader.GetDecimal(reader.GetOrdinal("RemainingAmount")),
            PaymentType = reader.GetString(reader.GetOrdinal("PaymentType")),
            SpecialRequest = reader.GetString(reader.GetOrdinal("SpecialRequest")),
            Status = reader.GetString(reader.GetOrdinal("Status")),
            PaymentStatus = reader.GetString(reader.GetOrdinal("PaymentStatus"))
        };
    }
}
