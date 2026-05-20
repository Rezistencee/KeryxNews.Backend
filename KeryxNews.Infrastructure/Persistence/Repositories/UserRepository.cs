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
        CancellationToken cancellationToken = default)
        {
            var users = await _context.Users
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
}