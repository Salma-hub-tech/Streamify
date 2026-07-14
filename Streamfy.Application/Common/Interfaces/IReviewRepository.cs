using Streamfy.Domain.Entities;

namespace Streamfy.Application.Common.Interfaces;

public interface IReviewRepository
{
    Task AddAsync(Review review);

    Task UpdateAsync(Review review);
    Task DeleteAsync(Review review);

    Task<Review?> GetByIdAsync(int id);

    Task<List<Review>> GetByContentIdAsync(int contentId);

    Task<Review?> GetUserReviewAsync(Guid userId, int contentId);

    Task<double> GetAverageRatingAsync(int contentId);

    Task<int> GetTotalReviewsAsync(int contentId);

    Task<bool> HasUserReviewedAsync(Guid userId, int contentId);
}