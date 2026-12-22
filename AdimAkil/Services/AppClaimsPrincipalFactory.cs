using System.Security.Claims;
using AdimAkil.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace AdimAkil.Services
{
    public class AppClaimsPrincipalFactory : UserClaimsPrincipalFactory<AppUser, AppRole>
    {
        public AppClaimsPrincipalFactory(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager,
            IOptions<IdentityOptions> options) : base(userManager, roleManager, options)
        {
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            identity.AddClaim(new Claim(UserExtensions.FullNameClaim, user.FullName ?? string.Empty));
            identity.AddClaim(new Claim(ClaimTypes.MobilePhone, user.PhoneNumber ?? string.Empty));
            if (!identity.HasClaim(c => c.Type == ClaimTypes.Email) && !string.IsNullOrEmpty(user.Email))
                identity.AddClaim(new Claim(ClaimTypes.Email, user.Email));
            return identity;
        }
    }
}
