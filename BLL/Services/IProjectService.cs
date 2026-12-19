using DTO;

namespace BLL.Services;

public interface IProjectService : IService<ProjectDTO, ProjectDTO>
{
    Task<List<ProjectDTO>> GetByCategoryAsync(int businessCategoryId);
}
