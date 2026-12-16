using DAL.data;

namespace DAL.Repositories
{
    public interface IProjectRepository : IRepository<Project>
    {
        Task<List<Project>> GetByCategoryAsync(int businessCategoryId);
    }
}