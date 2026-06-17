using KeryxNews.Application.Constants;
using KeryxNews.Application.Services;
using KeryxNews.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KeryxNews.Controllers;

[ApiController]
public class ReportController : ControllerBase
{
    private readonly ReportService _reportService;

    public ReportController(ReportService reportService)
    {
        _reportService = reportService;
    }
    
    [Authorize(Roles = Roles.Admin)]
    [HttpGet("reports")]
    public async Task<IActionResult> GetReports(CancellationToken ct)
    {
        var reports = await _reportService.GetReportsAsync(ct);

        return Ok(reports);
    }
    
    [Authorize]
    [HttpPost("user/{userId}/reports")]
    public async Task<IActionResult> ReportUser([FromRoute] Guid userId, [FromBody] CreateReportRequest request, CancellationToken ct)
    {
        try
        {
            await _reportService.ReportUserAsync(userId, request.Reason, ct);
            
            return Created();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize]
    [HttpPost("comment/{commentId}/reports")]
    public async Task<IActionResult> ReportComment([FromRoute] Guid commentId, [FromBody] CreateReportRequest request, CancellationToken ct)
    {
        try
        {
            await _reportService.ReportCommentAsync(commentId, request.Reason, ct);
            
            return Created();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}