namespace Domain.Exceptions;

public class NotFoundException(string message) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = HttpStatusCode.NotFound;
}