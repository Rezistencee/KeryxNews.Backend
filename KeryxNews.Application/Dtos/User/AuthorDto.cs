namespace KeryxNews.Application.Dtos.User;

public sealed class AuthorDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string AvatarUrl { get; set; }
}