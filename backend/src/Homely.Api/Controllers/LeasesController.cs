using Asp.Versioning;
using Homely.Api.Common.Extensions;
using Homely.Application.UseCases.Leases.GetByProperty;
using Homely.Application.UseCases.Leases.GetByUser;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Homely.Api.Controllers;

[ApiVersion("1.0")]
[ApiController]
[Route("api/v{version:apiVersion}/leases")]
[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class LeasesController : ControllerBase
{
    private readonly IMediator _mediator;

    public LeasesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Authorize(Policy = "TenantOnly")]
    [HttpGet("{id:int}")]
    [EndpointSummary("Get lease by ID")]
    public async Task<ActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetLeasesByUserQuery(id), cancellationToken);

        return result.ToActionResult();
    }

    [Authorize(Policy = "ManagerOnly")]
    [HttpGet("property/{id:int}")]
    [EndpointSummary("List leases for a property")]
    public async Task<ActionResult> GetByProperty(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetLeasesByPropertyQuery(id), cancellationToken);

        return result.ToActionResult();
    }
}
