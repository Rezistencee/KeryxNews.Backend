using System.Security.Claims;
using KeryxNews.Application.Services;
using KeryxNews.Application.Constants;
using KeryxNews.Application.Dtos.Article;
using KeryxNews.Application.Enums;
using KeryxNews.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KeryxNews.Controllers;

[ApiController]
[Route("article")]
public class ArticleController : ControllerBase
{
    private readonly ArticleService _articleService;

    public ArticleController(ArticleService articleService)
    {
        _articleService = articleService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] ArticleSortBy sortBy = ArticleSortBy.Date,
        CancellationToken ct = default)
    {
        var list = await _articleService.GetAll(page, pageSize, search, sortBy, ct);

        return Ok(list);
    }

    [HttpGet("trending")]
    public async Task<IActionResult> GetTrending(CancellationToken ct, [FromQuery] int count = 5)
    {
        var popularArticles = await _articleService.GetTrending(count, ct);

        return Ok(popularArticles);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Author)]
    public async Task<IActionResult> Create(CreateArticleRequest request, CancellationToken ct)
    {
        try
        {
            await _articleService.Add(request, ct);

            return Ok(new { message = "Article created successfully" });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("pending")] 
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> GetPendingList(CancellationToken ct)
    {
        try
        {
            var result = await _articleService.GetPendingArticles(ct);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
    
    [HttpPost("{id}/submit")]
    [Authorize(Roles = Roles.Author)]
    public async Task<IActionResult> SubmitForReview([FromRoute] Guid id, CancellationToken ct)
    {
        try
        {
            await _articleService.SubmitForReview(id, ct);

            return Ok(new
            {
                message = "Article submitted for review"
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
    
    [HttpPost("{id}/publish")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Publish([FromRoute] Guid id, CancellationToken ct)
    {
        try
        {
            await _articleService.Publish(id, ct);

            return Ok(new
            {
                message = "Article was published!"
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
    
    [HttpPost("{id}/reject")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Reject([FromRoute] Guid id, CancellationToken ct)
    {
        try
        {
            await _articleService.Reject(id, ct);

            return Ok(new
            {
                message = "Article was rejected!"
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _articleService.GetWithCommentsAsync(id, ct);

        if (result == null)
            return NotFound();

        return Ok(result);
    }
    
    [Authorize]
    [HttpGet("my")]
    public async Task<IActionResult> GetMyArticles(CancellationToken ct)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized();

        var articles = await _articleService.GetByAuthorId(userId, ct);

        return Ok(articles);
    }
    
    [HttpPut("{id}")]
    [Authorize(Roles = Roles.Author)]
    public async Task<IActionResult> Update([FromRoute] Guid id, UpdateArticleRequest request, CancellationToken ct)
    {
        var article = await _articleService.Update(id, request, ct);

        return Ok(new
        {
            article.Id,
            article.Title,
            article.Content
        });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
    {
        try 
        {
            await _articleService.Delete(id, ct);

            return NoContent();
        }
        catch(Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}