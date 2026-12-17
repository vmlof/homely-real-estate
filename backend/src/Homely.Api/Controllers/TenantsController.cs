using Homely.Application.UseCases.Tenants.GetResidenceDetail;
using Asp.Versioning;
using Homely.Api.Common.Extensions;
using Homely.Api.Contracts.Leases;
using Homely.Api.Contracts.Reviews;
using Homely.Application.UseCases.Applications.Create;
using Homely.Application.UseCases.Applications.GetByTenant;
using Homely.Application.UseCases.Leases.CreateTerminationRequest;
using Homely.Application.UseCases.Leases.GetTenantTermination;
using Homely.Application.UseCases.Tenants.Favorites.Get;
using Homely.Application.UseCases.Tenants.Favorites.Set;
using Homely.Application.UseCases.Tenants.GetExpenses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Homely.Application.UseCases.Tenants.GetResidences;
using Homely.Application.UseCases.Tenants.Reviews;
using Homely.Application.UseCases.Tenants.Reviews.Add;
using Homely.Application.UseCases.Tenants.Reviews.Get;
using Homely.Application.UseCases.Tenants.Reviews.GetList;
using Homely.Application.UseCases.Tenants.Reviews.Remove;
using Microsoft.AspNetCore.Mvc;

namespace Homely.Api.Controllers;

[ApiVersion("1.0")]
[ApiController]
[Route("api/v{version:apiVersion}/tenants")]
[Authorize(Policy = "TenantOnly")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class TenantsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TenantsController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpGet("applications")]
    [EndpointSummary("List my rental applications")]
    public async Task<ActionResult> GetApplications(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetTenantApplicationsQuery(), cancellationToken);

        return result.ToActionResult();
    }


    [HttpPost("applications")]
    [EndpointSummary("Submit a rental application")]
    public async Task<ActionResult> CreateApplication([FromBody] CreateApplicationCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(request, cancellationToken);

        return result.ToActionResult();
    }

    [HttpGet("expenses")]
    [EndpointSummary("Get active leases and the selected lease for monthly expenses")]
    public async Task<ActionResult> GetExpenses([FromQuery] int? leaseId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetExpensesQuery(leaseId), cancellationToken);

        return result.ToActionResult();
    }

    [HttpGet("leases/{leaseId:int}/termination-requests")]
    [EndpointSummary("List termination requests for my lease")]
    public async Task<ActionResult> GetLeaseTerminationRequests(int leaseId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetTenantTerminationRequestsQuery(leaseId), cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost("leases/{leaseId:int}/termination-requests")]
    [EndpointSummary("Request early lease termination")]
    public async Task<ActionResult> CreateLeaseTerminationRequest(int leaseId, CreateLeaseTerminationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new CreateLeaseTerminationRequestCommand(leaseId, request.RequestedEndDate, request.Message),
            cancellationToken);

        return result.ToActionResult(id => StatusCode(
            StatusCodes.Status201Created, new { id }));
    }

    [HttpGet("residences")]
    [EndpointSummary("List my residences")]
    public async Task<ActionResult> GetResidences(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetResidencesQuery(), cancellationToken);

        return result.ToActionResult();
    }


    [HttpGet("residences/{leaseId:int}")]
    [EndpointSummary("Get residence details by lease ID")]
    public async Task<ActionResult> GetResidenceDetail(int leaseId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetResidenceDetailQuery(leaseId), cancellationToken);

        return result.ToActionResult();
    }

    [HttpGet("favorites")]
    [EndpointSummary("List my favorite properties")]
    public async Task<ActionResult> GetFavorites(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetFavoritesQuery(), cancellationToken);

        return result.ToActionResult();
    }

    [HttpPost("favorites/{propertyId:int}")]
    [EndpointSummary("Add a property to my favorites")]
    public async Task<ActionResult> AddFavorite(int propertyId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new SetFavoriteCommand(propertyId, true), cancellationToken);

        return result.ToActionResult(Ok);
    }

    [HttpDelete("favorites/{propertyId:int}")]
    [EndpointSummary("Remove a property from my favorites")]
    public async Task<ActionResult> RemoveFavorite(int propertyId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new SetFavoriteCommand(propertyId, false), cancellationToken);

        return result.ToActionResult();
    }

    [HttpGet("reviews")]
    [EndpointSummary("List my property reviews")]
    public async Task<ActionResult> GetReviews(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetTenantReviewsQuery(), cancellationToken);

        return result.ToActionResult();
    }

    [HttpGet("properties/{propertyId:int}/review")]
    [EndpointSummary("Get my review for a property")]
    public async Task<ActionResult> GetReview(int propertyId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetReviewQuery(propertyId), cancellationToken);

        return result.ToActionResult();
    }

    [HttpPut("properties/{propertyId:int}/review")]
    [EndpointSummary("Save my review for a property")]
    public async Task<ActionResult> AddReview(int propertyId, [FromBody] AddReviewRequest request,
        CancellationToken cancellationToken, [FromQuery] bool updateOnly = false)
    {
        var command = new AddReviewCommand(
            propertyId, request.Title, request.Message, request.Rating, updateOnly);

        var result = await _mediator.Send(command, cancellationToken);

        return result.ToActionResult(Ok);
    }

    [HttpDelete("properties/{propertyId:int}/review")]
    [EndpointSummary("Remove my review for a property")]
    public async Task<ActionResult> RemoveReview(int propertyId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new RemoveReviewCommand(propertyId), cancellationToken);

        return result.ToActionResult();
    }
}