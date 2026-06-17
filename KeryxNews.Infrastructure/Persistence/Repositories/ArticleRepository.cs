using KeryxNews.Application.Enums;
using KeryxNews.Application.Interfaces;
using KeryxNews.Domain.Entities;
using KeryxNews.Domain.Enums;
using KeryxNews.Infrastructure.Persistence.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace KeryxNews.Infrastructure.Persistence.Repositories;

public class ArticleRepository : IArticleRepository
{
    private readonly ApiDbContext _context;
    private readonly TrendingSettings _settings;
    
    public ArticleRepository(ApiDbContext dbContext, IOptions<TrendingSettings> options)
    {
        _context = dbContext;
        _settings = options.Value;
    }
    
    public async Task<Article?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Articles.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Article>> GetAllAsync(
        int page,
        int pageSize,
        ArticleSortBy sortBy,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Articles
            .Where(a => a.Status == ArticleStatus.Approved);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(a =>
                a.Title.Contains(search));
        }

        query = sortBy switch
        {
            ArticleSortBy.Views =>
                query.OrderByDescending(a => a.Views),

            _ =>
                query.OrderByDescending(a => a.CreatedAt)
        };

        return await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Article article, CancellationToken cancellationToken = default)
    {
        await _context.AddAsync(article, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Article article, CancellationToken cancellationToken = default)
    {
        var exists = await _context.Articles
            .FirstOrDefaultAsync(a => a.Id == article.Id, cancellationToken);

        if (exists == null)
            throw new Exception("Article not found");

        _context.Articles.Update(article);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Article article, CancellationToken cancellationToken = default)
    {
        _context.Articles.Remove(article);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<Article>> GetByUserId(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Articles
            .Where(a => a.AuthorId == userId)
            .ToListAsync(cancellationToken);
    }
    
    public async Task<IEnumerable<Article>> GetTrendingAsync(int count, CancellationToken cancellationToken = default)
    {
        var weekAgo = DateTime.UtcNow.AddDays(-_settings.DaysWindow);
        
        return await _context.Articles
            .Where(a => a.Status == ArticleStatus.Approved &&
                        a.CreatedAt >= weekAgo)
            .GroupJoin(
                _context.Comments,
                a => a.Id,
                c => c.ArticleId,
                (article, comments) => new
                {
                    Article = article,
                    Rating = article.Views * _settings.ViewsWeight +
                             comments.Count() * _settings.CommentsWeight
                })
            .OrderByDescending(x => x.Rating)
            .Take(count)
            .Select(x => x.Article)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Article>> GetPendingAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Articles.Where(a => a.Status == ArticleStatus.PendingReview).ToListAsync(cancellationToken);
    }

    public async Task<int> CountAsync(string? search = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Articles
            .Where(a => a.Status == ArticleStatus.Approved);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(a =>
                a.Title.Contains(search) ||
                a.Content.Contains(search));
        }

        return await query.CountAsync(cancellationToken);
    }
}