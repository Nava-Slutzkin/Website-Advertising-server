using AutoMapper;
using DAL.data;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public sealed class BusinessCategoryService : ServiceBase<BusinessCategory, BusinessCategoryDTO, BusinessCategoryDTO>, IBusinessCategoryService
{
    private readonly IBusinessCategoryRepository _repository;

    public BusinessCategoryService(IBusinessCategoryRepository repository, IMapper mapper) : base(repository, mapper) => _repository = repository;

    public async Task<BusinessCategoryDTO?> GetByNameAsync(string name)
    {
        var category = await _repository.GetByNameAsync(name);
        return category is null ? null : Mapper.Map<BusinessCategoryDTO>(category);
    }
}
