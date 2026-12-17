using Asp.Versioning;
using Homely.Api.Common.Extensions;
using Homely.Api.Contracts.Applications;
using Homely.Api.Contracts.Leases;
using Homely.Api.Contracts.Properties;
using Homely.Application.UseCases.Applications.Approve;
using Homely.Application.UseCases.Applications.Deny;
using Homely.Application.UseCases.Applications.GetByManager;
using Homely.Application.UseCases.Leases.DecideTerminationRequest;
using Homely.Application.UseCases.Leases.GetManagerTermination;
using Homely.Application.UseCases.Managers.GetListingHealth;
using Homely.Application.UseCases.Managers.GetPortfolioOverview;
using Homely.Application.UseCases.Managers.GetProperties;
using Homely.Application.UseCases.Managers.GetProperty;
using Homely.Application.UseCases.Managers.UpdatePropertyPrice;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Homely.Api.Controllers;

[ApiVersion("1.0")]
[ApiController]
[Route("api/v{version:apiVersion}/managers")]
[Authorize(Policy = "ManagerOnly")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ManagersController : ControllerBase
{
    private readonly IMediator _mediator;

    public ManagersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("applications")]
    [EndpointSummary("List rental applications")]
    public async Task<ActionResult> GetApplications(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetManagerApplicationsQuery(), cancellationToken);

        return result.ToActionResult();
    }

    [HttpPost("applications/{id:int}/approve")]
    [EndpointSummary("Approve a rental application")]
    public async Task<IActionResult> ApproveApplication(int id, [FromBody] ApproveApplicationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new ApproveApplicationCommand(id, request.StartDate, request.DurationMonths), cancellationToken);

        return result.ToActionResult();
    }

    [HttpPost("applications/{id:int}/deny")]
    [EndpointSummary("Deny a rental application")]
    public async Task<IActionResult> DenyApplication(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DenyApplicationCommand(id), cancellationToken);

        return result.ToActionResult();
    }

    [HttpGet("lease-termination-requests")]
    [EndpointSummary("List lease termination requests for my properties")]
    public async Task<IActionResult> GetLeaseTermination(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetManagerTerminationRequestsQuery(), cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost("lease-termination-requests/{id:int}/approve")]
    [EndpointSummary("Approve a lease termination request")]
    public async Task<IActionResult> ApproveLeaseTermination(
        int id, ApproveLeaseTerminationRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DecideLeaseTerminationRequestCommand(id, request.EndDate), cancellationToken);

        return result.ToActionResult();
    }

    [HttpPost("lease-termination-requests/{id:int}/deny")]
    [EndpointSummary("Deny a lease termination request")]
    public async Task<IActionResult> DenyLeaseTerminationRequest(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DecideLeaseTerminationRequestCommand(id, null), cancellationToken);

        return result.ToActionResult();
    }

    [HttpGet("properties/{id:int}")]
    [EndpointSummary("Get a property I manage")]
    public async Task<ActionResult> GetManagedProperty(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetManagedPropertyQuery(id), cancellationToken);

        return result.ToActionResult();
    }

    [HttpGet("properties")]
    [EndpointSummary("List properties I manage")]
    public async Task<ActionResult> GetProperties(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetManagerPropertiesQuery(), cancellationToken);

        return result.ToActionResult();
    }

    [HttpGet("portfolio")]
    [EndpointSummary("Get the portfolio overview for the authenticated manager")]
    public async Task<ActionResult> GetPortfolioOverview(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetManagerPortfolioOverviewQuery(), cancellationToken);

        return result.ToActionResult();
    }

    [HttpGet("listing-health")]
    [EndpointSummary("List health assessments for properties I manage")]
    public async Task<ActionResult> GetListingHealth(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetManagerListingHealthQuery(), cancellationToken);

        return result.ToActionResult();
    }

    [HttpPatch("properties/{propertyId:int}/price")]
    [EndpointSummary("Update the monthly rent of a property I manage")]
    public async Task<ActionResult> UpdatePropertyPrice(int propertyId,
        [FromBody] UpdatePropertyPriceRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateManagerPropertyPriceCommand(propertyId, request.PricePerMonth);
        var result = await _mediator.Send(command, cancellationToken);

        return result.ToActionResult();
    }
}