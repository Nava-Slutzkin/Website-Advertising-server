using DAL.data;

namespace DAL.Repositories
{
    public interface IReviewRepository : IRepository<Review>
    {
        Task<List<Review>> GetByBusinessAsync(int businessId);
        Task<List<Review>> GetByUserAsync(int userId);
    }
}