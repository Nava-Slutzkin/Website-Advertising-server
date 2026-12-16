using DAL.data;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class LocationRepository : Repository<Location>, ILocationRepository
    {
        public LocationRepository(AdvertisingContext context) : base(context) { }

        public async Task<List<Location>> GetByCityAsync(string city)
        {
            return await _set.Where(l => l.City == city).ToListAsync();
        }
    }
}