using KeryxNews.Application.Interfaces;
using KeryxNews.Infrastructure.Persistence.Mappers;
using KeryxNews.Infrastructure.Persistence.Models;
using Microsoft.AspNetCore.Identity;

namespace KeryxNews.Infrastructure.Persistence;

public class UserModerationService : IUserModerationService
{
    private readonly IUserRepository _userRepository;
    private readonly UserManager<AppIdentityUser> _userManager;

    public UserModerationService(IUserRepository userRepository, UserManager<AppIdentityUser> userManager)
    {
        _userRepository = userRepository;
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
        
        user.BanReason = reason;

        await _userManager.UpdateAsync(user);
        await _userManager.UpdateSecurityStampAsync(user);
        await _userRepository.UpdateAsync(user.ToDomain());
    }

    public async Task UnbanAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null)
            throw new Exception("User not found");

        await _userManager.SetLockoutEndDateAsync(user, null);

        await _userManager.UpdateAsync(user);
    }
    
    public async Task UpdateRolesAsync(Guid userId, List<string> roles)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null)
            throw new Exception("User not found");

        var currentRoles = await _userManager.GetRolesAsync(user);

        if (currentRoles.Any())
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);

            if (!removeResult.Succeeded)
                throw new Exception(string.Join(", ", removeResult.Errors.Select(e => e.Description)));
        }

        if (roles.Any())
        {
            var addResult = await _userManager.AddToRolesAsync(user, roles);

            if (!addResult.Succeeded)
                throw new Exception(string.Join(", ", addResult.Errors.Select(e => e.Description)));
        }

        await _userManager.UpdateSecurityStampAsync(user);
    }
}