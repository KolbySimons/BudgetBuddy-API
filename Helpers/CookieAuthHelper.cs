using System.Security.Claims;

namespace budgetbuddy.API.Helpers
{
    /// <summary>
    /// Simple helper for cookie authentication
    /// </summary>
    public static class CookieAuthHelper
    {
        /// <summary>
        /// Get user ID from current user claims
        /// </summary>
        public static Guid GetUserId(ClaimsPrincipal user)
        {
            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
                throw new UnauthorizedAccessException("User ID not found in claims");
            return Guid.Parse(userIdClaim);
        }

        /// <summary>
        /// Get user email from current user claims
        /// </summary>
        public static string? GetUserEmail(ClaimsPrincipal user)
        {
            return user.FindFirst(ClaimTypes.Email)?.Value;
        }
    }
}