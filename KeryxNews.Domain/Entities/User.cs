namespace KeryxNews.Domain.Entities;

public class User : BaseAuditEntity
{
    public Guid Id { get; private set; }
    public string Email { get; private set; }
    public string FullName { get; private set; }
    public string AvatarUrl { get; private set; }
    public DateTime? BanUntil { get; set; }
    public string? BanReason { get; set; }
    
    public User(Guid id, string email, string fullName, string avatarUrl, DateTime timeOffset)
    {
        Id = id;
        Email = email;
        FullName = fullName;
        AvatarUrl = avatarUrl;
        CreatedAt = timeOffset;
    } 
    
    public User(string email, string fullName, string avatarUrl)
    {
        Email = email;
        FullName = fullName;
        AvatarUrl = avatarUrl;
        CreatedAt = DateTime.UtcNow;
    }

    public void ChangeProfile(string fullName, string avatarUrl)
    {
        FullName = fullName;
        AvatarUrl = avatarUrl;
    }
}