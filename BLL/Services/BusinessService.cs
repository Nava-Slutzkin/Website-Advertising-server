using AutoMapper;
using DAL.data;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public sealed class BusinessService : ServiceBase<Business, BusinessDTO, BusinessDTO>, IBusinessService
{
    private readonly IBusinessRepository _repository;

    public BusinessService(IBusinessRepository repository, IMapper mapper) : base(repository, mapper) => _repository = repository;

    public async Task<List<BusinessDTO>> GetByCategoryAsync(int categoryId) =>
        Mapper.Map<List<BusinessDTO>>(await _repository.GetByCategoryAsync(categoryId));

    public async Task<List<BusinessDTO>> GetByCityAsync(string city) =>
        Mapper.Map<List<BusinessDTO>>(await _repository.GetByCityAsync(city));
}
