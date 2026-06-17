using KeryxNews.Application.Enums;
using KeryxNews.Domain.Entities;

namespace KeryxNews.Application.Interfaces;

public interface IArticleRepository : IRepository<Article>
{
    Task<IEnumerable<Article>> GetAllAsync(int page, int pageSize, ArticleSortBy sortBy,
        string? search = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<Article>> GetByUserId(Guid userId, CancellationToken ct = default);
    public Task<IEnumerable<Article>> GetTrendingAsync(int count, CancellationToken ct = default);
    public Task<IEnumerable<Article>> GetPendingAsync(CancellationToken ct = default);
    Task<int> CountAsync(string? search = null, CancellationToken cancellationToken = default);
}