namespace Api.Middlewares;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        _ = Response<string>.ErrorResponse(exception.Message);
        logger.LogInformation("Exception occurred: {ExceptionMessage}", exception.Message);
        Response<string>? res;
        switch (exception)
        {
            case NotFoundException _:
                res = Response<string>.ErrorResponse(exception.Message, HttpStatusCode.BadRequest);
                httpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                break;
            case UserFriendlyException _:
                res = Response<string>.ErrorResponse(exception.Message, HttpStatusCode.UnprocessableContent);
                httpContext.Response.StatusCode = (int)HttpStatusCode.UnprocessableContent;
                break;
            default:
                res = Response<string>.ErrorResponse("Something went wrong, please try again.", HttpStatusCode.InternalServerError);
                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                break;
        }

        await httpContext.Response.WriteAsJsonAsync(res, cancellationToken);

        return true;
    }
}
