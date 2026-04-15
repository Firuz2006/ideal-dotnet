using Microsoft.AspNetCore.Mvc;

namespace IdealChat.Common;

public static class ResultExtensions
{
    public static ActionResult ToActionResult(this Result result)
    {
        if (result.IsSuccess)
            return new NoContentResult();

        return ToProblemResult(result.Error!);
    }

    public static ActionResult<T> ToActionResult<T>(this Result<T> result, Func<T, ActionResult<T>> onSuccess)
    {
        if (result.IsSuccess)
            return onSuccess(result.Value);

        return ToProblemResult(result.Error!);
    }

    public static ActionResult<T> ToOkResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
            return new OkObjectResult(result.Value);

        return ToProblemResult(result.Error!);
    }

    private static ObjectResult ToProblemResult(Error error)
    {
        var statusCode = error switch
        {
            NotFoundError => StatusCodes.Status404NotFound,
            ConflictError => StatusCodes.Status409Conflict,
            ForbiddenError => StatusCodes.Status403Forbidden,
            ValidationError => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = error.Code,
            Detail = error.Message
        };

        return new ObjectResult(problem) { StatusCode = statusCode };
    }
}
