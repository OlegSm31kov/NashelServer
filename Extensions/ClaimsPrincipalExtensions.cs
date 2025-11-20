using System.Security.Claims;

namespace NashelServer.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static Guid GetUserId(this ClaimsPrincipal user)
        {
            if (user == null) return Guid.Empty;

            // Попробуем несколько стандартных claim-имен
            var claim = user.FindFirst(ClaimTypes.NameIdentifier)
                     ?? user.FindFirst("sub")
                     ?? user.FindFirst("id")
                     ?? user.FindFirst("userId");

            if (claim == null) return Guid.Empty;
            return Guid.TryParse(claim.Value, out var id) ? id : Guid.Empty;
        }
    }
}
