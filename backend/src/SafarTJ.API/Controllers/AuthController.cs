using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafarTJ.Application.Auth.Commands;
using SafarTJ.Application.DTOs;
using SafarTJ.Domain.Exceptions;
using System.Security.Claims;

namespace SafarTJ.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
[Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IValidator<RegisterTouristRequest> _regValidator;
    private readonly IValidator<RegisterPartnerRequest> _regPartnerValidator;

    public AuthController(
        IMediator mediator,
        IValidator<RegisterTouristRequest> regValidator,
        IValidator<RegisterPartnerRequest> regPartnerValidator)
    {
        _mediator = mediator;
        _regValidator = regValidator;
        _regPartnerValidator = regPartnerValidator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterTouristRequest req, CancellationToken ct)
    {
        var validationResult = await _regValidator.ValidateAsync(req, ct);
        if (!validationResult.IsValid)
        {
            throw new FluentValidation.ValidationException(validationResult.Errors);
        }

        var command = new RegisterUserCommand(req.Email, req.Password, req.FirstName, req.LastName, req.PreferredLanguage);
        var result = await _mediator.Send(command, ct);
        return StatusCode(201, result);
    }

    [HttpPost("register-partner")]
    public async Task<IActionResult> RegisterPartner([FromBody] RegisterPartnerRequest req, CancellationToken ct)
    {
        var validationResult = await _regPartnerValidator.ValidateAsync(req, ct);
        if (!validationResult.IsValid)
        {
            throw new FluentValidation.ValidationException(validationResult.Errors);
        }

        var command = new RegisterPartnerCommand(req.Email, req.Password, req.Phone, req.BusinessName, req.PartnerType);
        var result = await _mediator.Send(command, ct);
        return StatusCode(201, result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req, CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var command = new LoginCommand(req.Email, req.Password, ip);
        var (response, refreshToken, refreshDays) = await _mediator.Send(command, ct);

        Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Strict,
            Secure = true, // set to true in production
            Expires = DateTimeOffset.UtcNow.AddDays(refreshDays)
        });

        return Ok(response);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(CancellationToken ct)
    {
        var cookieToken = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(cookieToken))
        {
            return Unauthorized(new { detail = "Refresh token not found." });
        }

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var command = new RefreshTokenCommand(cookieToken, ip);

        try
        {
            var (accessToken, newRefreshToken, refreshDays) = await _mediator.Send(command, ct);

            Response.Cookies.Append("refreshToken", newRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                SameSite = SameSiteMode.Strict,
                Secure = true,
                Expires = DateTimeOffset.UtcNow.AddDays(refreshDays)
            });

            return Ok(new RefreshResponse(accessToken));
        }
        catch (UnauthorizedAccessException)
        {
            Response.Cookies.Delete("refreshToken");
            return Unauthorized(new { detail = "Invalid or expired refresh token." });
        }
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var cookieToken = Request.Cookies["refreshToken"];
        if (!string.IsNullOrEmpty(cookieToken))
        {
            var command = new LogoutCommand(cookieToken);
            await _mediator.Send(command, ct);
            Response.Cookies.Delete("refreshToken");
        }
        return NoContent();
    }

    [Authorize]
    [HttpPost("logout-all")]
    public async Task<IActionResult> LogoutAll(CancellationToken ct)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(userIdStr, out var userId))
        {
            var command = new LogoutAllDevicesCommand(userId);
            await _mediator.Send(command, ct);
            Response.Cookies.Delete("refreshToken");
        }
        return NoContent();
    }

    [Authorize(Roles = "Partner")]
    [HttpPost("verify-phone")]
    public async Task<IActionResult> VerifyPhone([FromBody] VerifyPhoneRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return Unauthorized();
        }

        var command = new VerifyPhoneCommand(userId, req.Code);
        await _mediator.Send(command, ct);
        return Ok();
    }

    [Authorize(Roles = "Partner")]
    [HttpPost("resend-otp")]
    public async Task<IActionResult> ResendOtp(CancellationToken ct)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return Unauthorized();
        }

        var command = new ResendOtpCommand(userId);
        await _mediator.Send(command, ct);
        return Ok();
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest req, CancellationToken ct)
    {
        var command = new ForgotPasswordCommand(req.Email);
        await _mediator.Send(command, ct);

        // Always return 200 to prevent email enumeration
        return Ok(new { detail = "If the email exists, a reset link has been sent." });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest req, CancellationToken ct)
    {
        var command = new ResetPasswordCommand(req.Token, req.NewPassword);
        await _mediator.Send(command, ct);
        return Ok();
    }
}
