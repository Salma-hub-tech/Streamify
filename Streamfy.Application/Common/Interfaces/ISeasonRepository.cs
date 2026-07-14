using Streamfy.Domain.Entities;

namespace Streamfy.Application.Common.Interfaces;

public interface ISeasonRepository
{
    Task AddAsync(Season season);
    Task UpdateAsync(Season season);
    Task DeleteAsync(Season season);

    Task<Season?> GetByIdAsync(int id);

    Task<List<Season>> GetAllAsync();

    Task<List<Season>> GetByContentIdAsync(int contentId);
    Task<bool> SeasonNumberExistsAsync(int contentId, int number);
}