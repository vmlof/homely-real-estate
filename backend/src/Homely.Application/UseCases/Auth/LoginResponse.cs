namespace Homely.Application.UseCases.Auth;

public sealed record LoginResponse(string AccessToken, string RefreshToken);
