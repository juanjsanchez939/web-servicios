using StackFive.Domain.Entities;

namespace StackFive.Application.Common.Interfaces;

public sealed record JwtTokenResult(string AccessToken, DateTime ExpiresAtUtc);

public interface IJwtTokenGenerator
{
    JwtTokenResult Generate(AdminUser user);
}
