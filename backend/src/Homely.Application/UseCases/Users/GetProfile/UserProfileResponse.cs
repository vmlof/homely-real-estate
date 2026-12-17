using Homely.Domain.Enums;

namespace Homely.Application.UseCases.Users.GetProfile;

public sealed record UserProfileResponse(int Id, string Name, string Email, Role Role);