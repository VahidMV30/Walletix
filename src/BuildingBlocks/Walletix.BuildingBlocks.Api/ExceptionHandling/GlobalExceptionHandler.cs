namespace Walletix.BuildingBlocks.Api.ExceptionHandling;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = exception switch
        {
            BadHttpRequestException => (StatusCodes.Status400BadRequest, "Bad Request", "درخواست نامعتبر است."),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized", "شما مجوز دسترسی به این منبع را ندارید."),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error", "خطای داخلی سرور رخ داده است. لطفا مجدد تلاش نمایید.")
        };

        if (statusCode is StatusCodes.Status500InternalServerError) logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);
        else logger.LogWarning("Handled exception: ({Type}): {Message}", exception.GetType(), exception.Message);

        httpContext.Response.StatusCode = statusCode;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail
            }
        });
    }
}
