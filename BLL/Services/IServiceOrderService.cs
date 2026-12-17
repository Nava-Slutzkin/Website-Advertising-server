using DAL.data;

namespace BLL.Services;

public interface IServiceOrderService : IService<ServiceOrder>
{
    Task<List<ServiceOrder>> GetByUserAsync(int userId);
    Task<List<ServiceOrder>> GetByBusinessAsync(int businessId);
    Task<List<ServiceOrder>> GetByStatusAsync(string status);
}
