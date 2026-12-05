using System.Security.Claims;

namespace PharmaPro.API.Extensions;

/// <summary>
/// Extension methods on ClaimsPrincipal so controllers can read the current
/// user's Id and Role from the JWT without repeating boilerplate.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    /// <summary>Returns the UserId from the NameIdentifier claim. Throws if not authenticated.</summary>
    public static int GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub")
            ?? throw new InvalidOperationException("UserId claim not found in token.");
        return int.Parse(value);
    }

    public static string GetRole(this ClaimsPrincipal principal) =>
        principal.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
}
