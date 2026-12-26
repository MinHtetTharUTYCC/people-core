using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using PeopleCore.Domain.Departments;
using PeopleCore.Domain.Employees;
using PeopleCore.Domain.Identity;
using Xunit;
using AppDbContext = PeopleCore.Infrastructure.Data.DbContext;

namespace PeopleCore.Api.Tests;

public sealed class AuthFactory : WebApplicationFactory<Program>
{
    public bool HttpBrowser { get; init; }
    private readonly SqliteConnection connection = new($"Data Source=auth-tests-{Guid.NewGuid():N};Mode=Memory;Cache=Shared");
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        connection.Open();
        builder.UseEnvironment("Testing");
        builder.ConfigureLogging(logging => logging.ClearProviders().AddConsole());
        builder.ConfigureServices(services =>
        {
            services.AddDataProtection().UseEphemeralDataProtectionProvider();
            if (HttpBrowser)
            {
                services.ConfigureApplicationCookie(options => options.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.SameAsRequest);
                services.Configure<Microsoft.AspNetCore.Antiforgery.AntiforgeryOptions>(options => options.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.SameAsRequest);
            }
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.RemoveAll<AppDbContext>();
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(connection.ConnectionString));
            services.Configure<SecurityStampValidatorOptions>(options =>
                options.ValidationInterval = HttpBrowser ? TimeSpan.FromMinutes(30) : TimeSpan.Zero);
        });
    }
    public HttpClient Browser() => CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false
    });
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) connection.Dispose();
    }
}

public sealed class AuthTests : IClassFixture<AuthFactory>
{
    private readonly AuthFactory factory;
    public AuthTests(AuthFactory factory) => this.factory = factory;

    private static async Task<HttpResponseMessage> Post(HttpClient client, string path, object body)
    {
        var csrf = await client.GetFromJsonAsync<JsonElement>("/api/auth/csrf");
        using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body) };
        request.Headers.Add("X-CSRF-TOKEN", csrf.GetProperty("data").GetProperty("requestToken").GetString());
        return await client.SendAsync(request);
    }

    private static Task<HttpResponseMessage> Login(HttpClient client, bool rememberMe = false,
        string email = "hr@peoplecore.com", string password = "Hr@12345") =>
        Post(client, "/api/auth/login", new { email, password, rememberMe });

    private AuthenticationTicket Ticket(HttpResponseMessage response)
    {
        var cookie = response.Headers.GetValues("Set-Cookie").Single(x => x.StartsWith("PeopleCore.Auth="));
        var value = cookie.Split(';')[0]["PeopleCore.Auth=".Length..];
        return factory.Services.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(IdentityConstants.ApplicationScheme).TicketDataFormat.Unprotect(value)!;
    }

    [Theory]
    [InlineData(false, 8)]
    [InlineData(true, 168)]
    public async Task Login_sets_cookie_lifetime_and_me_restores_roles(bool rememberMe, int hours)
    {
        using var client = factory.Browser();
        var login = await Login(client, rememberMe);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var cookie = login.Headers.GetValues("Set-Cookie").Single(x => x.StartsWith("PeopleCore.Auth="));
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=lax", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("path=/", cookie);
        Assert.Equal(rememberMe, cookie.Contains("expires=", StringComparison.OrdinalIgnoreCase));
        var ticket = Ticket(login);
        Assert.Equal(rememberMe, ticket.Properties.IsPersistent);
        Assert.False(ticket.Properties.AllowRefresh);
        Assert.InRange((ticket.Properties.ExpiresUtc!.Value - ticket.Properties.IssuedUtc!.Value).TotalHours, hours - .01, hours + .01);
        var body = await login.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(body.GetProperty("data").TryGetProperty("token", out _));
        var me = await client.GetFromJsonAsync<JsonElement>("/api/auth/me");
        Assert.Equal("hr@peoplecore.com", me.GetProperty("data").GetProperty("email").GetString());
        Assert.Contains("HR", me.GetProperty("data").GetProperty("roles").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/departments")).StatusCode);
    }

    [Fact]
    public async Task Invalid_credentials_and_unauthenticated_requests_do_not_redirect()
    {
        using var client = factory.Browser();
        Assert.Equal(HttpStatusCode.BadRequest, (await Login(client, password: "wrong")).StatusCode);
        var me = await client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
        Assert.Null(me.Headers.Location);
    }

    [Fact]
    public async Task Missing_employee_profile_does_not_mean_session_expired()
    {
        using var client = factory.Browser();
        await Login(client);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/attendance")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/auth/me")).StatusCode);
    }

    [Theory]
    [InlineData("/api/auth/login")]
    [InlineData("/api/auth/register")]
    [InlineData("/api/auth/logout")]
    public async Task Unsafe_requests_require_csrf(string path)
    {
        using var client = factory.Browser();
        var body = new { email = "hr@peoplecore.com", password = "Hr@12345", firstName = "Test", lastName = "User", role = "Employee" };
        var missing = await client.PostAsJsonAsync(path, body);
        Assert.Equal(HttpStatusCode.BadRequest, missing.StatusCode);
        Assert.Contains("Request protection", await missing.Content.ReadAsStringAsync());
        using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body) };
        request.Headers.Add("X-CSRF-TOKEN", "invalid");
        var invalid = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.Contains("Request protection", await invalid.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Authenticated_mutations_require_csrf_and_health_uses_cookie_scheme()
    {
        using var client = factory.Browser();
        await Login(client);
        var rejected = await client.PostAsJsonAsync("/api/departments", new { name = "CSRF test", code = "CSRF" });
        Assert.Equal(HttpStatusCode.BadRequest, rejected.StatusCode);
        Assert.Contains("Request protection", await rejected.Content.ReadAsStringAsync());
        var accepted = await Post(client, "/api/departments", new { name = "CSRF test", code = "CSRF" });
        Assert.Equal(HttpStatusCode.Created, accepted.StatusCode);
        var health = await client.GetFromJsonAsync<JsonElement>("/api/health/auth");
        Assert.Equal(IdentityConstants.ApplicationScheme, health.GetProperty("scheme").GetString());
    }

    [Fact]
    public async Task Registration_logs_in_employee_and_cannot_grant_hr()
    {
        using var client = factory.Browser();
        var email = $"employee-{Guid.NewGuid():N}@example.com";
        var response = await Post(client, "/api/auth/register", new { email, password = "Employee@123", firstName = "Test", lastName = "User", role = "Employee" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.False(Ticket(response).Properties.IsPersistent);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/auth/me")).StatusCode);
        var forbidden = await client.GetAsync("/api/departments");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Null(forbidden.Headers.Location);
        var escalation = await Post(client, "/api/auth/register", new { email = "bad@example.com", password = "Employee@123", firstName = "Test", lastName = "User", role = "HR" });
        Assert.Equal(HttpStatusCode.BadRequest, escalation.StatusCode);
    }

    [Fact]
    public async Task Logout_clears_cookie_and_requires_fresh_authenticated_csrf()
    {
        using var client = factory.Browser();
        var before = await client.GetFromJsonAsync<JsonElement>("/api/auth/csrf");
        Assert.Equal(HttpStatusCode.OK, (await Login(client)).StatusCode);
        using var stale = new HttpRequestMessage(HttpMethod.Post, "/api/auth/logout") { Content = JsonContent.Create(new { }) };
        stale.Headers.Add("X-CSRF-TOKEN", before.GetProperty("data").GetProperty("requestToken").GetString());
        Assert.Equal(HttpStatusCode.BadRequest, (await client.SendAsync(stale)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await Post(client, "/api/auth/logout", new { })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public async Task Inactive_user_is_rejected_at_login_and_cookie_validation()
    {
        using var client = factory.Browser();
        await Login(client);
        using var scope = factory.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = (await users.FindByEmailAsync("hr@peoplecore.com"))!;
        user.IsActive = false;
        Assert.True((await users.UpdateAsync(user)).Succeeded);
        try
        {
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await Login(client)).StatusCode);
        }
        finally { user.IsActive = true; await users.UpdateAsync(user); }
    }

    [Fact]
    public async Task Password_reset_invalidates_cookie_on_stamp_validation()
    {
        using var client = factory.Browser();
        await Login(client);
        using var scope = factory.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = (await users.FindByEmailAsync("hr@peoplecore.com"))!;
        var token = await users.GeneratePasswordResetTokenAsync(user);
        Assert.True((await users.ResetPasswordAsync(user, token, "Hr@12345")).Succeeded);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public async Task Expired_ticket_is_rejected()
    {
        using var client = factory.Browser();
        var ticket = Ticket(await Login(client));
        ticket.Properties.IssuedUtc = DateTimeOffset.UtcNow.AddHours(-9);
        ticket.Properties.ExpiresUtc = DateTimeOffset.UtcNow.AddHours(-1);
        var options = factory.Services.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>().Get(IdentityConstants.ApplicationScheme);
        using var expiredClient = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost"), HandleCookies = false, AllowAutoRedirect = false });
        expiredClient.DefaultRequestHeaders.Add("Cookie", "PeopleCore.Auth=" + options.TicketDataFormat.Protect(ticket));
        Assert.Equal(HttpStatusCode.Unauthorized, (await expiredClient.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public async Task Employee_claim_survives_security_stamp_principal_regeneration()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var department = new Department { Name = "Test", Code = "TEST" };
        var position = new Position { Title = "Test", Department = department };
        var employee = new Employee { Email = "admin@peoplecore.com", FirstName = "Test", LastName = "Admin", Department = department, Position = position };
        db.Employees.Add(employee);
        await db.SaveChangesAsync();
        using var client = factory.Browser();
        var login = await Login(client, email: "admin@peoplecore.com", password: "Admin@123");
        Assert.Equal(employee.Id.ToString(), Ticket(login).Principal.FindFirstValue("employee_id"));
        // Validation interval is zero: this request regenerates the Identity principal.
        var me = await client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        var renewed = Ticket(me);
        Assert.Equal(employee.Id.ToString(), renewed.Principal.FindFirstValue("employee_id"));
        Assert.Equal(Ticket(login).Properties.ExpiresUtc, renewed.Properties.ExpiresUtc);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/attendance")).StatusCode);
    }
}
