using DAL.data;
using DAL.Repositories;

namespace BLL.Services;

public sealed class BusinessCategoryService : ServiceBase<BusinessCategory>, IBusinessCategoryService
{
    private readonly IBusinessCategoryRepository _repository;

    public BusinessCategoryService(IBusinessCategoryRepository repository) : base(repository) => _repository = repository;

    public Task<BusinessCategory?> GetByNameAsync(string name) => _repository.GetByNameAsync(name);
}
