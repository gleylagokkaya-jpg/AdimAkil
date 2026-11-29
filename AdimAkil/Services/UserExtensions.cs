using System.Security.Claims;

namespace AdimAkil.Services
{
    public static class UserExtensions
    {
        public static int? GetUserId(this ClaimsPrincipal user)
        {
            var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out var id) ? id : null;
        }

        public static string GetEmail(this ClaimsPrincipal user) =>
            user.FindFirstValue(ClaimTypes.Email) ?? string.Empty;

        public static string GetFullName(this ClaimsPrincipal user) =>
            user.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

        public static string GetPhone(this ClaimsPrincipal user) =>
            user.FindFirstValue(ClaimTypes.MobilePhone) ?? string.Empty;
    }
}
