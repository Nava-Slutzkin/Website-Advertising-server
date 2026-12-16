using DAL.data;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class ProjectRepository : Repository<Project>, IProjectRepository
    {
        public ProjectRepository(AdvertisingContext context) : base(context) { }

        public override async Task<Project?> GetByIdAsync(int id)
        {
            return await _set
                .Include(p => p.ProjectCategories)
                    .ThenInclude(pc => pc.BusinessCategory)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public override async Task<List<Project>> GetAllAsync()
        {
            return await _set
                .Include(p => p.ProjectCategories)
                    .ThenInclude(pc => pc.BusinessCategory)
                .ToListAsync();
        }

        public async Task<List<Project>> GetByCategoryAsync(int businessCategoryId)
        {
            return await _set
                .Include(p => p.ProjectCategories)
                .Where(p => p.ProjectCategories.Any(pc => pc.BusinessCategoryId == businessCategoryId))
                .ToListAsync();
        }
    }
}