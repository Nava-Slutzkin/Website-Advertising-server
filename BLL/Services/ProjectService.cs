using AutoMapper;
using DAL.data;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public sealed class ProjectService : ServiceBase<Project, ProjectDTO, ProjectDTO>, IProjectService
{
    private readonly IProjectRepository _repository;

    public ProjectService(IProjectRepository repository, IMapper mapper) : base(repository, mapper) => _repository = repository;

    public async Task<List<ProjectDTO>> GetByCategoryAsync(int businessCategoryId) =>
        Mapper.Map<List<ProjectDTO>>(await _repository.GetByCategoryAsync(businessCategoryId));
}
