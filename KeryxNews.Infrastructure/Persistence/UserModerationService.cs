using KeryxNews.Application.Interfaces;
using KeryxNews.Infrastructure.Persistence.Models;
using Microsoft.AspNetCore.Identity;

namespace KeryxNews.Infrastructure.Persistence;

public class UserModerationService : IUserModerationService
{
    private readonly UserManager<AppIdentityUser> _userManager;

    public UserModerationService(UserManager<AppIdentityUser> userManager)
    {
        _userManager = userManager;
    }
    
    public async Task BanAsync(Guid userId, string reason, DateTimeOffset? until)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        
        if (user == null)
            throw new Exception("User not found");
        
        await _userManager.SetLockoutEnabledAsync(user, true);

        await _userManager.SetLockoutEndDateAsync(
            user,
            until ?? DateTimeOffset.MaxValue
        );

        await _userManager.UpdateAsync(user);
        await _userManager.UpdateSecurityStampAsync(user);
    }

    public async Task UnbanAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null)
            throw new Exception("User not found");

        await _userManager.SetLockoutEndDateAsync(user, null);

        await _userManager.UpdateAsync(user);
    }
}