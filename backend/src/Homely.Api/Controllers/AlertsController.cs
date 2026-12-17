using Homely.Application.UseCases.Alerts.UpdatePreferences;
using Asp.Versioning;
using Homely.Api.Common.Extensions;
using Homely.Api.Contracts.Alerts;
using Homely.Application.UseCases.Alerts.Add;
using Homely.Application.UseCases.Alerts.Delete;
using Homely.Application.UseCases.Alerts.Get;
using Homely.Application.UseCases.Alerts.GetAll;
using Homely.Application.UseCases.Alerts.Update;
using Homely.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Homely.Api.Controllers;

[ApiVersion("1.0")]
[ApiController]
[Route("api/v{version:apiVersion}/alerts")]
[Authorize(Policy = "TenantOnly")]
public sealed class AlertsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AlertsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Get alert by id")]
    public async Task<ActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAlertQuery(id), cancellationToken);

        return result.ToActionResult();
    }

    [HttpGet]
    [EndpointSummary("Get my alerts")]
    public async Task<ActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAlertsQuery(), cancellationToken);

        return result.ToActionResult();
    }

    [HttpPost]
    [EndpointSummary("Add an alert")]
    public async Task<ActionResult> Add([FromBody] AddAlertCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(request, cancellationToken);

        return result.ToActionResult(alert => CreatedAtAction(
            actionName: nameof(GetById),
            routeValues: new { id = alert.Id },
            value: alert));
    }


    [HttpDelete("{id:int}")]
    [EndpointSummary("Delete an alert")]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteAlertCommand(id), cancellationToken);

        return result.ToActionResult();
    }

    [HttpPatch("{id:int}/preferences")]
    [EndpointSummary("Update the frequency or active status of an alert")]
    public async Task<ActionResult> UpdatePreferences(
        int id, [FromBody] UpdateAlertPreferencesRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateAlertPreferencesCommand(id, request.Frequency, request.IsActive);

        var result = await _mediator.Send(command, cancellationToken);

        return result.ToActionResult();
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Update an alert")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateAlertRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateAlertCommand(
            id, request.City, request.MaxMonthlyRent,
            request.MinimumBedRooms, request.IsPetAllowed,
            request.IsParkingIncluded, request.Frequency, request.Email);

        var result = await _mediator.Send(command, cancellationToken);

        return result.ToActionResult();
    }
}