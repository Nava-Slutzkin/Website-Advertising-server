using DAL.data;

namespace DAL.Repositories
{
    public interface ILocationRepository : IRepository<Location>
    {
        Task<List<Location>> GetByCityAsync(string city);
    }
}