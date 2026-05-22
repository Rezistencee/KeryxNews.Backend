using KeryxNews.Application.Dtos.User;

namespace KeryxNews.Application.Dtos.Article;

public sealed class PendingArticleDto
{
    public Guid Id { get; set; }
    
    public string Title { get; set; }
    public string Content { get; set; }
    public string ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public AuthorDto Author { get; set; }
}