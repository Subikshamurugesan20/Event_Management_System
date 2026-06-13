using System;
using System.Collections.Generic;
using EMS.Features.Bookings.Models;
using EMS.Features.Bookings.Repositories;

namespace EMS.Features.Bookings.Services;

public class BookingService
{
    private readonly BookingRepository _repository = new BookingRepository();
    public List<Booking> GetAllBookings()
    {
        return _repository.GetAll();
    }
}
