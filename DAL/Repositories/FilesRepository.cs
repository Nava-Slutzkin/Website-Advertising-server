using DAL.data;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class FilesRepository : Repository<Files>, IFilesRepository
    {
        public FilesRepository(AdvertisingContext context) : base(context) { }

        public override async Task<Files?> GetByIdAsync(int id)
        {
            return await _set
                .Include(f => f.Business)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<List<Files>> GetByBusinessAsync(int businessId)
        {
            return await _set
                .Where(f => f.BusinessId == businessId)
                .ToListAsync();
        }
    }
}