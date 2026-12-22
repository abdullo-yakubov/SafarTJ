using SafarTJ.Domain.Entities;

namespace SafarTJ.Application.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user, IEnumerable<string> roles);
    (string token, string hash) GenerateRefreshToken();
}
