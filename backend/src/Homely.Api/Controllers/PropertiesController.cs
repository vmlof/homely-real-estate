using Homely.Application.Services.Photos;
using Microsoft.AspNetCore.Authorization;
using Asp.Versioning;
using Homely.Api.Common.Extensions;
using Homely.Api.Contracts.Properties;
using Homely.Application.UseCases.Properties.Create;
using Homely.Application.UseCases.Properties.GetAll;
using Homely.Application.UseCases.Properties.GetById;
using Homely.Application.UseCases.Properties.GetPhoto;
using Homely.Application.UseCases.Properties.GetReviews;
using Homely.Domain.Errors;
using Homely.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Homely.Api.Controllers;

[ApiVersion("1.0")]
[ApiController]
[Route("api/v{version:apiVersion}/properties")]
public sealed class PropertiesController : ControllerBase
{
    private const long MultipartOverheadAllowance = 1024L * 1024;
    private const long MaxCreateRequestBytes =
        Property.MaxPhotos * PropertyPhotoPolicy.MaxBytesPerPhoto
        + MultipartOverheadAllowance;

    private readonly IMediator _mediator;

    public PropertiesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AllowAnonymous]
    [HttpGet]
    [EndpointSummary("Search properties")]
    public async Task<ActionResult> GetAll([FromQuery] GetPropertiesQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);

        return result.ToActionResult();
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [EndpointSummary("Get a property by ID")]
    public async Task<ActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetPropertyQuery(id), cancellationToken);

        return result.ToActionResult();
    }

    [AllowAnonymous]
    [HttpGet("{id:int}/reviews")]
    [EndpointSummary("List verified tenant reviews for a property")]
    public async Task<IActionResult> GetReviews(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetPropertyReviewsQuery(id), cancellationToken);

        return result.ToActionResult();
    }

    [AllowAnonymous]
    [HttpGet("{id:int}/photos/{photoId}")]
    [EndpointSummary("Get a property photo")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> GetPhoto(
        int id, Guid photoId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetPropertyPhotoQuery(id, photoId), cancellationToken);

        return result.ToActionResult(Redirect);
    }

    [Authorize(Policy = "ManagerOnly")]
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxCreateRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = PropertyPhotoPolicy.MaxBytesPerPhoto)]
    [EndpointSummary("Add a new property")]
    public async Task<IActionResult> Create([FromForm] CreatePropertyFormRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(request.ToCommand(), cancellationToken);

        return result.ToActionResult(id => CreatedAtAction(
            nameof(GetById),
            new { version = RouteData.Values["version"], id },
            new { id }));
    }
}
