using DAL.data;

namespace DAL.Repositories;

public interface IProjectCategoryRepository
{
    Task<List<ProjectCategory>> GetAllAsync();
    Task<ProjectCategory?> GetAsync(int projectId, int businessCategoryId);
    Task<ProjectCategory> AddAsync(ProjectCategory item);
    Task<ProjectCategory?> UpdateAsync(ProjectCategory item);
    Task<bool> DeleteAsync(int projectId, int businessCategoryId);
}
