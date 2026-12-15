using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;

namespace Nad.Tests.Infrastruktur;

/// <summary>Die Anwendung auf Kestrel (HTTPS, freier Port) gegen eine eigene Datenbank, dazu ein Chromium.</summary>
public sealed class BrowserFixture : IAsyncLifetime
{
    private IPlaywright playwright = null!;
    public NadWebFactory Factory { get; private set; } = null!;
    public IBrowser Browser { get; private set; } = null!;
    public string BaseUrl { get; private set; } = null!;
    public string Verbindung { get; private set; } = null!;

    public async Task StartenAsync(PostgresFixture postgres)
    {
        if (Factory is not null) return;
        Verbindung = await postgres.NeueVerbindungAsync();
        Factory = new NadWebFactory(Verbindung);
        Factory.UseKestrel(o => o.Listen(System.Net.IPAddress.Loopback, 0, l => l.UseHttps()));
        Factory.StartServer();
        BaseUrl = Factory.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First()
            .Replace("127.0.0.1", "localhost"); // das Entwicklerzertifikat lautet auf localhost
        playwright = await Playwright.CreateAsync();
        Browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        if (Browser is not null) await Browser.DisposeAsync();
        playwright?.Dispose();
        if (Factory is not null) await Factory.DisposeAsync();
    }

    public async Task<IPage> AngemeldetAsync(string benutzername)
    {
        var context = await Browser.NewContextAsync(new() { BaseURL = BaseUrl, Locale = "de-CH", TimezoneId = "Europe/Zurich" });
        var page = await context.NewPageAsync();
        await page.GotoAsync("/anmelden");
        await page.GetByLabel("Benutzername").FillAsync(benutzername);
        await page.GetByLabel("Passwort").FillAsync(NadWebFactory.TestPasswort);
        await page.GetByRole(AriaRole.Button, new() { Name = "Anmelden" }).ClickAsync();
        await page.WaitForURLAsync(u => !u.Contains("/anmelden"));
        return page;
    }
}
