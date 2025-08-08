namespace Api;

public class Response<T>
{
    public bool IsSuccess { get; private set; }

    public T Data { get; private set; }

    public string Errors { get; private set; }

    public int StatusCode { get; private set; }

    private Response(T data)
    {
        IsSuccess = true;
        Data = data;
        Errors = null!;
        StatusCode = (int) HttpStatusCode.OK;
    }

    private Response(string errors, HttpStatusCode statusCode)
    {
        IsSuccess = false;
        Errors = errors;
        Data = default!;
        StatusCode = (int)statusCode;
    }
    public static Response<T> SuccessResponse(T data) => new(data);
    public static Response<string> ErrorResponse(string errors, HttpStatusCode statusCode = HttpStatusCode.UnprocessableContent) => new(errors, statusCode);
}
