using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Playwright;
using Nad.Tests.Infrastruktur;
using Nad.Web.Data;
using static Microsoft.Playwright.Assertions;

namespace Nad.Tests.E2E;

/// <summary>UC-002 im Browser: Anmeldung und Route-Berechtigung. Die Abfrage selbst deckt TC-001 ab.</summary>
[Collection(PostgresCollection.Name)]
public sealed class UC002AdresseAbfragenIT(PostgresFixture postgres) : IAsyncLifetime
{
    private readonly BrowserFixture browser = new();

    public Task InitializeAsync() => browser.StartenAsync(postgres);

    public Task DisposeAsync() => browser.DisposeAsync();

    [Fact]
    [UseCase("UC-002", Scenario = "A1: Keine Berechtigung", BusinessRules = ["BR-005"], Requirements = ["NFR-002"])]
    public async Task DatenschutzverantwortlicheHatKeinenZugriff()
    {
        var page = await browser.AngemeldetAsync("d.weber");

        await page.GotoAsync("/adresse-abfragen");

        await Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Kein Zugriff" })).ToBeVisibleAsync();
        await Expect(page.GetByRole(AriaRole.Form, new() { Name = "Abfrage" })).ToHaveCountAsync(0);
        await Expect(page.GetByRole(AriaRole.Region, new() { Name = "Ergebnis" })).ToHaveCountAsync(0);
        await Expect(page.GetByRole(AriaRole.Link, new() { Name = "Adresse abfragen" })).ToHaveCountAsync(0);

        await using var db = new NadDbContext(PostgresFixture.Optionen(browser.Verbindung));
        Assert.Equal(0, await db.Protokolleintraege.CountAsync());
    }

    [Fact]
    [UseCase("UC-002", Requirements = ["NFR-002"])]
    public async Task OhneAnmeldungGehtEsZurAnmeldung()
    {
        var context = await browser.Browser.NewContextAsync(new() { BaseURL = browser.BaseUrl });
        var page = await context.NewPageAsync();

        await page.GotoAsync("/adresse-abfragen");

        await Expect(page).ToHaveURLAsync(new Regex("/anmelden\\?returnUrl=%2Fadresse-abfragen", RegexOptions.IgnoreCase));
        await Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Anmelden" })).ToBeVisibleAsync();
    }
}
