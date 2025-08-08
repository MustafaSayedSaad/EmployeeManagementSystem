namespace Domain.Exceptions;

public class BadRequestException(string message) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = HttpStatusCode.BadRequest;
}
