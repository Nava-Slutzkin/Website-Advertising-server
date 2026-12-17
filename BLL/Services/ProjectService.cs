using DAL.data;
using DAL.Repositories;

namespace BLL.Services;

public sealed class ProjectService : ServiceBase<Project>, IProjectService
{
    private readonly IProjectRepository _repository;

    public ProjectService(IProjectRepository repository) : base(repository) => _repository = repository;

    public Task<List<Project>> GetByCategoryAsync(int businessCategoryId) => _repository.GetByCategoryAsync(businessCategoryId);
}
