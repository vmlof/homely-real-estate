using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Tenants.Favorites.Set;

public sealed record SetFavoriteCommand(int PropertyId, bool IsFavorite) : IRequest<Result>;
