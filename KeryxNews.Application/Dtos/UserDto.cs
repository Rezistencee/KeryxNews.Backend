namespace KeryxNews.Application.Dtos;

public sealed class UserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    public string FullName { get; set; }
    public string AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<string> Roles { get; set; } = new();
    public DateTime? BanUntil { get; set; }
}