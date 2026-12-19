using DAL.data;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class ReviewRepository : Repository<Review>, IReviewRepository
    {
        public ReviewRepository(AdvertisingContext context) : base(context) { }

        public override async Task<Review?> GetByIdAsync(int id)
        {
            return await _set
                .Include(r => r.User)
                .Include(r => r.Business)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public override async Task<List<Review>> GetAllAsync()
        {
            return await _set
                .Include(r => r.User)
                .Include(r => r.Business)
                .ToListAsync();
        }

        public async Task<List<Review>> GetByBusinessAsync(int businessId)
        {
            return await _set
                .Include(r => r.User)
                .Where(r => r.BusinessId == businessId)
                .ToListAsync();
        }

        public async Task<List<Review>> GetByUserAsync(int userId)
        {
            return await _set
                .Include(r => r.Business)
                .Include(r => r.User)
                .Where(r => r.UserId == userId)
                .ToListAsync();
        }
    }
}