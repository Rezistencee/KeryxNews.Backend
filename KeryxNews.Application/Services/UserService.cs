using KeryxNews.Application.Dtos;
using KeryxNews.Application.Interfaces;
using KeryxNews.Domain.Entities;

namespace KeryxNews.Application.Services;

public class UserService
{
    private readonly IUserRepository _userRepository;
    private readonly IArticleRepository _articleRepository;
    private readonly ICommentRepository _commentRepository;
    
    public UserService(IUserRepository userRepository, IArticleRepository articleRepository, ICommentRepository commentRepository)
    {
        _userRepository = userRepository;
        _articleRepository = articleRepository;
        _commentRepository = commentRepository;
    }

    public async Task<UserWithArticlesDto> GetUserWithArticlesById(Guid id, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(id, ct);
        
        if(user == null)
            throw new Exception("User not found");

        var userArticles = await _articleRepository.GetByUserId(id, ct);
        
        return new UserWithArticlesDto
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            AvatarUrl = user.AvatarUrl,
            CreatedAt = user.CreatedAt,
            Articles = userArticles.OrderByDescending(a => a.CreatedAt).ToList()
        };
    }
    
    public async Task<List<Comment>> GetUserCommentsById(Guid id, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(id, ct);

        if (user == null)
            throw new Exception("User not found");

        var comments = await _commentRepository.GetByUserIdAsync(id, ct);

        return comments
            .OrderByDescending(c => c.CreatedAt)
            .ToList();
    }
}