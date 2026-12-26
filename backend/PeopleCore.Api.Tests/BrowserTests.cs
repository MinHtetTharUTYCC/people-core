using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using PeopleCore.Domain.Departments;
using PeopleCore.Domain.Employees;
using Xunit;
using AppDbContext = PeopleCore.Infrastructure.Data.DbContext;

namespace PeopleCore.Api.Tests;

public sealed class BrowserFactAttribute : FactAttribute
{
    public BrowserFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("PEOPLECORE_BROWSER_TESTS") != "1")
            Skip = "Set PEOPLECORE_BROWSER_TESTS=1 and start the frontend to run Playwright against isolated SQLite.";
    }
}

public sealed class BrowserTests
{
    [BrowserFact]
    public async Task Browser_authentication_flow()
    {
        using var factory = new AuthFactory { HttpBrowser = true };
        factory.UseKestrel(0);
        using var client = factory.CreateClient();
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var department = new Department { Name = "Browser Test", Code = "BROWSER" };
            db.Employees.Add(new Employee
            {
                Email = "hr@peoplecore.com", FirstName = "HR", LastName = "Test", Department = department,
                Position = new Position { Title = "HR", Department = department }
            });
            await db.SaveChangesAsync();
        }
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !Directory.Exists(Path.Combine(root.FullName, "frontend"))) root = root.Parent;
        Assert.NotNull(root);
        var start = new ProcessStartInfo("node")
        {
            WorkingDirectory = Path.Combine(root.FullName, "frontend"),
            RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true
        };
        start.ArgumentList.Add("tests/auth.e2e.mjs");
        start.ArgumentList.Add(client.BaseAddress!.ToString());
        using var process = Process.Start(start)!;
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        try { await process.WaitForExitAsync(timeout.Token); }
        catch { process.Kill(entireProcessTree: true); throw; }
        Assert.True(process.ExitCode == 0, await stdout + "\n" + await stderr);
    }
}
