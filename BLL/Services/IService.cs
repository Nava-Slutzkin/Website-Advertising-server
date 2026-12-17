namespace BLL.Services;

public interface IService<TEntity> where TEntity : class
{
    Task<TEntity?> GetByIdAsync(int id);
    Task<List<TEntity>> GetAllAsync();
    Task<TEntity> AddAsync(TEntity entity);
    Task<TEntity?> UpdateAsync(TEntity entity);
    Task<bool> DeleteAsync(int id);
    TDto ToDto<TDto>(TEntity entity) where TDto : new();
    TEntity ToEntity<TDto>(TDto dto) where TDto : new();
}
