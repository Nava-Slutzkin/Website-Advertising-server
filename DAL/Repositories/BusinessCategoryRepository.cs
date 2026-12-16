using DAL.data;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class BusinessCategoryRepository : Repository<BusinessCategory>, IBusinessCategoryRepository
    {
        public BusinessCategoryRepository(AdvertisingContext context) : base(context) { }

        public override async Task<BusinessCategory?> GetByIdAsync(int id)
        {
            return await _set
                .Include(c => c.Businesses)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<BusinessCategory?> GetByNameAsync(string name)
        {
            return await _set.FirstOrDefaultAsync(c => c.Name == name);
        }
    }
}