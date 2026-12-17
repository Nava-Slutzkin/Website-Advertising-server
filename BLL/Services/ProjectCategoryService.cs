using DAL.data;
using DAL.Repositories;

namespace BLL.Services;

public sealed class ProjectCategoryService : ServiceBase<ProjectCategory>, IProjectCategoryService
{
    private readonly IProjectCategoryRepository _repository;

    public ProjectCategoryService(IProjectCategoryRepository repository) : base(repository) => _repository = repository;

    public Task<ProjectCategory?> GetAsync(int projectId, int businessCategoryId) => _repository.GetAsync(projectId, businessCategoryId);
    public Task<bool> DeleteAsync(int projectId, int businessCategoryId) => _repository.DeleteAsync(projectId, businessCategoryId);
}
