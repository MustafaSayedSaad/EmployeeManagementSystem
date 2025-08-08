namespace Domain.Exceptions;

public class UserFriendlyException(string message) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = HttpStatusCode.UnprocessableEntity;
}
