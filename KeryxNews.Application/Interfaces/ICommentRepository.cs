using KeryxNews.Domain.Entities;

namespace KeryxNews.Application.Interfaces;

public interface ICommentRepository : IRepository<Comment>
{
    Task<IEnumerable<Comment>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<Comment>> GetByArticleIdAsync(Guid articleId, CancellationToken ct = default);
    Task<IEnumerable<Comment>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<Dictionary<Guid, int>> GetCommentsCountByArticleIdsAsync(IEnumerable<Guid> articleIds, CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}