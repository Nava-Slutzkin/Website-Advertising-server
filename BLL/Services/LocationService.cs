using AutoMapper;
using DAL.data;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public sealed class LocationService : ServiceBase<Location, LocationDTO, LocationDTO>, ILocationService
{
    private readonly ILocationRepository _repository;

    public LocationService(ILocationRepository repository, IMapper mapper) : base(repository, mapper) => _repository = repository;

    public async Task<List<LocationDTO>> GetByCityAsync(string city) =>
        Mapper.Map<List<LocationDTO>>(await _repository.GetByCityAsync(city));
}
