using KeryxNews.Application.Interfaces;
using KeryxNews.Domain.Entities;

namespace KeryxNews.Application.Services;

public class CommentService
{
    private readonly IArticleRepository _articleRepository;
    private readonly ICommentRepository _commentRepository;
    private readonly ICurrentUserService _currentUserService;
    
    public CommentService(IArticleRepository articleRepository, ICommentRepository commentRepository, 
        ICurrentUserService currentUserService)
    {
        _articleRepository = articleRepository;
        _commentRepository = commentRepository;
        _currentUserService = currentUserService;
    }
    
    public async Task<Comment> CreateAsync(Guid articleId, string content, CancellationToken ct = default)
    {
        var article = await _articleRepository.GetByIdAsync(articleId, ct);

        if (article is null)
            throw new Exception("Article not found");

        var userId = _currentUserService.UserId;

        var comment = new Comment(articleId, userId.Value, content);

        await _commentRepository.AddAsync(comment, ct);

        return comment;
    }
}