using KeryxNews.Domain.Entities;

namespace KeryxNews.Application.Interfaces;

public interface IReportRepository : IRepository<Report>
{
    Task<IEnumerable<Report>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
}