using Homely.Application.Common.DTOs;

namespace Homely.Application.UseCases.Properties.GetAll;

public sealed record GetPropertiesResponse(IReadOnlyList<PropertyResponse> Properties);