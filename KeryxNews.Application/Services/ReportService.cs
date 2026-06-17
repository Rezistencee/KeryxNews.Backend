using KeryxNews.Application.Dtos.Report;
using KeryxNews.Application.Interfaces;
using KeryxNews.Domain.Entities;

namespace KeryxNews.Application.Services;

public class ReportService
{
    private readonly ICommentRepository _commentRepository;
    private readonly IUserRepository _userRepository;
    private readonly IReportRepository _reportRepository;
    private readonly ICurrentUserService _currentUserService;

    public ReportService(ICommentRepository commentRepository, IUserRepository userRepository,
        IReportRepository reportRepository, ICurrentUserService currentUserService)
    {
        _commentRepository = commentRepository;
        _userRepository = userRepository;
        _reportRepository = reportRepository;
        _currentUserService = currentUserService;
    }

    public async Task ReportUserAsync(Guid userId, string reason, CancellationToken ct = default)
    {
        var targetUser = await _userRepository.GetByIdAsync(userId, ct);

        if (targetUser == null)
            throw new Exception("User was not found!");

        var initiatorId = _currentUserService.UserId
                          ?? throw new UnauthorizedAccessException();

        Report newUserReport = new Report(initiatorId, userId, EntityType.User, reason);

        await _reportRepository.AddAsync(newUserReport, ct);
    }
    
    public async Task ReportCommentAsync(Guid commentId, string reason, CancellationToken ct = default)
    {
        var targetComment = await _commentRepository.GetByIdAsync(commentId, ct);

        if (targetComment == null)
            throw new Exception("Comment was not found!");

        var initiatorId = _currentUserService.UserId
                          ?? throw new UnauthorizedAccessException();

        Report newCommentReport = new Report(initiatorId, commentId, EntityType.Comment, reason);

        await _reportRepository.AddAsync(newCommentReport, ct);
    }
    
    public async Task<IEnumerable<ReportDto>> GetReportsAsync(CancellationToken ct = default)
    {
         var reports = (await _reportRepository.GetAllAsync(1, 1000, null, ct)).ToList();

        var reporterIds = reports
            .Select(r => r.ReporterId)
            .Distinct()
            .ToList();

        var reportedUserIds = reports
            .Where(r => r.TargetType == EntityType.User)
            .Select(r => r.TargetId)
            .Distinct()
            .ToList();

        var reportedCommentIds = reports
            .Where(r => r.TargetType == EntityType.Comment)
            .Select(r => r.TargetId)
            .Distinct()
            .ToList();

        var reporters = await _userRepository.GetByIdsAsync(reporterIds, ct);
        var reportedUsers = await _userRepository.GetByIdsAsync(reportedUserIds, ct);

        var reportedComments = new Dictionary<Guid, Comment>();

        foreach (var commentId in reportedCommentIds)
        {
            var comment = await _commentRepository.GetByIdAsync(commentId, ct);

            if (comment != null)
                reportedComments[comment.Id] = comment;
        }

        var reportersMap = reporters.ToDictionary(x => x.Id);
        var usersMap = reportedUsers.ToDictionary(x => x.Id);

        return reports.Select(r =>
        {
            reportersMap.TryGetValue(r.ReporterId, out var reporter);

            string targetName = "Unknown";

            if (r.TargetType == EntityType.User)
            {
                usersMap.TryGetValue(r.TargetId, out var user);

                targetName = user?.FullName ?? "Deleted user";
            }
            else if (r.TargetType == EntityType.Comment)
            {
                reportedComments.TryGetValue(r.TargetId, out var comment);

                targetName = comment?.Content.Length > 50
                    ? comment.Content[..50] + "..."
                    : comment?.Content ?? "Deleted comment";
            }

            return new ReportDto
            {
                Id = r.Id,
                ReporterName = reporter?.FullName ?? "Unknown",
                TargetId = r.TargetId,
                TargetType = r.TargetType.ToString(),
                TargetName = targetName,
                Reason = r.Reason,
                CreatedAt = r.CreatedAt
            };
        });
    }
}