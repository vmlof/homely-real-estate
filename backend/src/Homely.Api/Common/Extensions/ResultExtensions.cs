using Homely.Domain.Common;
using Homely.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Homely.Api.Common.Extensions;

public static class ResultExtensions
{
    public static ActionResult ToActionResult(this Result result) =>
        result.ToActionResult(() => new NoContentResult());

    public static ActionResult ToActionResult<T>(this Result<T> result) =>
        result.ToActionResult(value => new OkObjectResult(value));

    public static ActionResult ToActionResult(this Result result, Func<ActionResult> onSuccess) =>
        result.IsSuccess ? onSuccess() : ToProblemResult(result.Error);

    public static ActionResult ToActionResult<T>(this Result<T> result, Func<T, ActionResult> onSuccess) =>
        result.IsSuccess ? onSuccess(result.Value) : ToProblemResult(result.Error);

    private static ObjectResult ToProblemResult(Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = error.Code,
            Detail = error.Description
        };
        problem.Extensions["code"] = error.Code;

        return new ObjectResult(problem)
        {
            StatusCode = statusCode,
            ContentTypes = { "application/problem+json" }
        };
    }
}