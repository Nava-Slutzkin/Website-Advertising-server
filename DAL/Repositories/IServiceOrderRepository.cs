using DAL.data;

namespace DAL.Repositories
{
    public interface IServiceOrderRepository : IRepository<ServiceOrder>
    {
        Task<List<ServiceOrder>> GetByUserAsync(int userId);
        Task<List<ServiceOrder>> GetByBusinessAsync(int businessId);
        Task<List<ServiceOrder>> GetByStatusAsync(string status);
    }
}