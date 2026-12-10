namespace Walletix.BuildingBlocks.Api.Extensions;

public static class ErrorOrExtensions
{
    public static IResult ToProblem(this List<Error> errors)
    {
        if (errors.Count == 0) return Results.Problem();

        var first = errors[0];

        var statusCode = first.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.Failure => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        if (first.Type == ErrorType.Validation)
        {
            return Results.Problem(
                statusCode: statusCode,
                title: "Validation Failed",
                extensions: new Dictionary<string, object?>
                {
                    ["errors"] = errors.Select(e => new { e.Code, e.Description })
                });
        }

        return Results.Problem(
            statusCode: statusCode,
            detail: first.Description,
            extensions: new Dictionary<string, object?>
            {
                ["code"] = first.Code
            });
    }
}
