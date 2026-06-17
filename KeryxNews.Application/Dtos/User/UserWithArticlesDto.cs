namespace KeryxNews.Application.Dtos.User;

public class UserWithArticlesDto
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    public string FullName { get; set; }
    public string AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<string> Roles { get; set; }

    public List<Domain.Entities.Article> Articles { get; set; } = new();
}