using DAL.data;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public sealed class ProjectCategoryRepository : Repository<ProjectCategory>, IProjectCategoryRepository
{
    public ProjectCategoryRepository(AdvertisingContext context) : base(context) { }

    public override async Task<ProjectCategory?> GetByIdAsync(int id)
    {
        return await _set
            .Include(pc => pc.Project)
            .Include(pc => pc.BusinessCategory)
            .FirstOrDefaultAsync(pc => pc.ProjectId == id);
    }

    public async Task<ProjectCategory?> GetAsync(int projectId, int businessCategoryId)
    {
        return await _set
            .Include(pc => pc.Project)
            .Include(pc => pc.BusinessCategory)
            .FirstOrDefaultAsync(pc => pc.ProjectId == projectId && pc.BusinessCategoryId == businessCategoryId);
    }

    public async Task<bool> DeleteAsync(int projectId, int businessCategoryId)
    {
        var item = await GetAsync(projectId, businessCategoryId);
        if (item is null)
            return false;

        _set.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }
}
