using Asp.Versioning;
using Homely.Api.Common.Extensions;
using Homely.Application.UseCases.Users.GetProfile;
using Homely.Application.UseCases.Users.GetSettings;
using Homely.Application.UseCases.Users.UpdateSettings;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Homely.Api.Controllers;

[ApiVersion("1.0")]
[ApiController]
[Route("api/v{version:apiVersion}/users")]
[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("me")]
    [EndpointSummary("Get my profile")]
    public async Task<ActionResult> Me(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetUserProfileQuery(), cancellationToken);

        return result.ToActionResult();
    }

    [HttpGet("me/settings")]
    [EndpointSummary("Get my account settings")]
    public async Task<ActionResult> GetSettings(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetSettingsQuery(), cancellationToken);

        return result.ToActionResult();
    }


    [HttpPut("me/settings")]
    [EndpointSummary("Update my account settings")]
    public async Task<ActionResult> UpdateSettings([FromBody] UpdateSettingsCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(request, cancellationToken);

        return result.ToActionResult();
    }
}