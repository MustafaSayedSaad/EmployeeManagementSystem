namespace Api.Middlewares;

public class ApiResponseFormatFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.Result is ObjectResult objectResult)
        {
            var data = objectResult.Value;
            _ = objectResult.StatusCode ?? 200;
            var response = Response<object>.SuccessResponse(data!);
            context.Result = new ObjectResult(response);
        }
    }
}