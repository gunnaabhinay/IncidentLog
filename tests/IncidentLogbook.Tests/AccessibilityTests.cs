using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using IncidentLogbook.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using Xunit;

// Fake data, so these tests run without SQL Server.
public class FakeStore : IIncidentStore
{
    public Task<List<IncidentRow>> SearchAsync(int i, DateOnly f, DateOnly t) =>
        Task.FromResult(new List<IncidentRow> { new(1, DateTime.Today, "Safety", "Open", "Wet floor") });
    public Task<IncidentInput?> GetAsync(int id) => Task.FromResult<IncidentInput?>(null);
    public Task<int> SaveAsync(IncidentInput input, string user) => Task.FromResult(1);
}

public class App : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureTestServices(s => s.AddScoped<IIncidentStore, FakeStore>());
    }
}

public class AccessibilityTests
{
    [Fact]
    public async Task Pages_have_no_axe_violations()
    {
        using var app = new App();
        app.UseKestrel(0);
        app.StartServer();
        var url = app.ClientOptions.BaseAddress.ToString().TrimEnd('/');

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new()
        {
            ExecutablePath = Environment.GetEnvironmentVariable("CHROMIUM_PATH")
        });
        var page = await browser.NewPageAsync();

        await page.GotoAsync($"{url}/Login");
        await Check(page);
        await page.GetByRole(AriaRole.Button, new() { Name = "Sign in as Editor" }).ClickAsync();
        await Check(page);                       // search page
        await page.GotoAsync($"{url}/Edit");
        await Check(page);                       // empty form
        await page.GetByRole(AriaRole.Button, new() { Name = "Save incident" }).ClickAsync();
        await page.GetByRole(AriaRole.Alert).WaitForAsync();
        await Check(page);                       // form with errors
    }

    private static async Task Check(IPage page)
    {
        var result = await page.RunAxe(new AxeRunOptions
        {
            RunOnly = new RunOnlyOptions { Type = "tag", Values = ["wcag2a", "wcag2aa", "wcag21a", "wcag21aa"] }
        });
        Assert.True(result.Violations.Length == 0, page.Url + ": " +
            string.Join("; ", result.Violations.Select(v => $"{v.Id}: {v.Help}")));
    }
}
