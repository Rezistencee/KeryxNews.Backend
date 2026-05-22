namespace KeryxNews.Application.Dtos.Article;

public sealed class CreateArticleRequest
{
    public string Title { get; init; }
    public string Content { get; init; }
    public string ImageUrl { get; init; }
}