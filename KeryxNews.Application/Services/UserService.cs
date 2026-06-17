using KeryxNews.Application.Dtos;
using KeryxNews.Application.Dtos.Pagination;
using KeryxNews.Application.Dtos.User;
using KeryxNews.Application.Interfaces;
using KeryxNews.Domain.Entities;

namespace KeryxNews.Application.Services;

public class UserService
{
    private readonly IUserRepository _userRepository;
    private readonly IArticleRepository _articleRepository;
    private readonly ICommentRepository _commentRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserModerationService _moderationService;
    
    public UserService(IUserRepository userRepository, IArticleRepository articleRepository, 
        ICommentRepository commentRepository , ICurrentUserService currentUserService, IUserModerationService moderationService)
    {
        _userRepository = userRepository;
        _articleRepository = articleRepository;
        _commentRepository = commentRepository;
        _currentUserService = currentUserService;
        _moderationService = moderationService;
    }

    public async Task<PageResponseDto<UserDto>> GetAll(int page, int pageSize, string search, CancellationToken ct = default)
    {
        var users = (await _userRepository.GetAllAsync(page, pageSize, search, ct)).ToList();

        var userIds = users.Select(u => u.Id).ToList();

        var rolesDict = await _userRepository.GetRolesForUsersAsync(userIds, ct);

        var total = await _userRepository.CountAsync(search, ct);

        var items = users.Select(u => new UserDto
        {
            Id = u.Id,
            Email = u.Email,
            FullName = u.FullName,
            AvatarUrl = u.AvatarUrl,
            CreatedAt = u.CreatedAt,
            BanUntil = u.BanUntil,
            Roles = rolesDict.TryGetValue(u.Id, out var roles)
                ? roles
                : new List<string>()
        });

        return new PageResponseDto<UserDto>
        {
            Items = items,
            Meta = new PaginationMetaDto
            {
                Page = page,
                Limit = pageSize,
                Total = total
            }
        };
    }

    public async Task<UserWithArticlesDto> GetUserWithArticlesById(Guid id, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(id, ct);
        
        if(user == null)
            throw new Exception("User not found");
        
        var roles = await _userRepository.GetRolesForUserAsync(id, ct);
        var userArticles = await _articleRepository.GetByUserId(id, ct);
        
        return new UserWithArticlesDto
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            AvatarUrl = user.AvatarUrl,
            CreatedAt = user.CreatedAt,
            Roles = roles,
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

    public async Task ChangeProfile(ChangeProfileRequest request, CancellationToken ct = default)
    {
        var userId = _currentUserService.UserId;

        if (userId == null)
            throw new UnauthorizedAccessException();

        var user = await _userRepository.GetByIdAsync(userId.Value, ct);

        if (user == null)
            throw new Exception("User not found");

        user.ChangeProfile(request.FullName, request.AvatarUrl);

        await _userRepository.UpdateAsync(user, ct);
    }
    
    public async Task DeleteUser(Guid id, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(id, ct);

        if (user == null)
            throw new Exception("User not found");

        await _userRepository.DeleteAsync(user, ct);
    }

    public async Task BanUser(Guid id, string reason, DateTimeOffset? until)
    {
        await _moderationService.BanAsync(id, reason, until);
    }

    public async Task UnbanUser(Guid id)
    {
        await _moderationService.UnbanAsync(id);
    }
    
    public async Task UpdateUserRoles(Guid userId, List<string> roles)
    {
        await _moderationService.UpdateRolesAsync(userId, roles);
    }
}