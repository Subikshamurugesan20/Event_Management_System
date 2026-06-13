using System;
using System.Collections.Generic;
using EMS.Features.Bookings.Models;
using EMS.Infrastructure.Database;
using EMS.Infrastructure.StoredProcedures;

namespace EMS.Features.Bookings.Repositories;

public class BookingRepository
{
    private readonly BookingStoredProcedureRepository _storedProcedures = new BookingStoredProcedureRepository();

    public async Task<List<Booking>> GetAllAsync()
    {
        try
        {
            return await _storedProcedures.GetAllBookingsAsync();
        }
        catch
        {
            return DataStore.Bookings;
        }
    }

    public List<Booking> GetAll()
    {
        return GetAllAsync().GetAwaiter().GetResult();
    }
}
