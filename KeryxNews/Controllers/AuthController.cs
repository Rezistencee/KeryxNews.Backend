using System.Security.Claims;
using KeryxNews.Application.Constants;
using KeryxNews.Application.Dtos;
using KeryxNews.Application.Interfaces;
using KeryxNews.Domain.Entities;
using KeryxNews.Dtos;
using KeryxNews.Infrastructure.Persistence.Mappers;
using KeryxNews.Infrastructure.Persistence.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace KeryxNews.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly SignInManager<AppIdentityUser> _signInManager;
    private readonly UserManager<AppIdentityUser> _userManager;

    public AuthController(IAuthService authService, SignInManager<AppIdentityUser> signInManager , UserManager<AppIdentityUser> userManager)
    {
        _authService = authService;
        _signInManager = signInManager;
        _userManager = userManager;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserDto model)
    {
        var userId = await _authService.LoginAsync(model.Email, model.Password);

        if (userId == null)
            return Unauthorized("Invalid email or password");

        return Ok(userId);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _authService.LogoutAsync();

        return Ok(new
        {
            message = "Logged out successfully"
        });
    }
    
    [HttpGet("external/google")]
    public IActionResult GoogleLogin()
    {
        string? redirectUrl = Url.Action("GoogleResponse", "Auth", null, Request.Scheme);
        var properties = _signInManager.ConfigureExternalAuthenticationProperties("Google", redirectUrl);

        return Challenge(properties, "Google");
    }

    [HttpGet("external/google/callback")]
    public async Task<IActionResult> GoogleResponse()
    {
        try
        {
            var user = await _authService.AuthenticateWithGoogleAsync();

            if (user == null)
                return BadRequest("Google login failed");

            return Redirect("http://localhost:5173");
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                error = "Google authentication failed",
                details = ex.Message
            });
        }
    }
        
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserDto model)
    {
        try
        {
            User newUser = new User(model.Email, model.FullName, string.Empty);
            
            var userId = await _authService.RegisterUserAsync(newUser, model.Password);

            return CreatedAtAction(nameof(Register), new { id = userId });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [Authorize(Roles = Roles.User)]
    [HttpGet("me")]
    public async Task<IActionResult> GetProfile()
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized();

        var user = await _authService.GetUserByIdAsync(userId);

        if (user == null)
            return Unauthorized();
        
        var roles = await _userManager.GetRolesAsync(user.ToEntity());
        
        return Ok(new UserDto
        {
            Id = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            AvatarUrl = user.AvatarUrl,
            CreatedAt = user.CreatedAt,
            BanUntil = user.BanUntil,
            Roles = roles.ToList()
        });
    }
    
    [Authorize]
    [HttpPost("me/password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized();

        try
        {
            await _authService.ChangeUserPasswordAsync(userId, dto.CurrentPassword, dto.NewPassword);
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}