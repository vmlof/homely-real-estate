using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Users.GetProfile;

public sealed record GetUserProfileQuery : IRequest<Result<UserProfileResponse>>;
