using Microsoft.EntityFrameworkCore;
using Microsoft.Playwright;
using Nad.Tests.Infrastruktur;
using Nad.Web.Data;
using static Microsoft.Playwright.Assertions;

namespace Nad.Tests.E2E;

/// <summary>UC-003 im Browser: Anmeldung, Route-Berechtigung und Filter.</summary>
[Collection(PostgresCollection.Name)]
public sealed class UC003ZugriffsprotokollEinsehenIT(PostgresFixture postgres) : IAsyncLifetime
{
    private readonly BrowserFixture browser = new();

    public async Task InitializeAsync()
    {
        await browser.StartenAsync(postgres);
        await using var db = new NadDbContext(PostgresFixture.Optionen(browser.Verbindung));
        var anna = new Person
        {
            AhvNummer = DemoDaten.Ahv("123456789"), Name = "Muster", Vorname = "Anna", Geburtsdatum = new(1985, 3, 12),
            Strasse = "Bahnhofstrasse", Postleitzahl = 3011, Ort = "Bern", Wohnsitzgemeinde = 351, Stichtag = new(2026, 10, 1),
        };
        db.Personen.Add(anna);
        await db.SaveChangesAsync();
        db.Protokolleintraege.AddRange(
            new Protokolleintrag { Zeitpunkt = Zeit.Jetzt.AddDays(-1), BenutzerId = 3, BerechtigteStelleId = 1, ZweckId = 1,
                Identifikationsmerkmale = $"AHV-Nummer {anna.AhvNummer}", AnzahlTreffer = 1, PersonId = anna.Id },
            new Protokolleintrag { Zeitpunkt = Zeit.Jetzt.AddHours(-1), BenutzerId = 4, BerechtigteStelleId = 2, ZweckId = 2,
                Identifikationsmerkmale = "Meier, Peter, 12.03.1970", AnzahlTreffer = 2 });
        await db.SaveChangesAsync();
    }

    public Task DisposeAsync() => browser.DisposeAsync();

    [Fact]
    [UseCase("UC-003")]
    public async Task DatenschutzverantwortlicheFiltertNachAhvNummer()
    {
        var page = await browser.AngemeldetAsync("d.weber");

        await page.GetByRole(AriaRole.Link, new() { Name = "Zugriffsprotokoll" }).First.ClickAsync();
        await Expect(page.GetByRole(AriaRole.Status)).ToHaveTextAsync("2 Protokolleinträge");
        var filtern = page.GetByRole(AriaRole.Button, new() { Name = "Filtern" });
        await Expect(filtern).ToBeEnabledAsync(); // die Maske ist interaktiv

        await page.GetByLabel("AHV-Nummer der gefundenen Person").FillAsync(DemoDaten.Ahv("123456789"));
        await filtern.ClickAsync();

        await Expect(page.GetByRole(AriaRole.Status)).ToHaveTextAsync("1 Protokolleinträge");
        await Expect(page.Locator("tbody tr")).ToContainTextAsync("Sandra Keller");
    }

    [Fact]
    [UseCase("UC-003", Scenario = "A1: Keine Berechtigung", BusinessRules = ["BR-001"], Requirements = ["NFR-002"])]
    public async Task SachbearbeitendeSiehtKeinZugriffsprotokoll()
    {
        var page = await browser.AngemeldetAsync("s.keller");

        await page.GotoAsync("/zugriffsprotokoll");

        await Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Kein Zugriff" })).ToBeVisibleAsync();
        await Expect(page.Locator("table")).ToHaveCountAsync(0);
        await Expect(page.GetByRole(AriaRole.Link, new() { Name = "Zugriffsprotokoll" })).ToHaveCountAsync(0);
    }

    [Fact]
    [UseCase("UC-003", Requirements = ["NFR-002"])]
    public async Task OhneAnmeldungGehtEsZurAnmeldung()
    {
        var context = await browser.Browser.NewContextAsync(new() { BaseURL = browser.BaseUrl });
        var page = await context.NewPageAsync();

        await page.GotoAsync("/zugriffsprotokoll");

        await Expect(page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/anmelden\\?returnUrl=%2Fzugriffsprotokoll", System.Text.RegularExpressions.RegexOptions.IgnoreCase));
        await Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Anmelden" })).ToBeVisibleAsync();
    }
}
