using DTO;

namespace BLL.Services;

public interface ILocationService : IService<LocationDTO, LocationDTO>
{
    Task<List<LocationDTO>> GetByCityAsync(string city);
}
