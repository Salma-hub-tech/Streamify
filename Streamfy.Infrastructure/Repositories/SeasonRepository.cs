using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Domain.Entities;
using Streamfy.Infrastructure.Persistence;

namespace Streamfy.Infrastructure.Repositories;

public class SeasonRepository : ISeasonRepository
{
    private readonly AppDbContext _context;

    public SeasonRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Season season)
    {
        _context.Seasons.Add(season);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Season season)
    {
        _context.Seasons.Update(season);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Season season)
    {
        _context.Seasons.Remove(season);
        await _context.SaveChangesAsync();
    }

    public async Task<Season?> GetByIdAsync(int id)
    {
        return await _context.Seasons
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<List<Season>> GetAllAsync()
    {
        return await _context.Seasons
            .Where(s => !s.IsDeleted)
            .OrderBy(s => s.ContentId)
            .ThenBy(s => s.Number)
            .ToListAsync();
    }

    public async Task<List<Season>> GetByContentIdAsync(int contentId)
    {
        return await _context.Seasons
            .Where(s => s.ContentId == contentId)
            .OrderBy(s => s.Number)
            .ToListAsync();
    }

    public async Task<bool> SeasonNumberExistsAsync(int contentId, int number)
    {
        return await _context.Seasons
            .AnyAsync(s =>
                s.ContentId == contentId &&
                s.Number == number 
                );
    }
}