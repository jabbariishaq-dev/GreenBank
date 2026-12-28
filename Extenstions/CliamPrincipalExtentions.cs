
using System.Security.Claims;

namespace GreenBank.Extenstions;

public static class CliamPrincipalExtentions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(value);
    }
}
