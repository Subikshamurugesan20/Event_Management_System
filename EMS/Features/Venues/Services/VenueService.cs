using EMS.Features.Venues.Models;
using EMS.Features.Venues.Repositories;

namespace EMS.Features.Venues.Services;

public class VenueService
{
    private readonly VenueRepository _repository = new VenueRepository();
    public List<Venue> GetAllVenues()
    {
        return _repository.GetAll();
    }
}
