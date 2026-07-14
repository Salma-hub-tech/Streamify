using Streamfy.Domain.Entities;

namespace Streamfy.Application.Common.Interfaces;

public interface IContentRepository
{
    Task<Content> AddAsync(Content content);
    Task<Content?> GetByIdAsync(int id);
    Task<List<Content>> GetAllAsync();
    Task UpdateAsync(Content content);
    Task DeleteAsync(Content content);
    Task<List<Content>> SearchAsync(string keyword);

    Task<bool> ExistsAsync(int id);
}