namespace Domain.ExtensionMethods;

public static class ClaimsPrincipalExtensions
{
    public static string GetUserId(this ClaimsPrincipal principal) =>
        principal.FindFirst("uid")?.Value ?? string.Empty;
}
