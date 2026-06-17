using KeryxNews.Application.Dtos.Article;
using KeryxNews.Application.Dtos.Pagination;
using KeryxNews.Application.Dtos.User;
using KeryxNews.Application.Enums;
using KeryxNews.Application.Interfaces;
using KeryxNews.Domain.Entities;

namespace KeryxNews.Application.Services;

public class ArticleService
{
    private readonly IArticleRepository _articleRepository;
    private readonly ICommentRepository _commentRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICurrentUserService _currentUserService;

    public ArticleService(IArticleRepository articleRepository, IUserRepository userRepository,
        ICommentRepository commentRepository, ICurrentUserService currentUserService)
    {
        _articleRepository = articleRepository;
        _commentRepository = commentRepository;
        _userRepository = userRepository;
        _currentUserService = currentUserService;
    }
    
    public async Task<PageResponseDto<ArticleDto>> GetAll(
        int page = 1,
        int pageSize = 10,
        string? search = null,
        ArticleSortBy sortBy = ArticleSortBy.Date,
        CancellationToken ct = default)
    {
        var articles = await _articleRepository.GetAllAsync(page, pageSize, sortBy, search, ct);

        var total = await _articleRepository.CountAsync(search, ct);

        var articleIds = articles.Select(a => a.Id).ToList();

        var commentsCounts = await _commentRepository
            .GetCommentsCountByArticleIdsAsync(articleIds, ct);

        var items = articles.Select(a => new ArticleDto
        {
            Id = a.Id,
            Title = a.Title,
            Content = a.Content,
            ImageUrl = a.ImageUrl,
            Views = a.Views,
            CommentsCount = commentsCounts.GetValueOrDefault(a.Id, 0),
            CreatedAt = a.CreatedAt
        }).ToList();

        return new PageResponseDto<ArticleDto>
        {
            Items = items,
            Meta = new PaginationMetaDto
            {
                Page = page,
                Limit = pageSize,
                Total = total
            }
        };
    }

    public async Task<Article> GetById(Guid articleId, CancellationToken ct = default)
    {
        var article = await _articleRepository.GetByIdAsync(articleId, ct);

        if (article == null)
            throw new Exception("Article not found");

        return article;
    }
    
    public async Task<IEnumerable<ArticleDto>> GetByAuthorId(Guid authorId, CancellationToken ct = default)
    {
        var articles = await _articleRepository.GetByUserId(authorId, ct);

        if (articles == null)
            throw new Exception("Articles not found");
        
        var articleIds = articles.Select(a => a.Id).ToList();

        var commentsCounts = await _commentRepository
            .GetCommentsCountByArticleIdsAsync(articleIds, ct);

        return articles.Select(a => new ArticleDto
        {
            Id = a.Id,
            Title = a.Title,
            Content = a.Content,
            ImageUrl = a.ImageUrl,
            Views = a.Views,

            CommentsCount = commentsCounts.TryGetValue(a.Id, out var count) ? count : 0,

            Status = a.Status.ToString(),
            CreatedAt = a.CreatedAt
        }).OrderByDescending(ad => ad.CreatedAt).ToList();
    }

    public async Task<IEnumerable<PendingArticleDto>> GetPendingArticles(CancellationToken ct = default)
    {
        var pendingArticles = await _articleRepository.GetPendingAsync(ct);
        
        var authorIds = pendingArticles
            .Select(a => a.AuthorId)
            .Distinct()
            .ToList();

        var authors = await _userRepository.GetByIdsAsync(authorIds, ct);
        
        var authorsMap = authors.ToDictionary(a => a.Id);
        
        return pendingArticles.Select(article =>
        {
            authorsMap.TryGetValue(article.AuthorId, out var author);

            return new PendingArticleDto
            {
                Id = article.Id,
                Title = article.Title,
                Content = article.Content,
                ImageUrl = article.ImageUrl,
                CreatedAt = article.CreatedAt,

                Author = new AuthorDto
                    {
                        Id = author.Id,
                        Name = author.FullName,
                        AvatarUrl = author.AvatarUrl
                    }
            };
        }).OrderByDescending(a => a.CreatedAt).ToList();
    }
    
    public async Task Add(CreateArticleRequest request, CancellationToken ct = default)
    {
        var userId = _currentUserService.UserId;
    
        if (userId == null)
            throw new UnauthorizedAccessException();
    
        var article = new Article(userId.Value, request.Title, request.Content, request.ImageUrl);
    
        await _articleRepository.AddAsync(article, ct);
    }
    
    public async Task SubmitForReview(Guid id, CancellationToken ct = default)
    {
        var article = await _articleRepository.GetByIdAsync(id, ct);

        if (article == null)
            throw new Exception("Article not found");

        article.SubmitForReview();

        await _articleRepository.UpdateAsync(article, ct);
    }
    
    public async Task Publish(Guid id, CancellationToken ct = default)
    {
        var article = await _articleRepository.GetByIdAsync(id, ct);

        if (article == null)
            throw new Exception("Article not found");

        article.Approve();

        await _articleRepository.UpdateAsync(article, ct);
    }
    
    public async Task Reject(Guid id, CancellationToken ct = default)
    {
        var article = await _articleRepository.GetByIdAsync(id, ct);

        if (article == null)
            throw new Exception("Article not found");

        article.Reject();

        await _articleRepository.UpdateAsync(article, ct);
    }
    
    public async Task<Article> Update(Guid id, UpdateArticleRequest request, CancellationToken ct = default)
    {
        var userId = _currentUserService.UserId;

        if (userId == null)
            throw new UnauthorizedAccessException();

        var article = await _articleRepository.GetByIdAsync(id, ct);

        if (article == null)
            throw new Exception("Article not found");

        if (article.AuthorId != userId.Value)
            throw new Exception("No rights");
        
        article.Title = request.Title;
        article.ImageUrl = request.ImageUrl;
        article.Content = request.Content;

        await _articleRepository.UpdateAsync(article, ct);

        return article;
    }

    public async Task Delete(Guid id, CancellationToken ct = default)
    {
        var article = await _articleRepository.GetByIdAsync(id, ct);

        if (article == null)
            throw new Exception("Article not found");

        await _articleRepository.DeleteAsync(article, ct);
    }
    
    public async Task<ArticleWithCommentsDto?> GetWithCommentsAsync(Guid articleId, CancellationToken ct = default)
    {
        var article = await _articleRepository.GetByIdAsync(articleId, ct);
        
        if (article == null)
            return null;

        article.Views += 1;
        await _articleRepository.UpdateAsync(article, ct);
        
        var comments = await _commentRepository.GetByArticleIdAsync(articleId, ct);
        
        var authorIds = comments
            .Select(c => c.AuthorId)
            .Distinct()
            .ToList();

        var authors = await _userRepository.GetByIdsAsync(authorIds, ct);
        
        var authorsMap = authors.ToDictionary(a => a.Id);
        
        
        return new ArticleWithCommentsDto
        {
            Id = article.Id,
            Title = article.Title,
            Content = article.Content,
            ImageUrl = article.ImageUrl,
            Views = article.Views,
            CreatedAt = article.CreatedAt,
            Comments = comments.Select(c =>
            {
                authorsMap.TryGetValue(c.AuthorId, out var author);

                return new CommentDto
                {
                    Id = c.Id,
                    Author = new AuthorDto
                    {
                        Id = author.Id,
                        Name = author.FullName,
                        AvatarUrl = author.AvatarUrl
                    },
                    Content = c.Content,
                    CreatedAt = c.CreatedAt
                };
            }).ToList()
        };
    }
    
    public async Task<IEnumerable<Article>> GetTrending(int count = 5, CancellationToken ct = default)
    {
        return await _articleRepository.GetTrendingAsync(count, ct);
    }
}