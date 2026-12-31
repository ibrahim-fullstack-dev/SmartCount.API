using Microsoft.AspNetCore.Mvc;
using SmartCount.Application.Features.Authentication.DTOs;
using SmartCount.Application.Features.Authentication.Interfaces;

namespace SmartCount.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;

    public AuthenticationController(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request,CancellationToken cancellationToken)
    {
        AuthenticationResponse response = await _authenticationService.RegisterAsync(request,cancellationToken);

        return CreatedAtAction(nameof(UsersController.GetUserById), "Users", new { userId = response.User.Id }, response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request,CancellationToken cancellationToken)
    {
        AuthenticationResponse response = await _authenticationService.LoginAsync(request,cancellationToken);

        return Ok(response);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshTokenRequest request,CancellationToken cancellationToken)
    {
        AuthenticationResponse response = await _authenticationService.RefreshAsync(request,cancellationToken);

        return Ok(response);
    }
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(LogoutRequest request,CancellationToken cancellationToken)
    {
        await _authenticationService.LogoutAsync(request,cancellationToken);

        return NoContent();
    }
}