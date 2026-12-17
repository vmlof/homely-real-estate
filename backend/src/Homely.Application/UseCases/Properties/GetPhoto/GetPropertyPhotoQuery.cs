using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Properties.GetPhoto;

public sealed record GetPropertyPhotoQuery(int PropertyId, Guid PhotoId) : IRequest<Result<string>>;
