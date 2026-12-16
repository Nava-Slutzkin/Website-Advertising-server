namespace DAL.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task<T> AddAsync(T item);
        Task<T?> UpdateAsync(T item);
        Task<bool> DeleteAsync(int id);
    }
}