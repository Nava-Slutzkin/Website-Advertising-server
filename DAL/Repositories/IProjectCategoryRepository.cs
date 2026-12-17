using DAL.data;

namespace DAL.Repositories;

public interface IProjectCategoryRepository : IRepository<ProjectCategory>
{
    Task<ProjectCategory?> GetAsync(int projectId, int businessCategoryId);
    Task<bool> DeleteAsync(int projectId, int businessCategoryId);
}
