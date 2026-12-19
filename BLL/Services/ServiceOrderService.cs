using AutoMapper;
using DAL.data;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public sealed class ServiceOrderService : ServiceBase<ServiceOrder, ServiceOrderDTO, ServiceOrderDTO>, IServiceOrderService
{
    private readonly IServiceOrderRepository _repository;

    public ServiceOrderService(IServiceOrderRepository repository, IMapper mapper) : base(repository, mapper) => _repository = repository;

    public async Task<List<ServiceOrderDTO>> GetByUserAsync(int userId) =>
        Mapper.Map<List<ServiceOrderDTO>>(await _repository.GetByUserAsync(userId));

    public async Task<List<ServiceOrderDTO>> GetByBusinessAsync(int businessId) =>
        Mapper.Map<List<ServiceOrderDTO>>(await _repository.GetByBusinessAsync(businessId));

    public async Task<List<ServiceOrderDTO>> GetByStatusAsync(string status) =>
        Mapper.Map<List<ServiceOrderDTO>>(await _repository.GetByStatusAsync(status));
}
