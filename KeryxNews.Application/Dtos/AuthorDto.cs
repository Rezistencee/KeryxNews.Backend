namespace KeryxNews.Application.Dtos;

public sealed class AuthorDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string AvatarUrl { get; set; }
}