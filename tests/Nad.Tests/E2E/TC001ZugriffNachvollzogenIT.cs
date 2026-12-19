using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Playwright;
using Nad.Tests.Infrastruktur;
using static Microsoft.Playwright.Assertions;

namespace Nad.Tests.E2E;

/// <summary>
/// TC-001 Zugriff nachvollzogen (BP-001): Zuzug über die Schnittstelle (UC-001), Abfrage im Browser (UC-002),
/// Prüfung im Zugriffsprotokoll (UC-003).
/// </summary>
/// <remarks>
/// Nachbedingungen: Person, Adressmutation und Protokolleintrag bleiben in der eigenen Datenbank dieses Tests, die nach
/// dem Lauf als Ganzes verworfen wird; Protokolleinträge können nicht gelöscht werden (NFR-003).
/// </remarks>
[Collection(PostgresCollection.Name)]
public sealed class TC001ZugriffNachvollzogenIT(PostgresFixture postgres) : IAsyncLifetime
{
    private const string AhvNummer = "756.5556.6677.78";

    private readonly BrowserFixture browser = new();

    public Task InitializeAsync() => browser.StartenAsync(postgres);

    public Task DisposeAsync() => browser.DisposeAsync();

    [Fact(DisplayName = "TC-001: Zugriff nachvollzogen")]
    [TestCase("TC-001")]
    public async Task ZugriffNachvollzogen()
    {
        // Step 1: Zuzug liefern
        var antwort = await ZuzugLiefernAsync();

        // Step 2: Übernahme prüfen
        await UebernahmePruefenAsync(antwort);

        // Step 3: Adresse abfragen
        var sachbearbeitende = await AdresseAbfragenAsync();

        // Step 4: Adresse prüfen
        await AdressePruefenAsync(sachbearbeitende);

        // Step 5: Zugriffsprotokoll filtern
        var datenschutz = await ZugriffsprotokollFilternAsync();

        // Step 6: Abfrage im Protokoll prüfen
        await AbfrageImProtokollPruefenAsync(datenschutz);
    }

    private async Task<HttpResponseMessage> ZuzugLiefernAsync()
    {
        using var client = new HttpClient { BaseAddress = new Uri(browser.BaseUrl) };
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic",
            Convert.ToBase64String(Encoding.UTF8.GetBytes($"register-bern:{NadWebFactory.TestPasswort}")));
        return await client.PostAsJsonAsync("/api/adressmutationen", new
        {
            bfsNummer = 351, mutationsart = "Zuzug", stichtag = "2026-12-01", ahvNummer = AhvNummer,
            name = "Testfall", vorname = "Lena", geburtsdatum = "1990-07-14",
            strasse = "Bahnhofstrasse", hausnummer = "12", postleitzahl = 3011, ort = "Bern",
        });
    }

    private static async Task UebernahmePruefenAsync(HttpResponseMessage antwort)
    {
        Assert.Equal(HttpStatusCode.OK, antwort.StatusCode);
        var bestaetigung = await antwort.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(bestaetigung.GetProperty("wirksam").GetBoolean());
    }

    private async Task<IPage> AdresseAbfragenAsync()
    {
        var page = await browser.AngemeldetAsync("s.keller");
        await page.GetByRole(AriaRole.Link, new() { Name = "Adresse abfragen" }).First.ClickAsync();
        var abfragen = page.GetByRole(AriaRole.Button, new() { Name = "Abfragen" });
        await Expect(abfragen).ToBeEnabledAsync(); // die Maske ist interaktiv

        var zweck = page.GetByLabel("Zweck");
        var steuerveranlagung = zweck.Locator("option", new() { HasText = "Steuerveranlagung" });
        await zweck.SelectOptionAsync((await steuerveranlagung.GetAttributeAsync("value"))!);
        await page.GetByLabel("AHV-Nummer", new() { Exact = true }).CheckAsync();
        await page.GetByLabel("AHV-Nummer *").FillAsync(AhvNummer);
        await abfragen.ClickAsync();
        return page;
    }

    private static async Task AdressePruefenAsync(IPage page)
    {
        var ergebnis = page.GetByRole(AriaRole.Region, new() { Name = "Ergebnis" });
        await Expect(ergebnis.Locator(".person-name")).ToContainTextAsync("Testfall Lena");
        await Expect(ergebnis.Locator(".adresse").First).ToHaveTextAsync("Bahnhofstrasse 12, 3011 Bern");
        await Expect(ergebnis.Locator(".adresse").Nth(1)).ToContainTextAsync("Wohnsitzgemeinde: Bern");
    }

    private async Task<IPage> ZugriffsprotokollFilternAsync()
    {
        var page = await browser.AngemeldetAsync("d.weber");
        await page.GetByRole(AriaRole.Link, new() { Name = "Zugriffsprotokoll" }).First.ClickAsync();
        var filtern = page.GetByRole(AriaRole.Button, new() { Name = "Filtern" });
        await Expect(filtern).ToBeEnabledAsync();
        await page.GetByLabel("AHV-Nummer der gefundenen Person").FillAsync(AhvNummer);
        await filtern.ClickAsync();
        return page;
    }

    private static async Task AbfrageImProtokollPruefenAsync(IPage page)
    {
        // Validierung 1: genau ein Protokolleintrag
        await Expect(page.GetByRole(AriaRole.Status)).ToHaveTextAsync("1 Protokolleinträge");
        var zeilen = page.Locator("tbody tr");
        await Expect(zeilen).ToHaveCountAsync(1);

        // Validierung 2: die Abfrage aus Schritt 3 ist nachvollziehbar
        var zellen = zeilen.First.Locator("td");
        await Expect(zellen.Nth(1)).ToHaveTextAsync("Steueramt Kanton Bern");
        await Expect(zellen.Nth(2)).ToHaveTextAsync("Sandra Keller");
        await Expect(zellen.Nth(3)).ToHaveTextAsync("Steuerveranlagung");
        await Expect(zellen.Nth(5)).ToHaveTextAsync("1");
        await Expect(zellen.Nth(6)).ToContainTextAsync("Testfall Lena");
    }
}
