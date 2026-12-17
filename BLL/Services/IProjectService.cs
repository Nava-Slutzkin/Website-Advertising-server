using DAL.data;

namespace BLL.Services;

public interface IProjectService : IService<Project>
{
    Task<List<Project>> GetByCategoryAsync(int businessCategoryId);
}
