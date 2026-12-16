using DAL.data;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class ServiceOrderRepository : Repository<ServiceOrder>, IServiceOrderRepository
    {
        public ServiceOrderRepository(AdvertisingContext context) : base(context) { }

        public override async Task<ServiceOrder?> GetByIdAsync(int id)
        {
            return await _set
                .Include(s => s.Business)
                .Include(s => s.User)
                .Include(s => s.Location)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public override async Task<List<ServiceOrder>> GetAllAsync()
        {
            return await _set
                .Include(s => s.Business)
                .Include(s => s.User)
                .Include(s => s.Location)
                .ToListAsync();
        }

        public async Task<List<ServiceOrder>> GetByUserAsync(int userId)
        {
            return await _set
                .Include(s => s.Business)
                .Include(s => s.Location)
                .Where(s => s.UserId == userId)
                .ToListAsync();
        }

        public async Task<List<ServiceOrder>> GetByBusinessAsync(int businessId)
        {
            return await _set
                .Include(s => s.User)
                .Include(s => s.Location)
                .Where(s => s.BusinessId == businessId)
                .ToListAsync();
        }

        public async Task<List<ServiceOrder>> GetByStatusAsync(string status)
        {
            return await _set
                .Include(s => s.Business)
                .Where(s => s.Status == status)
                .ToListAsync();
        }
    }
}