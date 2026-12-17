using DAL.data;
using DAL.Repositories;

namespace BLL.Services;

public sealed class BusinessService : ServiceBase<Business>, IBusinessService
{
    private readonly IBusinessRepository _repository;

    public BusinessService(IBusinessRepository repository) : base(repository) => _repository = repository;

    public Task<List<Business>> GetByCategoryAsync(int categoryId) => _repository.GetByCategoryAsync(categoryId);
    public Task<List<Business>> GetByCityAsync(string city) => _repository.GetByCityAsync(city);
}
