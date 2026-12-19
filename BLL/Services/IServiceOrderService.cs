using DTO;

namespace BLL.Services;

public interface IServiceOrderService : IService<ServiceOrderDTO, ServiceOrderDTO>
{
    Task<List<ServiceOrderDTO>> GetByUserAsync(int userId);
    Task<List<ServiceOrderDTO>> GetByBusinessAsync(int businessId);
    Task<List<ServiceOrderDTO>> GetByStatusAsync(string status);
}
