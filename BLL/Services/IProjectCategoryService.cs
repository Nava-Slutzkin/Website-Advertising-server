using DAL.data;

namespace BLL.Services;

public interface IProjectCategoryService : IService<ProjectCategory>
{
    Task<ProjectCategory?> GetAsync(int projectId, int businessCategoryId);
    Task<bool> DeleteAsync(int projectId, int businessCategoryId);
}
