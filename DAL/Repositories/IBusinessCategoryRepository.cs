using DAL.data;

namespace DAL.Repositories
{
    public interface IBusinessCategoryRepository : IRepository<BusinessCategory>
    {
        Task<BusinessCategory?> GetByNameAsync(string name);
    }
}