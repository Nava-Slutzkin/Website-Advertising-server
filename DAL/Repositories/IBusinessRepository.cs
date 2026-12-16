using DAL.data;

namespace DAL.Repositories
{
    public interface IBusinessRepository : IRepository<Business>
    {
        Task<List<Business>> GetByCategoryAsync(int categoryId);
        Task<List<Business>> GetByCityAsync(string city);
    }
}