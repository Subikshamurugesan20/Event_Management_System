using EMS.Features.Payments.Models;
using EMS.Infrastructure.Database;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EMS.Infrastructure.StoredProcedures;

public sealed class PaymentStoredProcedureRepository
{
    public async Task<List<Payment>> GetAllPaymentsAsync() => await ReadPaymentsAsync("usp_Payment_GetAll");

    public async Task<int> InsertPaymentAsync(Payment payment)
    {
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand("usp_Payment_Insert", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BookingId", payment.BookingId);
                command.Parameters.AddWithValue("@ClientName", payment.ClientName);
                command.Parameters.AddWithValue("@EventName", payment.EventName);
                command.Parameters.AddWithValue("@Amount", payment.Amount);
                command.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate);
                command.Parameters.AddWithValue("@Method", payment.Method);
                command.Parameters.AddWithValue("@TransactionId", payment.TransactionId);
                command.Parameters.AddWithValue("@Status", payment.Status);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }

    private static async Task<List<Payment>> ReadPaymentsAsync(string procedureName, params SqlParameter[] parameters)
    {
        List<Payment> rows = new List<Payment>();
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
                        rows.Add(new Payment { PaymentId = reader.GetInt32(reader.GetOrdinal("PaymentId")), BookingId = reader.GetInt32(reader.GetOrdinal("BookingId")), ClientName = reader.GetString(reader.GetOrdinal("ClientName")), EventName = reader.GetString(reader.GetOrdinal("EventName")), Amount = reader.GetDecimal(reader.GetOrdinal("Amount")), PaymentDate = reader.GetDateTime(reader.GetOrdinal("PaymentDate")), Method = reader.GetString(reader.GetOrdinal("Method")), TransactionId = reader.GetString(reader.GetOrdinal("TransactionId")), Status = reader.GetString(reader.GetOrdinal("Status")) });
                    }
                }
            }
        }
        return rows;
    }
}
