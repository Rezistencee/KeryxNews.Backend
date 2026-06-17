using KeryxNews.Application.Interfaces;
using KeryxNews.Domain.Entities;
using KeryxNews.Infrastructure.Persistence.Mappers;
using KeryxNews.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace KeryxNews.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApiDbContext _context;
    
    public UserRepository(ApiDbContext dbContext)
    {
        _context = dbContext;
    }
    
    public async Task<IEnumerable<User>> GetAllAsync(
        int page, 
        int pageSize, 
        string? search = null,
        CancellationToken cancellationToken = default)
        {
            IQueryable<AppIdentityUser> query = _context.Users;

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(u =>
                    u.FullName.Contains(search) ||
                    u.Email.Contains(search));
            }

            var users = await query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return users.Select(u => u.ToDomain());
        }
    
    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        AppIdentityUser? identityUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        
        return identityUser?.ToDomain();
    }
    
    public async Task<IEnumerable<User>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        var users = await _context.Users
            .Where(u => ids.Contains(u.Id))
            .ToListAsync(ct);

        return users.Select(u => u.ToDomain());
    }
    
    public async Task<Dictionary<Guid, List<string>>> GetRolesForUsersAsync(IEnumerable<Guid> userIds, CancellationToken ct = default)
    {
        var result = await _context.UserRoles
            .Where(ur => userIds.Contains(ur.UserId))
            .Join(_context.Roles,
                ur => ur.RoleId,
                r => r.Id,
                (ur, r) => new { ur.UserId, RoleName = r.Name })
            .ToListAsync(ct);

        return result.GroupBy(x => x.UserId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x.RoleName).ToList());
    }
    
    public async Task<List<string>> GetRolesForUserAsync(Guid userId, CancellationToken ct = default)
    {
        return await _context.UserRoles
            .Where(ur => ur.UserId == userId)
            .Join(
                _context.Roles,
                ur => ur.RoleId,
                r => r.Id,
                (ur, r) => r.Name)
            .ToListAsync(ct);
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await _context.AddAsync(user.ToEntity(), cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        var targetEntity = await _context.Users.FirstOrDefaultAsync(u => u.Id == user.Id, cancellationToken);
        
        if (targetEntity is null)
            throw new Exception("User not found");
        
        targetEntity.Email = user.Email;
        targetEntity.FullName = user.FullName;
        targetEntity.AvatarUrl = user.AvatarUrl;
        targetEntity.BanReason = user.BanReason;

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(User user, CancellationToken cancellationToken = default)
    {
        var targetUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == user.Id, cancellationToken);

        if (targetUser == null)
            throw new Exception("User not found");

        _context.Users.Remove(targetUser);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<User?> FindByEmail(string email, CancellationToken cancellationToken = default)
    {
        var targetUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        
        return targetUser?.ToDomain();
    }

    public async Task<int> CountAsync(string? search = null, CancellationToken ct = default)
    {
        IQueryable<AppIdentityUser> query = _context.Users;

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(u =>
                u.FullName.Contains(search) ||
                u.Email.Contains(search));
        }

        return await query.CountAsync(ct);
    }
}