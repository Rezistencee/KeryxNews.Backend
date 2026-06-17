using KeryxNews.Application.Interfaces;
using KeryxNews.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KeryxNews.Infrastructure.Persistence.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly ApiDbContext _context;
    
    public CommentRepository(ApiDbContext dbContext)
    {
        _context = dbContext;
    }
    
    public async Task<Comment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Comments.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Comment>> GetAllAsync(
        int page, 
        int pageSize, 
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.Comments
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Comment comment, CancellationToken cancellationToken = default)
    {
        await _context.Comments.AddAsync(comment, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAsync(Comment comment, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task DeleteAsync(Comment targetComment, CancellationToken cancellationToken = default)
    {
        _context.Comments.Remove(targetComment);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<Comment>> GetByArticleIdAsync(Guid articleId, CancellationToken ct = default)
    {
        return await _context.Comments
            .Where(c => c.ArticleId == articleId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(ct);
    }
    
    public async Task<IEnumerable<Comment>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return await _context.Comments
            .Where(c => c.AuthorId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<int> CountAsync(CancellationToken ct = default)
    {
        return await _context.Comments.CountAsync(ct);
    }

    public async Task<Dictionary<Guid, int>> GetCommentsCountByArticleIdsAsync(IEnumerable<Guid> articleIds, CancellationToken ct = default)
    {
        return await _context.Comments
            .Where(c => articleIds.Contains(c.ArticleId))
            .GroupBy(c => c.ArticleId)
            .Select(g => new { ArticleId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.ArticleId, x => x.Count, ct);
    }
}