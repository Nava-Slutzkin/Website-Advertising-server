using DTO;

namespace BLL.Services;

public interface IProjectCategoryService
{
    Task<List<ProjectCategoryDTO>> GetAllAsync();
    Task<ProjectCategoryDTO?> GetAsync(int projectId, int businessCategoryId);
    Task<ProjectCategoryDTO> AddAsync(ProjectCategoryDTO dto);
    Task<ProjectCategoryDTO?> UpdateAsync(ProjectCategoryDTO dto);
    Task<bool> DeleteAsync(int projectId, int businessCategoryId);
}
