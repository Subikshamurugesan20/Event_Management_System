using EMS.Features.Vendors.Models;
using EMS.Infrastructure.Database;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EMS.Infrastructure.StoredProcedures;

public sealed class VendorStoredProcedureRepository
{
    public async Task<List<Vendor>> GetAllVendorsAsync() => await ReadVendorsAsync("usp_Vendor_GetAll");
    public async Task<int> InsertVendorAsync(Vendor vendor) => await WriteVendorAsync("usp_Vendor_Insert", vendor, false);
    public async Task<int> UpdateVendorAsync(Vendor vendor) => await WriteVendorAsync("usp_Vendor_Update", vendor, true);
    public async Task<int> DeleteVendorAsync(int vendorId) => await ExecuteIdAsync("usp_Vendor_Delete", "@VendorId", vendorId);

    private static async Task<int> WriteVendorAsync(string procedureName, Vendor vendor, bool includeId)
    {
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                if (includeId) command.Parameters.AddWithValue("@VendorId", vendor.VendorId);
                command.Parameters.AddWithValue("@VendorName", vendor.VendorName);
                command.Parameters.AddWithValue("@ServiceType", vendor.ServiceType);
                command.Parameters.AddWithValue("@ContactNumber", vendor.ContactNumber);
                command.Parameters.AddWithValue("@Charge", vendor.Charge);
                command.Parameters.AddWithValue("@AvailabilityStatus", vendor.AvailabilityStatus);
                return await command.ExecuteNonQueryAsync();
            }
        }
    }

    private static async Task<List<Vendor>> ReadVendorsAsync(string procedureName, params SqlParameter[] parameters)
    {
        List<Vendor> rows = new List<Vendor>();
        using (SqlConnection connection = DatabaseConnection.GetConnection())
        {
            await connection.OpenAsync();
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddRange(parameters);
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync()) rows.Add(new Vendor { VendorId = reader.GetInt32(reader.GetOrdinal("VendorId")), VendorName = reader.GetString(reader.GetOrdinal("VendorName")), ServiceType = reader.GetString(reader.GetOrdinal("ServiceType")), ContactNumber = reader.GetString(reader.GetOrdinal("ContactNumber")), Charge = reader.GetDecimal(reader.GetOrdinal("Charge")), AvailabilityStatus = reader.GetString(reader.GetOrdinal("AvailabilityStatus")) });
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
