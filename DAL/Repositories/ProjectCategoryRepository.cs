using DAL.data;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public sealed class ProjectCategoryRepository : IProjectCategoryRepository
{
    private readonly AdvertisingContext _context;
    private readonly DbSet<ProjectCategory> _set;

    public ProjectCategoryRepository(AdvertisingContext context)
    {
        _context = context;
        _set = context.Set<ProjectCategory>();
    }

    public async Task<List<ProjectCategory>> GetAllAsync()
    {
        return await _set.ToListAsync();
    }

    public async Task<ProjectCategory?> GetAsync(int projectId, int businessCategoryId)
    {
        return await _set
            .FirstOrDefaultAsync(pc => pc.ProjectId == projectId && pc.BusinessCategoryId == businessCategoryId);
    }

    public async Task<ProjectCategory> AddAsync(ProjectCategory item)
    {
        await _set.AddAsync(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<ProjectCategory?> UpdateAsync(ProjectCategory item)
    {
        var existingItem = await GetAsync(item.ProjectId, item.BusinessCategoryId);
        if (existingItem is null)
            return null;

        _context.Entry(existingItem).CurrentValues.SetValues(item);
        await _context.SaveChangesAsync();
        return existingItem;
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
