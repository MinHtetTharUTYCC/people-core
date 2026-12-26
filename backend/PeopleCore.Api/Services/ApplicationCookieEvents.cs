using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using PeopleCore.Application.Common;
using PeopleCore.Domain.Identity;

namespace PeopleCore.Api.Services;

public sealed class ApplicationCookieEvents(UserManager<ApplicationUser> users) : CookieAuthenticationEvents
{
    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        // Keep Identity's periodic password/security-stamp checks and claims regeneration.
        await SecurityStampValidator.ValidatePrincipalAsync(context);
        if (context.Principal is null) return;
        var user = await users.GetUserAsync(context.Principal);
        if (user is null || !user.IsActive)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
        }
    }

    public override Task RedirectToLogin(RedirectContext<CookieAuthenticationOptions> context) =>
        WriteError(context, StatusCodes.Status401Unauthorized, "Authentication required");

    public override Task RedirectToAccessDenied(RedirectContext<CookieAuthenticationOptions> context) =>
        WriteError(context, StatusCodes.Status403Forbidden, "Access denied");

    private static Task WriteError(RedirectContext<CookieAuthenticationOptions> context, int status, string message)
    {
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(ApiResponse<object>.Error(message));
    }
}
