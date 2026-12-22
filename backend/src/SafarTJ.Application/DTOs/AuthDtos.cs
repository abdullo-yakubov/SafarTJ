namespace SafarTJ.Application.DTOs;

public record RegisterTouristRequest(
    string Email,
    string Password,
    string FirstName,
    string? LastName,
    string PreferredLanguage = "en"
);

public record RegisterPartnerRequest(
    string Email,
    string? Phone,
    string Password,
    string BusinessName,
    string PartnerType
);

public record LoginRequest(string Email, string Password);

public record LoginGoogleRequest(string IdToken);

public record LoginResponse(string AccessToken, DateTimeOffset RefreshTokenExpiresAt, LoginUserDto User);

public record LoginUserDto(
    Guid Id,
    string Email,
    string FirstName,
    string? LastName,
    string? AvatarUrl,
    IReadOnlyList<string> Roles
);

public record RefreshResponse(string AccessToken);

public record VerifyPhoneRequest(string Code);

public record ForgotPasswordRequest(string Email);

public record ResetPasswordRequest(string Token, string NewPassword);

public record RegisterResponse(Guid UserId);
