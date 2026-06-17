using KeryxNews.Application.Constants;
using KeryxNews.Application.Dtos.User;
using KeryxNews.Application.Interfaces;
using KeryxNews.Application.Services;
using KeryxNews.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KeryxNews.Controllers;

[ApiController]
[Route("user")]
public class UserController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly UserService _userService;

    public UserController(IUserRepository userRepository, UserService userService)
    {
        _userRepository = userRepository;
        _userService = userService;
    }
    
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string search = null,
        CancellationToken ct = default)
    {
        var list = await _userService.GetAll(page, pageSize, search, ct);

        return Ok(list);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _userRepository.GetByIdAsync(id, ct);

        if (result == null)
            return NotFound();

        return Ok(result);
    }
    
    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try
        {
            await _userService.DeleteUser(id, ct);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [Authorize]
    [HttpPut("profile")]
    public async Task<IActionResult> ChangeProfile([FromBody] ChangeProfileRequest request, CancellationToken ct)
    {
        try
        {
            await _userService.ChangeProfile(request, ct);
            return Ok();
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
    
    [HttpGet("{id}/articles")]
    public async Task<IActionResult> GetWithArticlesById([FromRoute] Guid id, CancellationToken ct)
    {
        try
        {
            var user = await _userService.GetUserWithArticlesById(id, ct);

            return Ok(user);
        }
        catch(Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [HttpGet("{id}/comments")]
    public async Task<IActionResult> GetCommentsByUserId([FromRoute] Guid id, CancellationToken ct)
    {
        try
        {
            var comments = await _userService.GetUserCommentsById(id, ct);

            return Ok(comments);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [Authorize(Roles = Roles.Admin)]
    [HttpPost("{id}/ban")]
    public async Task<IActionResult> Ban(Guid id, [FromBody] BanUserRequest request)
    {
        try
        {
            await _userService.BanUser(id, request.Reason, request.Until);
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost("{id}/unban")]
    public async Task<IActionResult> Unban(Guid id)
    {
        try
        {
            await _userService.UnbanUser(id);
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id}/roles")]
    public async Task<IActionResult> UpdateRoles(Guid id, [FromBody] UpdateRolesRequest request)
    {
        try
        {
            await _userService.UpdateUserRoles(id, request.Roles);
            return Ok(new { userId = id, roles = request.Roles });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}