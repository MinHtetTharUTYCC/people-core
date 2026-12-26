using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PeopleCore.Domain.Identity;
using AppDbContext = PeopleCore.Infrastructure.Data.DbContext;

namespace PeopleCore.Api.Services;

public sealed class ApplicationClaimsPrincipalFactory(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IOptions<IdentityOptions> options,
    AppDbContext db) : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>(userManager, roleManager, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        var employeeId = await db.Employees.Where(e => e.Email == user.Email)
            .Select(e => (int?)e.Id).FirstOrDefaultAsync();
        if (employeeId.HasValue)
            identity.AddClaim(new Claim("employee_id", employeeId.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)));
        return identity;
    }
}
