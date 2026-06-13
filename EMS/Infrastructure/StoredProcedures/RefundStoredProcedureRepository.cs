using EMS.Features.Refunds.Models;
using EMS.Infrastructure.Database;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EMS.Infrastructure.StoredProcedures;

public sealed class RefundStoredProcedureRepository
{
    public async Task<List<RefundRequest>> GetAllRefundsAsync() => await ReadRefundsAsync("usp_Refund_GetAll");
    public async Task<int> InsertRefundAsync(RefundRequest refund)
    {
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand("usp_Refund_Insert", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BookingId", refund.BookingId);
                command.Parameters.AddWithValue("@ClientName", refund.ClientName);
                command.Parameters.AddWithValue("@EventName", refund.EventName);
                command.Parameters.AddWithValue("@RefundAmount", refund.RefundAmount);
                command.Parameters.AddWithValue("@Reason", refund.Reason);
                command.Parameters.AddWithValue("@RequestDate", refund.RequestDate);
                command.Parameters.AddWithValue("@Status", refund.Status);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }
    public async Task<int> UpdateRefundStatusAsync(int refundId, string status)
    {
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand("usp_Refund_UpdateStatus", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@RefundId", refundId);
                command.Parameters.AddWithValue("@Status", status);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }
    private static async Task<List<RefundRequest>> ReadRefundsAsync(string procedureName, params SqlParameter[] parameters)
    {
        List<RefundRequest> rows = new List<RefundRequest>();
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddRange(parameters);
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync()) rows.Add(new RefundRequest { RefundId = reader.GetInt32(reader.GetOrdinal("RefundId")), BookingId = reader.GetInt32(reader.GetOrdinal("BookingId")), ClientName = reader.GetString(reader.GetOrdinal("ClientName")), EventName = reader.GetString(reader.GetOrdinal("EventName")), RefundAmount = reader.GetDecimal(reader.GetOrdinal("RefundAmount")), Reason = reader.GetString(reader.GetOrdinal("Reason")), RequestDate = reader.GetDateTime(reader.GetOrdinal("RequestDate")), Status = reader.GetString(reader.GetOrdinal("Status")) });
                }
            }
        }
        return rows;
    }
}
