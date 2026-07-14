using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Domain.Entities;
using Streamfy.Infrastructure.Persistence;

namespace Streamfy.Infrastructure.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly AppDbContext _context;

    public ReviewRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Review review)
    {
        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Review review)
    {
        _context.Reviews.Update(review);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Review review)
    {
        _context.Reviews.Update(review);
        await _context.SaveChangesAsync();
    }

    public async Task<Review?> GetByIdAsync(int id)
    {
        return await _context.Reviews
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
    }

    public async Task<List<Review>> GetByContentIdAsync(int contentId)
    {
        return await _context.Reviews
            .Where(x => x.ContentId == contentId && !x.IsDeleted)
            .ToListAsync();
    }

    public async Task<Review?> GetUserReviewAsync(Guid userId, int contentId)
    {
        return await _context.Reviews
            .FirstOrDefaultAsync(x =>
                x.UserId == userId &&
                x.ContentId == contentId &&
                !x.IsDeleted);
    }

    public async Task<double> GetAverageRatingAsync(int contentId)
    {
        return await _context.Reviews
            .Where(x => x.ContentId == contentId && !x.IsDeleted)
            .AverageAsync(x => (double?)x.Rating) ?? 0;
    }

    public async Task<int> GetTotalReviewsAsync(int contentId)
    {
        return await _context.Reviews
            .CountAsync(x => x.ContentId == contentId && !x.IsDeleted);
    }

    public async Task<bool> HasUserReviewedAsync(Guid userId, int contentId)
    {
        return await _context.Reviews.AnyAsync(x =>
            x.UserId == userId &&
            x.ContentId == contentId &&
            !x.IsDeleted);
    }
}