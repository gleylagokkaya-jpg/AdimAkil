using System.Security.Claims;

namespace AdimAkil.Services
{
    public static class UserExtensions
    {
        public const string FullNameClaim = "FullName";

        public static int? GetUserId(this ClaimsPrincipal user)
        {
            var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out var id) ? id : null;
        }

        public static string GetEmail(this ClaimsPrincipal user) =>
            user.FindFirstValue(ClaimTypes.Email) ?? user.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

        public static string GetFullName(this ClaimsPrincipal user) =>
            user.FindFirstValue(FullNameClaim) ?? user.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

        public static string GetFirstName(this ClaimsPrincipal user) =>
            GetFullName(user).Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? string.Empty;

        public static string GetPhone(this ClaimsPrincipal user) =>
            user.FindFirstValue(ClaimTypes.MobilePhone) ?? string.Empty;

        public static bool IsPanelUser(this ClaimsPrincipal user) =>
            user.IsInRole(Models.AppRoles.Admin) || user.IsInRole(Models.AppRoles.Staff);
    }
}
