using Microsoft.AspNetCore.Mvc;
using PeopleCore.Application.Identity.DTOs;
using PeopleCore.Application.Identity.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using PeopleCore.Application.Common;
using PeopleCore.Domain.Identity;

namespace PeopleCore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AuthController(IAuthService authService, ICurrentUserService currentUser,
    SignInManager<ApplicationUser> signInManager, IAntiforgery antiforgery) : ControllerBase
{
    [HttpGet("csrf")]
    public IActionResult Csrf() => Ok(ApiResponse<object>.Ok(new
    {
        requestToken = antiforgery.GetAndStoreTokens(HttpContext).RequestToken
    }));

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me() => Ok(ApiResponse<AuthResponse>.Ok(new AuthResponse
    {
        Email = currentUser.Email ?? string.Empty,
        Roles = currentUser.Roles
    }));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return Ok(ApiResponse<object>.Ok(new { loggedOut = true }));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await authService.LoginAsync(request);
        if (result.Success)
            return Ok(result);
        return BadRequest(result);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await authService.RegisterAsync(request);
        if (result.Success)
            return Created(string.Empty, result);
        return BadRequest(result);
    }
}
