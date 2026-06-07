namespace KeryxNews.Application.Interfaces;

public interface IUserModerationService
{
    Task BanAsync(Guid userId, string reason, DateTimeOffset? until);
    Task UnbanAsync(Guid userId);
    Task UpdateRolesAsync(Guid userId, List<string> roles);
}