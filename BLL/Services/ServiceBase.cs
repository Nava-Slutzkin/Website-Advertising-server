using AutoMapper;
using DAL.Repositories;

namespace BLL.Services;

public abstract class ServiceBase<TEntity, TDto, TWriteDto> : IService<TDto, TWriteDto>
    where TEntity : class
    where TDto : class
    where TWriteDto : class
{
    protected readonly IRepository<TEntity> Repository;
    protected readonly IMapper Mapper;

    protected ServiceBase(IRepository<TEntity> repository, IMapper mapper)
    {
        Repository = repository;
        Mapper = mapper;
    }

    public virtual async Task<TDto?> GetByIdAsync(int id)
    {
        var entity = await Repository.GetByIdAsync(id);
        return entity is null ? null : Mapper.Map<TDto>(entity);
    }

    public virtual async Task<List<TDto>> GetAllAsync()
    {
        var entities = await Repository.GetAllAsync();
        return Mapper.Map<List<TDto>>(entities);
    }

    public virtual async Task<TDto> AddAsync(TWriteDto dto)
    {
        var entity = Mapper.Map<TEntity>(dto);
        var createdEntity = await Repository.AddAsync(entity);
        return Mapper.Map<TDto>(createdEntity);
    }

    public virtual async Task<TDto?> UpdateAsync(TWriteDto dto)
    {
        var entity = Mapper.Map<TEntity>(dto);
        var updatedEntity = await Repository.UpdateAsync(entity);
        return updatedEntity is null ? null : Mapper.Map<TDto>(updatedEntity);
    }

    public virtual Task<bool> DeleteAsync(int id) => Repository.DeleteAsync(id);
}
