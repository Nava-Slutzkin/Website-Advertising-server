using DAL.data;
using DAL.Repositories;

namespace BLL.Services;

public sealed class ServiceOrderService : ServiceBase<ServiceOrder>, IServiceOrderService
{
    private readonly IServiceOrderRepository _repository;

    public ServiceOrderService(IServiceOrderRepository repository) : base(repository) => _repository = repository;

    public Task<List<ServiceOrder>> GetByUserAsync(int userId) => _repository.GetByUserAsync(userId);
    public Task<List<ServiceOrder>> GetByBusinessAsync(int businessId) => _repository.GetByBusinessAsync(businessId);
    public Task<List<ServiceOrder>> GetByStatusAsync(string status) => _repository.GetByStatusAsync(status);
}
