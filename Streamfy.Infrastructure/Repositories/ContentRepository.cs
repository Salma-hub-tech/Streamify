using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Domain.Entities;
using Streamfy.Infrastructure.Persistence;

namespace Streamfy.Infrastructure.Repositories;

public class ContentRepository : IContentRepository
{
    private readonly AppDbContext _context;

    public ContentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Content> AddAsync(Content content)
    {
        _context.Contents.Add(content);
        await _context.SaveChangesAsync();
        return content;
    }

    public async Task<List<Content>> GetAllAsync()
    {
        return await _context.Contents
    .Where(c => !c.IsDeleted)
    .ToListAsync();
    }

    public async Task<Content?> GetByIdAsync(int id)
    {
        return await _context.Contents
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task UpdateAsync(Content content)
    {
        _context.Contents.Update(content);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Content content)
    {
        content.SoftDelete();

        _context.Contents.Update(content);

        await _context.SaveChangesAsync();
    }

    public async Task<List<Content>> SearchAsync(string keyword)
    {
        return await _context.Contents
            .Where(c =>
                c.Title.Contains(keyword) ||
                c.Description.Contains(keyword))
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Contents
            .AnyAsync(c => c.Id == id && !c.IsDeleted);
    }
}