using Bunit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Nad.Tests.Infrastruktur;
using Nad.Web.Data;
using Nad.Web.Features.UC003_ZugriffsprotokollEinsehen;

namespace Nad.Tests.UC003;

/// <summary>Die Maske «Zugriffsprotokoll» mit dem echten Handler gegen PostgreSQL.</summary>
[Collection(PostgresCollection.Name)]
public sealed class UC003ZugriffsprotokollEinsehenTest(PostgresFixture postgres) : BunitContext, IAsyncLifetime
{
    private DbContextOptions<NadDbContext> options = null!;
    private Person anna = null!;

    public async Task InitializeAsync()
    {
        options = await postgres.NeueDatenbankAsync();
        Services.AddSingleton(new UC003_Handler(new TestDbContextFactory(options), new FakeTimeProvider(Zeit.Jetzt)));
        var auth = AddAuthorization();
        auth.SetAuthorized("Daniel Weber");
        auth.SetRoles("Datenschutzverantwortliche");
        Renderer.SetRendererInfo(new Microsoft.AspNetCore.Components.RendererInfo("Server", isInteractive: true));

        await using var db = new NadDbContext(options);
        anna = new Person
        {
            AhvNummer = DemoDaten.Ahv("123456789"), Name = "Muster", Vorname = "Anna", Geburtsdatum = new(1985, 3, 12),
            Strasse = "Bahnhofstrasse", Postleitzahl = 3011, Ort = "Bern", Wohnsitzgemeinde = 351, Stichtag = new(2026, 10, 1),
        };
        db.Personen.Add(anna);
        await db.SaveChangesAsync();
    }

    Task IAsyncLifetime.DisposeAsync() => Task.CompletedTask;

    private async Task EintragAsync(DateTimeOffset zeitpunkt, long stelle = 1, int treffer = 1)
    {
        await using var db = new NadDbContext(options);
        db.Protokolleintraege.Add(new Protokolleintrag
        {
            Zeitpunkt = zeitpunkt, BenutzerId = stelle == 1 ? 3 : 4, BerechtigteStelleId = stelle, ZweckId = stelle == 1 ? 1 : 2,
            Identifikationsmerkmale = "AHV-Nummer", AnzahlTreffer = treffer, PersonId = treffer == 1 ? anna.Id : null,
        });
        await db.SaveChangesAsync();
    }

    [Fact]
    [UseCase("UC-003")]
    public async Task ZeigtProtokolleintraegeMitAnzahlUndGefundenerPerson()
    {
        await EintragAsync(Zeit.Jetzt.AddDays(-1), treffer: 1);
        await EintragAsync(Zeit.Jetzt.AddHours(-2), treffer: 2);

        var cut = Render<UC003_Page>();

        cut.WaitForAssertion(() => Assert.Equal("2 Protokolleinträge", cut.Find(".anzahl").TextContent));
        Assert.Equal(
            ["Zeitpunkt", "Berechtigte Stelle", "Sachbearbeitende", "Zweck", "Identifikationsmerkmale", "Anzahl Treffer", "Gefundene Person"],
            cut.FindAll("thead th").Select(th => th.TextContent));
        var zeilen = cut.FindAll("tbody tr");
        Assert.Equal("15.12.2026 09:00:00", zeilen[0].Children[0].TextContent); // neueste zuerst, Schweizer Zeit
        Assert.Equal("–", zeilen[0].Children[6].TextContent);
        Assert.Equal($"Muster Anna, {anna.AhvNummer}", zeilen[1].Children[6].TextContent);
        Assert.Equal("Sandra Keller", zeilen[1].Children[2].TextContent);
    }

    [Fact]
    [UseCase("UC-003")]
    public async Task FiltertNachBerechtigterStelle()
    {
        await EintragAsync(Zeit.Jetzt.AddDays(-1), stelle: 1);
        await EintragAsync(Zeit.Jetzt.AddDays(-1), stelle: 2);
        var cut = Render<UC003_Page>();
        cut.WaitForAssertion(() => Assert.Equal("2 Protokolleinträge", cut.Find(".anzahl").TextContent));

        cut.Find("#stelle").Change("2");
        cut.Find("button").Click();

        cut.WaitForAssertion(() => Assert.Equal("1 Protokolleinträge", cut.Find(".anzahl").TextContent));
        Assert.Equal("Zentrale Ausgleichsstelle", cut.Find("tbody tr").Children[1].TextContent);
    }

    [Fact]
    [UseCase("UC-003", Scenario = "A2: Keine Protokolleinträge zu den Filtern")]
    public async Task MeldetKeineProtokolleintraegeZuDenFiltern()
    {
        await EintragAsync(Zeit.Jetzt.AddDays(-1), stelle: 1);
        var cut = Render<UC003_Page>();
        cut.WaitForAssertion(() => cut.Find(".anzahl"));

        cut.Find("#stelle").Change("3");
        cut.Find("button").Click();

        cut.WaitForAssertion(() => Assert.Equal("Keine Protokolleinträge gefunden", cut.Find(".leer").TextContent));
        Assert.Empty(cut.FindAll("table"));
    }

    [Fact]
    [UseCase("UC-003", Scenario = "A3: Ungültiger Filter", BusinessRules = ["BR-004"])]
    public async Task MeldetEndeVorBeginnUndBehaeltAnzeige()
    {
        await EintragAsync(Zeit.Jetzt.AddDays(-1));
        var cut = Render<UC003_Page>();
        cut.WaitForAssertion(() => cut.Find(".anzahl"));

        cut.Find("#beginn").Change("2026-12-10");
        cut.Find("#ende").Change("2026-12-01");
        cut.Find("button").Click();

        cut.WaitForAssertion(() => Assert.Equal("Das Ende darf nicht vor dem Beginn liegen.", cut.Find(".invalid-feedback").TextContent));
        Assert.Contains("is-invalid", cut.Find("#ende").ClassName);
        Assert.Equal("1 Protokolleinträge", cut.Find(".anzahl").TextContent);
    }

    [Fact]
    [UseCase("UC-003", Scenario = "A3: Ungültiger Filter", BusinessRules = ["BR-003"])]
    public async Task MeldetUngueltigeAhvNummerBeimFilter()
    {
        await EintragAsync(Zeit.Jetzt.AddDays(-1));
        var cut = Render<UC003_Page>();
        cut.WaitForAssertion(() => cut.Find(".anzahl"));

        cut.Find("#ahv").Change("756.1234");
        cut.Find("button").Click();

        cut.WaitForAssertion(() => Assert.Equal("AHV-Nummer ist ungültig.", cut.Find(".invalid-feedback").TextContent));
        Assert.Contains("is-invalid", cut.Find("#ahv").ClassName);
        Assert.Single(cut.FindAll("tbody tr"));
    }

    [Fact]
    [UseCase("UC-003", Scenario = "A4: Keine Protokolleinträge in den letzten 30 Tagen")]
    public async Task MeldetKeineProtokolleintraegeInDenLetzten30Tagen()
    {
        await EintragAsync(Zeit.Jetzt.AddDays(-40));

        var cut = Render<UC003_Page>();

        cut.WaitForAssertion(() => Assert.Equal("Keine Protokolleinträge gefunden", cut.Find(".leer").TextContent));
        Assert.NotNull(cut.Find("#beginn")); // die Filter bleiben verfügbar (weiter bei Schritt 4)
    }

    [Fact]
    [UseCase("UC-003")]
    public void BeschriftetJedenFilter()
    {
        var cut = Render<UC003_Page>();

        foreach (var id in new[] { "beginn", "ende", "stelle", "ahv" })
            Assert.NotNull(cut.Find($"label[for={id}]"));
    }
}
