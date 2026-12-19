using AutoMapper;
using DAL.data;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public sealed class ProjectCategoryService : IProjectCategoryService
{
    private readonly IProjectCategoryRepository _repository;
    private readonly IMapper _mapper;

    public ProjectCategoryService(IProjectCategoryRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ProjectCategoryDTO>> GetAllAsync() =>
        _mapper.Map<List<ProjectCategoryDTO>>(await _repository.GetAllAsync());

    public async Task<ProjectCategoryDTO?> GetAsync(int projectId, int businessCategoryId)
    {
        var projectCategory = await _repository.GetAsync(projectId, businessCategoryId);
        return projectCategory is null ? null : _mapper.Map<ProjectCategoryDTO>(projectCategory);
    }

    public async Task<ProjectCategoryDTO> AddAsync(ProjectCategoryDTO dto)
    {
        var projectCategory = _mapper.Map<ProjectCategory>(dto);
        var createdProjectCategory = await _repository.AddAsync(projectCategory);
        return _mapper.Map<ProjectCategoryDTO>(createdProjectCategory);
    }

    public async Task<ProjectCategoryDTO?> UpdateAsync(ProjectCategoryDTO dto)
    {
        var projectCategory = _mapper.Map<ProjectCategory>(dto);
        var updatedProjectCategory = await _repository.UpdateAsync(projectCategory);
        return updatedProjectCategory is null ? null : _mapper.Map<ProjectCategoryDTO>(updatedProjectCategory);
    }

    public Task<bool> DeleteAsync(int projectId, int businessCategoryId) => _repository.DeleteAsync(projectId, businessCategoryId);
}
