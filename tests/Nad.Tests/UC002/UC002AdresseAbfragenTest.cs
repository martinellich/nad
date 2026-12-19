using System.Security.Claims;
using Bunit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Nad.Tests.Infrastruktur;
using Nad.Web.Anmeldung;
using Nad.Web.Data;
using Nad.Web.Domain;
using Nad.Web.Features.UC002_AdresseAbfragen;

namespace Nad.Tests.UC002;

/// <summary>Die Maske «Adresse abfragen» mit dem echten Handler gegen PostgreSQL, als Sandra Keller (Steueramt).</summary>
[Collection(PostgresCollection.Name)]
public sealed class UC002AdresseAbfragenTest(PostgresFixture postgres) : BunitContext, IAsyncLifetime
{
    private const string Protokolliert = "Diese Abfrage wurde protokolliert.";

    private DbContextOptions<NadDbContext> options = null!;
    private Person anna = null!;
    private Person lea = null!;

    public async Task InitializeAsync()
    {
        options = await postgres.NeueDatenbankAsync();
        Services.AddSingleton(new UC002_Handler(
            new TestDbContextFactory(options), new UC002_Validator(), new FakeTimeProvider(Zeit.Jetzt)));
        var auth = AddAuthorization();
        auth.SetAuthorized("Sandra Keller");
        auth.SetRoles("Sachbearbeitende");
        auth.SetClaims(new Claim(NadClaims.BenutzerId, "3"), new Claim(NadClaims.StelleId, "1"));
        Renderer.SetRendererInfo(new Microsoft.AspNetCore.Components.RendererInfo("Server", isInteractive: true));

        Person P(string ahv, string name, string vorname, int jahr, string strasse, string nr, int plz, string ort) => new()
        {
            AhvNummer = DemoDaten.Ahv(ahv), Name = name, Vorname = vorname, Geburtsdatum = new(jahr, 3, 12),
            Strasse = strasse, Hausnummer = nr, Postleitzahl = plz, Ort = ort, Wohnsitzgemeinde = 351,
            Stichtag = new(2026, 10, 1), WohnsitzStatus = Wohnsitzstatus.Wohnhaft,
        };
        anna = P("123456789", "Muster", "Anna", 1985, "Bahnhofstrasse", "12", 3000, "Bern");
        lea = P("456789123", "Brunner", "Lea", 1999, "Kramgasse", "8", 3011, "Bern");
        lea.WohnsitzStatus = Wohnsitzstatus.Weggezogen;
        lea.Stichtag = new(2026, 11, 30);
        await using var db = new NadDbContext(options);
        db.Personen.AddRange(anna, lea,
            P("234567891", "Meier", "Peter", 1970, "Marktgasse", "5", 3600, "Thun"),
            P("345678912", "Meier", "Peter", 1970, "Seestrasse", "41", 3011, "Bern"));
        await db.SaveChangesAsync();
    }

    Task IAsyncLifetime.DisposeAsync() => Task.CompletedTask;

    private IRenderedComponent<UC002_Page> RenderGeladen()
    {
        var cut = Render<UC002_Page>();
        cut.WaitForAssertion(() => cut.Find("#zweck"));
        return cut;
    }

    private static void MitAhvAbfragen(IRenderedComponent<UC002_Page> cut, string ahv, string zweck = "1")
    {
        cut.Find("#zweck").Change(zweck);
        cut.Find("#ahv").Input(ahv);
        cut.Find("form").Submit();
    }

    private async Task<int> AnzahlProtokolleintraegeAsync()
    {
        await using var db = new NadDbContext(options);
        return await db.Protokolleintraege.CountAsync();
    }

    [Fact]
    [UseCase("UC-002", BusinessRules = ["BR-001"])]
    public void ZeigtNurDieZweckeDerEigenenBerechtigtenStelle()
    {
        var cut = RenderGeladen();

        var zwecke = cut.FindAll("#zweck option").Where(o => o.GetAttribute("value") != "")
            .Select(o => o.GetAttribute("value")).Order();
        Assert.Equal(["1", "4"], zwecke); // Steuerveranlagung, Bezug Quellensteuer
        Assert.Contains("Steuerveranlagung", cut.Find("#zweck").TextContent);
    }

    [Fact]
    [UseCase("UC-002", BusinessRules = ["BR-003", "BR-004"])]
    public async Task ZeigtNameVornameGeburtsdatumWohnadresseWohnsitzgemeindeUndStichtag()
    {
        var cut = RenderGeladen();

        MitAhvAbfragen(cut, anna.AhvNummer);

        cut.WaitForAssertion(() => cut.Find(".person"));
        var person = cut.Find(".person").TextContent;
        Assert.Contains("Muster", person);
        Assert.Contains("Anna", person);
        Assert.Contains("12.03.1985", person);
        Assert.Contains("Bahnhofstrasse 12", person);
        Assert.Contains("3000 Bern", person);
        Assert.Contains("Wohnsitzgemeinde", person);
        Assert.Contains("01.10.2026", person);
        Assert.Empty(cut.FindAll(".hinweis"));
        Assert.Equal(Protokolliert, cut.Find(".protokolliert").TextContent);
        Assert.Equal(1, await AnzahlProtokolleintraegeAsync());
    }

    [Fact]
    [UseCase("UC-002", Scenario = "A2: Suche mit Name, Vorname und Geburtsdatum", BusinessRules = ["BR-002"])]
    public void SuchtMitNameVornameUndGeburtsdatum()
    {
        var cut = RenderGeladen();
        Assert.Empty(cut.FindAll("#name"));

        cut.Find("#suche-name").Change(true);

        Assert.Empty(cut.FindAll("#ahv"));
        cut.Find("#zweck").Change("1");
        cut.Find("#name").Change("muster");
        cut.Find("#vorname").Change("ANNA");
        cut.Find("#geburtsdatum").Change("1985-03-12");
        cut.Find("form").Submit();

        cut.WaitForAssertion(() => Assert.Contains("Bahnhofstrasse 12", cut.Find(".person").TextContent));
    }

    [Fact]
    [UseCase("UC-002", Scenario = "A3: Ungültige Eingabe", BusinessRules = ["BR-001", "BR-004"])]
    public async Task ZeigtBeiJedemBetroffenenFeldDenFehler()
    {
        var cut = RenderGeladen();

        cut.Find("form").Submit();

        cut.WaitForAssertion(() => Assert.Contains("is-invalid", cut.Find("#zweck").ClassName));
        Assert.Contains("is-invalid", cut.Find("#ahv").ClassName);
        Assert.False(string.IsNullOrWhiteSpace(cut.Find("#zweck-fehler").TextContent));
        Assert.False(string.IsNullOrWhiteSpace(cut.Find("#ahv-fehler").TextContent));
        Assert.Empty(cut.FindAll(".protokolliert"));
        Assert.Equal(0, await AnzahlProtokolleintraegeAsync());
    }

    [Fact]
    [UseCase("UC-002", Scenario = "A3: Ungültige Eingabe", BusinessRules = ["BR-002"])]
    public void MarkiertEineUngueltigeAhvNummer()
    {
        var cut = RenderGeladen();

        MitAhvAbfragen(cut, "756.1234.5678.90");

        cut.WaitForAssertion(() => Assert.Contains("is-invalid", cut.Find("#ahv").ClassName));
        Assert.DoesNotContain("is-invalid", cut.Find("#zweck").ClassName);
        Assert.Empty(cut.FindAll(".person"));
    }

    [Fact]
    [UseCase("UC-002", Scenario = "A3: Ungültige Eingabe", BusinessRules = ["BR-002"])]
    public void MarkiertJedesFehlendeFeldDerSucheMitName()
    {
        var cut = RenderGeladen();
        cut.Find("#suche-name").Change(true);
        cut.Find("#zweck").Change("1");

        cut.Find("form").Submit();

        cut.WaitForAssertion(() => Assert.Contains("is-invalid", cut.Find("#name").ClassName));
        Assert.Contains("is-invalid", cut.Find("#vorname").ClassName);
        Assert.Contains("is-invalid", cut.Find("#geburtsdatum").ClassName);
    }

    [Fact]
    [UseCase("UC-002", Scenario = "A4: Kein Treffer", BusinessRules = ["BR-004"])]
    public async Task MeldetKeinePersonGefunden()
    {
        var cut = RenderGeladen();

        MitAhvAbfragen(cut, DemoDaten.Ahv("555666777"));

        cut.WaitForAssertion(() => Assert.Equal("Keine Person gefunden", cut.Find(".meldung").TextContent));
        Assert.Empty(cut.FindAll(".person"));
        Assert.Equal(Protokolliert, cut.Find(".protokolliert").TextContent);
        Assert.Equal(1, await AnzahlProtokolleintraegeAsync());
    }

    [Fact]
    [UseCase("UC-002", Scenario = "A5: Mehrere Treffer", BusinessRules = ["BR-003", "BR-004"])]
    public async Task MeldetDieAnzahlTrefferUndVerlangtDieAhvNummer()
    {
        var cut = RenderGeladen();
        cut.Find("#suche-name").Change(true);
        cut.Find("#zweck").Change("4");
        cut.Find("#name").Change("Meier");
        cut.Find("#vorname").Change("Peter");
        cut.Find("#geburtsdatum").Change("1970-03-12");

        cut.Find("form").Submit();

        cut.WaitForAssertion(() => Assert.Contains("2", cut.Find(".meldung").TextContent));
        Assert.Contains("AHV-Nummer", cut.Find(".meldung").TextContent);
        Assert.Empty(cut.FindAll(".person"));
        Assert.DoesNotContain("Marktgasse", cut.Markup);
        Assert.DoesNotContain("Seestrasse", cut.Markup);
        Assert.Equal(1, await AnzahlProtokolleintraegeAsync());
    }

    [Fact]
    [UseCase("UC-002", Scenario = "A6: Person ist weggezogen")]
    public void KennzeichnetDieLetztenBekanntenWerteNachEinemWegzug()
    {
        var cut = RenderGeladen();

        MitAhvAbfragen(cut, lea.AhvNummer);

        cut.WaitForAssertion(() => Assert.Equal(
            "Weggezogen am 30.11.2026, neue Wohnsitzgemeinde unbekannt", cut.Find(".hinweis").TextContent));
        var person = cut.Find(".person");
        Assert.Contains("weggezogen", person.ClassName);
        Assert.Contains("letzte bekannte adresse", person.TextContent.ToLowerInvariant());
        Assert.Contains("Kramgasse 8", person.TextContent);
        Assert.Matches(@"Wohnsitzgemeinde\s*\(letzte bekannte\)", person.TextContent);
    }

    [Fact]
    [UseCase("UC-002")]
    public void FormatiertDieAhvNummerBeimTippen()
    {
        var cut = RenderGeladen();

        cut.Find("#ahv").Input("7561234567897");

        Assert.Equal("756.1234.5678.97", cut.Find("#ahv").GetAttribute("value"));
    }

    [Fact]
    [UseCase("UC-002")]
    public void BeschriftetJedesFeld()
    {
        var cut = RenderGeladen();
        foreach (var id in new[] { "zweck", "suche-ahv", "suche-name", "ahv" })
            Assert.NotNull(cut.Find($"label[for={id}]"));

        cut.Find("#suche-name").Change(true);
        foreach (var id in new[] { "name", "vorname", "geburtsdatum" })
            Assert.NotNull(cut.Find($"label[for={id}]"));
    }
}
