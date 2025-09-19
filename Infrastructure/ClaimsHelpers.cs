using System.Security.Claims;

namespace Koi.Tourism.Infrastructure
{
    public static class ClaimsHelpers
    {
        public static string GetUserId(this ClaimsPrincipal user)
            => user.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }
}
