using DAL.data;
using DAL.Repositories;

namespace BLL.Services;

public sealed class LocationService : ServiceBase<Location>, ILocationService
{
    private readonly ILocationRepository _repository;

    public LocationService(ILocationRepository repository) : base(repository) => _repository = repository;

    public Task<List<Location>> GetByCityAsync(string city) => _repository.GetByCityAsync(city);
}
