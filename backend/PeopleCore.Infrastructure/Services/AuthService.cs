using Microsoft.AspNetCore.Identity;
using PeopleCore.Application.Common;
using PeopleCore.Application.Identity;
using PeopleCore.Application.Identity.DTOs;
using PeopleCore.Application.Identity.Services;
using PeopleCore.Domain.Identity;
using Microsoft.AspNetCore.Authentication;

namespace PeopleCore.Infrastructure.Services;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager)
    : IAuthService
{
    public async Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user == null || !user.IsActive)
        {
            return ApiResponse<AuthResponse>.Error("Invalid email or password");
        }

        var passwordValid = await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (!passwordValid.Succeeded)
        {
            return ApiResponse<AuthResponse>.Error("Invalid email or password");
        }

        var roles = await userManager.GetRolesAsync(user);
        await SignInAsync(user, request.RememberMe);

        return ApiResponse<AuthResponse>.Ok(new AuthResponse
        {
            Email = user.Email!,
            Roles = roles
        });
    }

    public async Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request)
    {
        if (!string.Equals(request.Role, RoleConstants.Employee, StringComparison.OrdinalIgnoreCase))
        {
            return ApiResponse<AuthResponse>.Error("Only Employee role is allowed for self-registration");
        }

        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
        {
            return ApiResponse<AuthResponse>.Error("Email already registered");
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => new ValidationError
            {
                Field = e.Code,
                Message = e.Description
            });
            return ApiResponse<AuthResponse>.Error("Registration failed", errors);
        }

        var roleResult = await userManager.AddToRoleAsync(user, RoleConstants.Employee);
        if (!roleResult.Succeeded)
            throw new InvalidOperationException("Unable to assign the Employee role.");

        var roles = await userManager.GetRolesAsync(user);
        await SignInAsync(user, rememberMe: false);

        return ApiResponse<AuthResponse>.Ok(new AuthResponse
        {
            Email = user.Email!,
            Roles = roles
        }, "Registration successful");
    }

    private Task SignInAsync(ApplicationUser user, bool rememberMe) =>
        signInManager.SignInAsync(user, new AuthenticationProperties
        {
            IsPersistent = rememberMe,
            AllowRefresh = false,
            ExpiresUtc = DateTimeOffset.UtcNow.Add(rememberMe ? TimeSpan.FromDays(7) : TimeSpan.FromHours(8))
        });
}
