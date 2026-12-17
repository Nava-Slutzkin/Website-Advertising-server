using DAL.data;

namespace BLL.Services;

public interface IReviewService : IService<Review>
{
    Task<List<Review>> GetByBusinessAsync(int businessId);
    Task<List<Review>> GetByUserAsync(int userId);
}
