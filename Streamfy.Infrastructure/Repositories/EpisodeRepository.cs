using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Domain.Entities;
using Streamfy.Infrastructure.Persistence;

namespace Streamfy.Infrastructure.Repositories;

public class EpisodeRepository : IEpisodeRepository
{
    private readonly AppDbContext _context;

    public EpisodeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Episode episode)
    {
        _context.Episodes.Add(episode);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Episode episode)
    {
        _context.Episodes.Update(episode);
        await _context.SaveChangesAsync();
    }

    public async Task<Episode?> GetByIdAsync(int id)
    {
        return await _context.Episodes
            .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
    }

    public async Task<List<Episode>> GetAllAsync()
    {
        return await _context.Episodes
            .Where(e => !e.IsDeleted)
            .ToListAsync();
    }

    public async Task<List<Episode>> GetBySeasonIdAsync(int seasonId)
    {
        return await _context.Episodes
            .Where(e => e.SeasonId == seasonId && !e.IsDeleted)
            .OrderBy(e => e.EpisodeNumber)
            .ToListAsync();
    }

    public async Task<bool> EpisodeNumberExistsAsync(int seasonId, int episodeNumber)
    {
        return await _context.Episodes.AnyAsync(e =>
            e.SeasonId == seasonId &&
            e.EpisodeNumber == episodeNumber &&
            !e.IsDeleted);
    }
}