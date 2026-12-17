using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Managers.GetPortfolioOverview;

public sealed record GetManagerPortfolioOverviewQuery : IRequest<Result<PortfolioOverviewResponse>>;
