using Streamfy.Domain.Entities;

namespace Streamfy.Application.Common.Interfaces;

public interface IEpisodeRepository
{
    Task AddAsync(Episode episode);

    Task UpdateAsync(Episode episode);

    Task<Episode?> GetByIdAsync(int id);

    Task<List<Episode>> GetAllAsync();

    Task<List<Episode>> GetBySeasonIdAsync(int seasonId);

    Task<bool> EpisodeNumberExistsAsync(int seasonId, int episodeNumber);
}