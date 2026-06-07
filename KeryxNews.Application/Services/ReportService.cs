using KeryxNews.Application.Interfaces;
using KeryxNews.Domain.Entities;

namespace KeryxNews.Application.Services;

public class ReportService
{
    private readonly ICommentRepository _commentRepository;
    private readonly IUserRepository _userRepository;
    private readonly IRepository<Report> _reportRepository;
    private readonly ICurrentUserService _currentUserService;

    public ReportService(ICommentRepository commentRepository, IUserRepository userRepository,
        IRepository<Report> reportRepository, ICurrentUserService currentUserService)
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
}