using Microsoft.AspNetCore.Identity;
using PeopleCore.Application.Identity;
using PeopleCore.Domain.Identity;

namespace PeopleCore.Infrastructure.Data;

public static class SeedData
{
    public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in RoleConstants.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    public static async Task SeedSuperUsersAsync(UserManager<ApplicationUser> userManager)
    {
        // Seed Admin user
        var adminEmail = "admin@peoplecore.com";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "System",
                LastName = "Administrator",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, RoleConstants.Admin);
            }
            else
            {
                throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        // Seed HR user
        var hrEmail = "hr@peoplecore.com";
        var hr = await userManager.FindByEmailAsync(hrEmail);
        if (hr == null)
        {
            hr = new ApplicationUser
            {
                UserName = hrEmail,
                Email = hrEmail,
                FirstName = "HR",
                LastName = "Manager",
                EmailConfirmed = true
            };
            var hrResult = await userManager.CreateAsync(hr, "Hr@123");
            if (hrResult.Succeeded)
            {
                await userManager.AddToRoleAsync(hr, RoleConstants.HR);
            }
            else
            {
                throw new Exception(string.Join(", ", hrResult.Errors.Select(e => e.Description)));
            }
        }
    }
}
