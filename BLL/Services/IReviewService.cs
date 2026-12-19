using DTO;

namespace BLL.Services;

public interface IReviewService : IService<ReviewDTO, ReviewDTO>
{
    Task<List<ReviewDTO>> GetByBusinessAsync(int businessId);
    Task<List<ReviewDTO>> GetByUserAsync(int userId);
}
