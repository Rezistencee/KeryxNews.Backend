using KeryxNews.Application.Constants;
using KeryxNews.Application.Services;
using KeryxNews.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KeryxNews.Controllers;

[ApiController]
[Route("article/{articleId:guid}/comments")]
public class CommentController : ControllerBase
{
    private readonly CommentService _commentService;

    public CommentController(CommentService commentService)
    {
        _commentService = commentService;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromRoute] Guid articleId, 
        [FromBody] CreateCommentRequest request, 
        CancellationToken ct)
    {
        var comment = await _commentService.CreateAsync(articleId, request.Content, ct);

        return Ok(comment);
    }
}