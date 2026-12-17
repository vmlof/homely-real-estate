using System.Security.Claims;
using Homely.Domain.Entities;

namespace Homely.Application.Abstractions.Authentication;

public interface ITokenProvider
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
}