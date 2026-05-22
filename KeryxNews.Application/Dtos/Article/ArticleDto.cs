namespace KeryxNews.Application.Dtos.Article;

public sealed class ArticleDto
{
    public Guid Id { get; set; }
    
    public string Title { get; set; }
    public string Content { get; set; }
    public string ImageUrl { get; set; }
    public string Status { get; set; } 
    public int Views { get; set; }
    public int CommentsCount { get; set; }
    public DateTime CreatedAt { get; set; }
}