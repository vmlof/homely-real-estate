using Asp.Versioning;
using Homely.Api.Common.Extensions;
using Homely.Application.UseCases.Auth;
using Homely.Application.UseCases.Auth.Login;
using Homely.Application.UseCases.Auth.Logout;
using Homely.Application.UseCases.Auth.RefreshToken;
using Homely.Application.UseCases.Auth.Register;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Homely.Api.Controllers;

[ApiVersion("1.0")]
[ApiController]
[Route("api/v{version:apiVersion}/auth")]
[AllowAnonymous]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly RefreshSessionLifetime _refreshLifetime;

    public AuthController(IMediator mediator, RefreshSessionLifetime refreshLifetime)
    {
        _mediator = mediator;
        _refreshLifetime = refreshLifetime;
    }

    [EnableRateLimiting("auth")]
    [HttpPost("register")]
    [EndpointSummary("Create an Account")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(request, cancellationToken);

        return result.ToActionResult(Ok);
    }

    [EnableRateLimiting("auth")]
    [HttpPost("login")]
    [EndpointSummary("Sign in")]
    public async Task<ActionResult> Login([FromBody] LoginCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(request, cancellationToken);

        return result.ToActionResult(response =>
        {
            SetRefreshTokenCookie(response.RefreshToken);
            return Ok(new { response.AccessToken });
        });
    }

    [EnableRateLimiting("auth")]
    [HttpPost("refresh-token")]
    [EndpointSummary("Refresh the access token")]
    public async Task<ActionResult> RefreshToken(CancellationToken cancellationToken)
    {
        var rawToken = Request.Cookies["refreshToken"];

        var result = await _mediator.Send(new RefreshTokenCommand(rawToken), cancellationToken);

        return result.ToActionResult(response =>
        {
            SetRefreshTokenCookie(response.RefreshToken);
            return Ok(new { response.AccessToken });
        });
    }

    [EnableRateLimiting("auth")]
    [HttpPost("logout")]
    [EndpointSummary("Sign out")]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var rawToken = Request.Cookies["refreshToken"];

        var result = await _mediator.Send(new LogoutCommand(rawToken), cancellationToken);

        return result.ToActionResult(() =>
        {
            DeleteRefreshTokenCookie();
            return NoContent();
        });
    }

    private void SetRefreshTokenCookie(string token)
    {
        Response.Cookies.Append("refreshToken", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/api/v1/auth",
            MaxAge = TimeSpan.FromDays(_refreshLifetime.Days)
        });
    }

    private void DeleteRefreshTokenCookie()
    {
        Response.Cookies.Delete("refreshToken", new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/api/v1/auth"
        });
    }
}
