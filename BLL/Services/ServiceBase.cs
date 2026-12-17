using System.Reflection;
using DAL.Repositories;

namespace BLL.Services;

public abstract class ServiceBase<TEntity> : IService<TEntity> where TEntity : class, new()
{
    protected readonly IRepository<TEntity> Repository;

    protected ServiceBase(IRepository<TEntity> repository)
    {
        Repository = repository;
    }

    public virtual Task<TEntity?> GetByIdAsync(int id) => Repository.GetByIdAsync(id);

    public virtual Task<List<TEntity>> GetAllAsync() => Repository.GetAllAsync();

    public virtual Task<TEntity> AddAsync(TEntity entity) => Repository.AddAsync(entity);

    public virtual Task<TEntity?> UpdateAsync(TEntity entity) => Repository.UpdateAsync(entity);

    public virtual Task<bool> DeleteAsync(int id) => Repository.DeleteAsync(id);

    public virtual TDto ToDto<TDto>(TEntity entity) where TDto : new() => Map<TDto>(entity);

    public virtual TEntity ToEntity<TDto>(TDto dto) where TDto : new() => Map<TEntity>(dto);

    private static TTarget Map<TTarget>(object source) where TTarget : new()
    {
        var target = new TTarget();
        var sourceProperties = source.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var targetProperty in typeof(TTarget).GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!targetProperty.CanWrite)
                continue;

            var sourceProperty = sourceProperties.FirstOrDefault(p =>
                p.Name == targetProperty.Name && p.CanRead);

            if (sourceProperty is null)
                continue;

            var value = sourceProperty.GetValue(source);
            if (value is null)
            {
                if (!targetProperty.PropertyType.IsValueType || Nullable.GetUnderlyingType(targetProperty.PropertyType) is not null)
                    targetProperty.SetValue(target, null);
                continue;
            }

            if (targetProperty.PropertyType.IsAssignableFrom(sourceProperty.PropertyType))
            {
                targetProperty.SetValue(target, value);
                continue;
            }

            var targetType = Nullable.GetUnderlyingType(targetProperty.PropertyType) ?? targetProperty.PropertyType;
            var convertedValue = targetType.IsEnum
                ? Enum.Parse(targetType, value.ToString()!, true)
                : Convert.ChangeType(value, targetType);
            targetProperty.SetValue(target, convertedValue);
        }

        return target;
    }
}
