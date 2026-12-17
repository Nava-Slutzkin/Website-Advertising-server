using DAL.data;

namespace BLL.Services;

public interface ILocationService : IService<Location>
{
    Task<List<Location>> GetByCityAsync(string city);
}
