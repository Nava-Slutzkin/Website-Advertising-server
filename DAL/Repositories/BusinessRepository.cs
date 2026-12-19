using DAL.data;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class BusinessRepository : Repository<Business>, IBusinessRepository
    {
        public BusinessRepository(AdvertisingContext context) : base(context) { }

        public override async Task<Business?> GetByIdAsync(int id)
        {
            return await _set
                .Include(b => b.Category)
                .Include(b => b.Manager)
                .Include(b => b.Files)
                .Include(b => b.Reviews)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public override async Task<List<Business>> GetAllAsync()
        {
            return await _set
                .Include(b => b.Category)
                .Include(b => b.Files)
                .ToListAsync();
        }

        public async Task<List<Business>> GetByCategoryAsync(int categoryId)
        {
            return await _set
                .Include(b => b.Category)
                .Include(b => b.Files)
                .Where(b => b.CategoryId == categoryId)
                .ToListAsync();
        }

        public async Task<List<Business>> GetByCityAsync(string city)
        {
            return await _set
                .Include(b => b.Category)
                .Include(b => b.Files)
                .Where(b => b.City == city)
                .ToListAsync();
        }
    }
}