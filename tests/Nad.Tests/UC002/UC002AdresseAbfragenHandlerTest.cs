using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Nad.Tests.Infrastruktur;
using Nad.Web.Data;
using Nad.Web.Domain;
using Nad.Web.Features.UC002_AdresseAbfragen;

namespace Nad.Tests.UC002;

[Collection(PostgresCollection.Name)]
public sealed class UC002AdresseAbfragenHandlerTest(PostgresFixture postgres) : IAsyncLifetime
{
    private const long Steuerveranlagung = 1;
    private const long BezugQuellensteuer = 4;
    private const long ZustellungVersicherungsentscheid = 2;

    private DbContextOptions<NadDbContext> options = null!;
    private UC002_Handler handler = null!;
    private Person anna = null!;
    private Person meier1 = null!;
    private Person meier2 = null!;
    private Person lea = null!;
    private static readonly ClaimsPrincipal Keller = TestBenutzer.SachbearbeitendeSteueramt;

    public async Task InitializeAsync()
    {
        options = await postgres.NeueDatenbankAsync();
        handler = new UC002_Handler(new TestDbContextFactory(options), new UC002_Validator(), new FakeTimeProvider(Zeit.Jetzt));

        Person P(string ahv, string name, string vorname, DateOnly geboren, string strasse, string? nr, int plz, string ort, int gemeinde) => new()
        {
            AhvNummer = DemoDaten.Ahv(ahv), Name = name, Vorname = vorname, Geburtsdatum = geboren,
            Strasse = strasse, Hausnummer = nr, Postleitzahl = plz, Ort = ort, Wohnsitzgemeinde = gemeinde,
            Stichtag = new(2026, 10, 1), WohnsitzStatus = Wohnsitzstatus.Wohnhaft,
        };
        anna = P("123456789", "Muster", "Anna", new(1985, 3, 12), "Bahnhofstrasse", "12", 3011, "Bern", 351);
        meier1 = P("234567891", "Meier", "Peter", new(1970, 3, 12), "Marktgasse", "5", 3600, "Thun", 942);
        meier2 = P("345678912", "Meier", "Peter", new(1970, 3, 12), "Seestrasse", "41", 3011, "Bern", 351);
        lea = P("456789123", "Brunner", "Lea", new(1999, 3, 12), "Kramgasse", "8", 3011, "Bern", 351);
        lea.WohnsitzStatus = Wohnsitzstatus.Weggezogen;
        lea.Stichtag = new(2026, 11, 30);

        await using var db = new NadDbContext(options);
        db.Personen.AddRange(anna, meier1, meier2, lea);
        await db.SaveChangesAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    private Task<UC002_Result> MitAhvAsync(string? ahv, long? zweck = Steuerveranlagung, ClaimsPrincipal? user = null) =>
        handler.HandleAsync(new UC002_Query(user ?? Keller, zweck, UC002_Suche.AhvNummer, AhvNummer: ahv), CancellationToken.None);

    private Task<UC002_Result> MitNameAsync(string? name, string? vorname, DateOnly? geboren, long? zweck = Steuerveranlagung) =>
        handler.HandleAsync(new UC002_Query(Keller, zweck, UC002_Suche.NameVornameGeburtsdatum,
            Name: name, Vorname: vorname, Geburtsdatum: geboren), CancellationToken.None);

    private async Task<List<Protokolleintrag>> ProtokollAsync()
    {
        await using var db = new NadDbContext(options);
        return await db.Protokolleintraege.AsNoTracking().OrderBy(p => p.Id).ToListAsync();
    }

    [Fact]
    [UseCase("UC-002", BusinessRules = ["BR-003", "BR-004"])]
    public async Task ZeigtDieDatenDerPersonUndProtokolliertDieAbfrage()
    {
        var result = await MitAhvAsync(anna.AhvNummer);

        Assert.True(result.Gueltig);
        Assert.Equal(1, result.AnzahlTreffer);
        var p = result.Person!;
        Assert.Equal("Muster", p.Name);
        Assert.Equal("Anna", p.Vorname);
        Assert.Equal(new DateOnly(1985, 3, 12), p.Geburtsdatum);
        Assert.Equal("Bahnhofstrasse", p.Strasse);
        Assert.Equal("12", p.Hausnummer);
        Assert.Equal(3011, p.Postleitzahl);
        Assert.Equal("Bern", p.Ort);
        Assert.Equal("Bern", p.Wohnsitzgemeinde);
        Assert.Equal(351, p.BfsNummer);
        Assert.Equal(new DateOnly(2026, 10, 1), p.Stichtag);
        Assert.False(p.Weggezogen);

        var eintrag = Assert.Single(await ProtokollAsync());
        Assert.Equal(Zeit.Jetzt, eintrag.Zeitpunkt);
        Assert.Equal(3, eintrag.BenutzerId);            // Sandra Keller
        Assert.Equal(1, eintrag.BerechtigteStelleId);   // Steueramt Kanton Bern
        Assert.Equal(Steuerveranlagung, eintrag.ZweckId);
        Assert.Contains(anna.AhvNummer, eintrag.Identifikationsmerkmale);
        Assert.Equal(1, eintrag.AnzahlTreffer);
        Assert.Equal(anna.Id, eintrag.PersonId);
    }

    [Fact]
    [UseCase("UC-002", BusinessRules = ["BR-002", "BR-004"])]
    public async Task ProtokolliertDieAhvNummerImFormatMitPunkten()
    {
        var ohnePunkte = anna.AhvNummer.Replace(".", "");

        var result = await MitAhvAsync(ohnePunkte);

        Assert.Equal(1, result.AnzahlTreffer);
        var eintrag = Assert.Single(await ProtokollAsync());
        Assert.Contains(anna.AhvNummer, eintrag.Identifikationsmerkmale);
        Assert.DoesNotContain(ohnePunkte, eintrag.Identifikationsmerkmale);
    }

    [Theory]
    [InlineData("d.weber")]
    [InlineData("register-bern")]
    [UseCase("UC-002", Scenario = "A1: Keine Berechtigung", BusinessRules = ["BR-004", "BR-005"])]
    public async Task VerweigertDenZugriffOhneRolleSachbearbeitende(string benutzername)
    {
        var user = NadClaims(benutzername);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => MitAhvAsync(anna.AhvNummer, user: user));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => handler.ZweckeAsync(user, CancellationToken.None));

        Assert.Empty(await ProtokollAsync());
    }

    [Fact]
    [UseCase("UC-002", BusinessRules = ["BR-001"])]
    public async Task ZeigtNurDieZweckeDerEigenenBerechtigtenStelle()
    {
        var zwecke = await handler.ZweckeAsync(Keller, CancellationToken.None);

        Assert.Equal([Steuerveranlagung, BezugQuellensteuer], zwecke.Select(z => z.Id).Order());
    }

    [Fact]
    [UseCase("UC-002", Scenario = "A3: Ungültige Eingabe", BusinessRules = ["BR-001"], Requirements = ["C-001"])]
    public async Task WeistEinenZweckEinerAnderenStelleZurueck()
    {
        var result = await MitAhvAsync(anna.AhvNummer, zweck: ZustellungVersicherungsentscheid);

        Assert.False(result.Gueltig);
        Assert.Equal([UC002_Validator.FeldZweck], result.Fehler.Keys);
        Assert.Null(result.Person);
        Assert.Empty(await ProtokollAsync());
    }

    [Fact]
    [UseCase("UC-002", Scenario = "A3: Ungültige Eingabe", BusinessRules = ["BR-001", "BR-004"])]
    public async Task WeistEineAbfrageOhneZweckZurueck()
    {
        var result = await MitAhvAsync(anna.AhvNummer, zweck: null);

        Assert.Equal([UC002_Validator.FeldZweck], result.Fehler.Keys);
        Assert.Null(result.AnzahlTreffer);
        Assert.Null(result.Person);
        Assert.Empty(await ProtokollAsync());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("756.1234")]
    [InlineData("756.1234.5678.90")] // falsche Prüfziffer
    [UseCase("UC-002", Scenario = "A3: Ungültige Eingabe", BusinessRules = ["BR-002", "BR-004"])]
    public async Task WeistEineFehlendeOderUngueltigeAhvNummerZurueck(string? ahv)
    {
        var result = await MitAhvAsync(ahv);

        Assert.Equal([UC002_Validator.FeldAhvNummer], result.Fehler.Keys);
        Assert.Null(result.Person);
        Assert.Empty(await ProtokollAsync());
    }

    [Fact]
    [UseCase("UC-002", Scenario = "A3: Ungültige Eingabe", BusinessRules = ["BR-002", "BR-004"])]
    public async Task ZeigtBeiJedemFehlendenFeldEinenFehler()
    {
        var result = await MitNameAsync(" ", null, null, zweck: null);

        Assert.Equal(
            new[] { UC002_Validator.FeldGeburtsdatum, UC002_Validator.FeldName, UC002_Validator.FeldVorname, UC002_Validator.FeldZweck }.Order(),
            result.Fehler.Keys.Order());
        Assert.All(result.Fehler.Values, f => Assert.False(string.IsNullOrWhiteSpace(f)));
        Assert.Empty(await ProtokollAsync());
    }

    [Fact]
    [UseCase("UC-002", Scenario = "A2: Suche mit Name, Vorname und Geburtsdatum", BusinessRules = ["BR-002", "BR-004"])]
    public async Task FindetDiePersonMitNameVornameUndGeburtsdatumOhneGrossKleinschreibung()
    {
        var result = await MitNameAsync("mUSTER", "anna", new DateOnly(1985, 3, 12));

        Assert.Equal(1, result.AnzahlTreffer);
        Assert.Equal("Muster", result.Person!.Name);
        var eintrag = Assert.Single(await ProtokollAsync());
        // UC-002 BR-004: Name, Vorname und Geburtsdatum so, wie sie eingegeben wurden.
        Assert.Contains("mUSTER", eintrag.Identifikationsmerkmale);
        Assert.Contains("anna", eintrag.Identifikationsmerkmale);
        Assert.Contains("12.03.1985", eintrag.Identifikationsmerkmale);
        Assert.Equal(anna.Id, eintrag.PersonId);
    }

    [Fact]
    [UseCase("UC-002", Scenario = "A2: Suche mit Name, Vorname und Geburtsdatum", BusinessRules = ["BR-002", "BR-004"])]
    public async Task ZaehltNurDieAngabenDerGewaehltenSuche()
    {
        // Eine ungültige AHV-Nummer neben der Suche mit Name zählt nicht und wird nicht protokolliert.
        var result = await handler.HandleAsync(new UC002_Query(Keller, Steuerveranlagung, UC002_Suche.NameVornameGeburtsdatum,
            AhvNummer: "756.0000", Name: "Muster", Vorname: "Anna", Geburtsdatum: new(1985, 3, 12)), CancellationToken.None);

        Assert.True(result.Gueltig);
        Assert.Equal(1, result.AnzahlTreffer);
        var eintrag = Assert.Single(await ProtokollAsync());
        Assert.DoesNotContain("756", eintrag.Identifikationsmerkmale);

        // Name, Vorname und Geburtsdatum neben der Suche mit AHV-Nummer zählen nicht.
        var mitAhv = await handler.HandleAsync(new UC002_Query(Keller, Steuerveranlagung, UC002_Suche.AhvNummer,
            AhvNummer: lea.AhvNummer, Name: "Muster", Vorname: "Anna", Geburtsdatum: new(1985, 3, 12)), CancellationToken.None);

        Assert.Equal("Brunner", mitAhv.Person!.Name);
        Assert.DoesNotContain("Muster", (await ProtokollAsync())[1].Identifikationsmerkmale);
    }

    [Fact]
    [UseCase("UC-002", Scenario = "A4: Kein Treffer", BusinessRules = ["BR-003", "BR-004"])]
    public async Task ProtokolliertNullTrefferUndZeigtKeinePerson()
    {
        var result = await MitAhvAsync(DemoDaten.Ahv("555666777"));

        Assert.True(result.Gueltig);
        Assert.Equal(0, result.AnzahlTreffer);
        Assert.Null(result.Person);
        var eintrag = Assert.Single(await ProtokollAsync());
        Assert.Equal(0, eintrag.AnzahlTreffer);
        Assert.Null(eintrag.PersonId);
        Assert.Equal(Steuerveranlagung, eintrag.ZweckId);
    }

    [Fact]
    [UseCase("UC-002", Scenario = "A5: Mehrere Treffer", BusinessRules = ["BR-003", "BR-004"])]
    public async Task ZeigtBeiMehrerenTrefferNurDieAnzahl()
    {
        var result = await MitNameAsync("Meier", "Peter", new DateOnly(1970, 3, 12), zweck: BezugQuellensteuer);

        Assert.Equal(2, result.AnzahlTreffer);
        Assert.Null(result.Person);
        var eintrag = Assert.Single(await ProtokollAsync());
        Assert.Equal(2, eintrag.AnzahlTreffer);
        Assert.Null(eintrag.PersonId);
        Assert.Equal(BezugQuellensteuer, eintrag.ZweckId);
        Assert.Equal(3, eintrag.BenutzerId);
        Assert.Equal(1, eintrag.BerechtigteStelleId);
    }

    [Fact]
    [UseCase("UC-002", Scenario = "A6: Person ist weggezogen", BusinessRules = ["BR-004"])]
    public async Task ZeigtDieLetztenBekanntenWerteEinerWeggezogenenPerson()
    {
        var result = await MitAhvAsync(lea.AhvNummer);

        var p = result.Person!;
        Assert.True(p.Weggezogen);
        Assert.Equal(new DateOnly(2026, 11, 30), p.Stichtag);
        Assert.Equal("Kramgasse", p.Strasse);
        Assert.Equal("Bern", p.Wohnsitzgemeinde);
        Assert.Equal(lea.Id, Assert.Single(await ProtokollAsync()).PersonId);
    }

    [Fact]
    [UseCase("UC-002", BusinessRules = ["BR-004"])]
    public async Task ErzeugtJeAbfrageGenauEinenProtokolleintrag()
    {
        await MitAhvAsync(anna.AhvNummer);
        await MitAhvAsync("756.1234");               // zurückgewiesen, keine Abfrage
        await MitNameAsync("Meier", "Peter", new DateOnly(1970, 3, 12));
        await MitAhvAsync(DemoDaten.Ahv("555666777"));

        Assert.Equal([1, 2, 0], (await ProtokollAsync()).Select(p => p.AnzahlTreffer));
    }

    private static ClaimsPrincipal NadClaims(string benutzername) =>
        Web.Anmeldung.NadClaims.Principal(Stammdaten.Benutzer.Single(b => b.Benutzername == benutzername), "Test");
}
