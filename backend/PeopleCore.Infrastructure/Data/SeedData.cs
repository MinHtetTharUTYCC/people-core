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
        const string adminPassword = "Admin@123";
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
            var result = await userManager.CreateAsync(admin, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, RoleConstants.Admin);
            }
            else
            {
                throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        await EnsureSeedPasswordAsync(userManager, admin, adminPassword);

        // Seed HR user
        var hrEmail = "hr@peoplecore.com";
        const string hrPassword = "Hr@12345";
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
            var hrResult = await userManager.CreateAsync(hr, hrPassword);
            if (hrResult.Succeeded)
            {
                await userManager.AddToRoleAsync(hr, RoleConstants.HR);
            }
            else
            {
                throw new Exception(string.Join(", ", hrResult.Errors.Select(e => e.Description)));
            }
        }
        await EnsureSeedPasswordAsync(userManager, hr, hrPassword);
    }

    private static async Task EnsureSeedPasswordAsync(
        UserManager<ApplicationUser> userManager,
        ApplicationUser user,
        string password)
    {
        // Seed passwords are authoritative; leave matching passwords untouched.
        if (await userManager.CheckPasswordAsync(user, password))
        {
            return;
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Failed to synchronize seed password for {user.Email}: " +
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }
}
