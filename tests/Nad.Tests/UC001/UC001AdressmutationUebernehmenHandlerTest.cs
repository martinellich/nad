using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Nad.Tests.Infrastruktur;
using Nad.Web.Data;
using Nad.Web.Domain;
using Nad.Web.Features.UC001_AdressmutationUebernehmen;

namespace Nad.Tests.UC001;

[Collection(PostgresCollection.Name)]
public sealed class UC001AdressmutationUebernehmenHandlerTest(PostgresFixture postgres) : IAsyncLifetime
{
    private static readonly string Ahv = DemoDaten.Ahv("111222333");
    private static readonly DateOnly Geboren = new(1985, 3, 12);
    private DbContextOptions<NadDbContext> options = null!;
    private UC001_Handler handler = null!;

    public async Task InitializeAsync()
    {
        options = await postgres.NeueDatenbankAsync();
        var zeit = new FakeTimeProvider(Zeit.Jetzt);
        handler = new UC001_Handler(new TestDbContextFactory(options), new UC001_Validator(zeit), zeit);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    private static UC001_Command Zuzug(ClaimsPrincipal? user = null, int bfs = 351, string ahv = "", DateOnly? stichtag = null,
        string strasse = "Bahnhofstrasse", string? hausnummer = "12", int? plz = 3011, string ort = "Bern",
        string name = "Muster", DateOnly? geboren = null) =>
        new(user ?? TestBenutzer.RegisterBern, bfs, "Zuzug", stichtag ?? new DateOnly(2026, 11, 1),
            ahv == "" ? Ahv : ahv, name, "Anna", geboren ?? Geboren, strasse, hausnummer, plz, ort);

    private static UC001_Command Umzug(ClaimsPrincipal? user = null, int bfs = 351, DateOnly? stichtag = null,
        string strasse = "Kramgasse", int plz = 3011) =>
        new(user ?? TestBenutzer.RegisterBern, bfs, "Umzug", stichtag ?? new DateOnly(2026, 12, 1),
            Ahv, "Muster", "Anna", Geboren, strasse, "8", plz, "Bern");

    private static UC001_Command Wegzug(ClaimsPrincipal? user = null, int bfs = 351, DateOnly? stichtag = null) =>
        new(user ?? TestBenutzer.RegisterBern, bfs, "Wegzug", stichtag ?? new DateOnly(2026, 12, 10),
            Ahv, "Muster", "Anna", Geboren, null, null, null, null);

    private async Task<Person?> PersonAsync()
    {
        await using var db = new NadDbContext(options);
        return await db.Personen.AsNoTracking().SingleOrDefaultAsync(p => p.AhvNummer == Ahv);
    }

    private async Task<int> AnzahlMutationenAsync()
    {
        await using var db = new NadDbContext(options);
        return await db.Adressmutationen.CountAsync();
    }

    private async Task ErfassteWohnhaftePersonAsync() =>
        Assert.True((await handler.HandleAsync(Zuzug(), CancellationToken.None)).Uebernommen);

    [Fact]
    [UseCase("UC-001")]
    public async Task UebernimmtUmzugUndBestaetigtWirksam()
    {
        await ErfassteWohnhaftePersonAsync();

        var result = await handler.HandleAsync(Umzug(), CancellationToken.None);

        Assert.True(result.Uebernommen);
        Assert.True(result.Wirksam);
        Assert.NotNull(result.AdressmutationId);
        var person = await PersonAsync();
        Assert.Equal("Kramgasse", person!.Strasse);
        Assert.Equal("8", person.Hausnummer);
        Assert.Equal(3011, person.Postleitzahl);
        Assert.Equal(351, person.Wohnsitzgemeinde);
        Assert.Equal(new DateOnly(2026, 12, 1), person.Stichtag);
        Assert.Equal(Wohnsitzstatus.Wohnhaft, person.WohnsitzStatus);
        await using var db = new NadDbContext(options);
        var mutation = await db.Adressmutationen.SingleAsync(m => m.Id == result.AdressmutationId);
        Assert.Equal(Zeit.Jetzt, mutation.EmpfangenAm);
        Assert.Equal(Mutationsart.Umzug, mutation.Mutationsart);
    }

    [Fact]
    [UseCase("UC-001", Scenario = "A1: Unvollständige oder ungültige Adressmutation", BusinessRules = ["BR-001"], Requirements = ["C-006"])]
    public async Task WeistUnvollstaendigeMutationMitJedemGrundZurueck()
    {
        var command = new UC001_Command(TestBenutzer.RegisterBern, null, null, null, null, null, null, null, null, null, null, null);

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.False(result.Uebernommen);
        Assert.Equal(
            ["BFS-Gemeindenummer fehlt.", "Mutationsart fehlt.", "Stichtag fehlt.", "AHV-Nummer fehlt.", "Name fehlt.",
             "Vorname fehlt.", "Geburtsdatum fehlt."],
            result.Gruende);
        Assert.Equal(0, await AnzahlMutationenAsync());
    }

    [Fact]
    [UseCase("UC-001", Scenario = "A1: Unvollständige oder ungültige Adressmutation", BusinessRules = ["BR-001"])]
    public async Task WeistZuzugOhneWohnadresseZurueck()
    {
        var result = await handler.HandleAsync(Zuzug(strasse: "", plz: null, ort: ""), CancellationToken.None);

        Assert.False(result.Uebernommen);
        Assert.Equal(["Strasse fehlt.", "Postleitzahl fehlt.", "Ort fehlt."], result.Gruende);
        Assert.Null(await PersonAsync());
    }

    [Fact]
    [UseCase("UC-001", Scenario = "A1: Unvollständige oder ungültige Adressmutation", BusinessRules = ["BR-001"])]
    public async Task WeistUmzugOhneWohnadresseZurueck()
    {
        await ErfassteWohnhaftePersonAsync();
        var command = Umzug() with { Strasse = null, Postleitzahl = null, Ort = null };

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.False(result.Uebernommen);
        Assert.Equal(3, result.Gruende.Count); // Strasse, Postleitzahl und Ort, jeder Grund einzeln
        var person = (await PersonAsync())!;
        Assert.Equal("Bahnhofstrasse", person.Strasse);
        Assert.Equal(1, await AnzahlMutationenAsync()); // nur der Zuzug
    }

    [Theory]
    [InlineData(999)]
    [InlineData(10000)]
    [UseCase("UC-001", Scenario = "A1: Unvollständige oder ungültige Adressmutation", BusinessRules = ["BR-001"])]
    public async Task WeistPostleitzahlAusserhalb1000Bis9999Zurueck(int plz)
    {
        var result = await handler.HandleAsync(Zuzug(plz: plz), CancellationToken.None);

        Assert.Equal(["Postleitzahl ist nicht vierstellig."], result.Gruende);
    }

    [Fact]
    [UseCase("UC-001", BusinessRules = ["BR-001"])]
    public async Task UebernimmtZuzugOhneHausnummer()
    {
        var result = await handler.HandleAsync(Zuzug(hausnummer: null), CancellationToken.None);

        Assert.True(result.Uebernommen);
        Assert.Null((await PersonAsync())!.Hausnummer);
    }

    [Fact]
    [UseCase("UC-001", Scenario = "A1: Unvollständige oder ungültige Adressmutation", BusinessRules = ["BR-001"])]
    public async Task WeistWegzugMitWohnadresseZurueck()
    {
        await ErfassteWohnhaftePersonAsync();
        var command = Wegzug() with { Strasse = "Kramgasse", Postleitzahl = 3011, Ort = "Bern" };

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.Equal(["Ein Wegzug enthält keine Wohnadresse."], result.Gruende);
        Assert.Equal(Wohnsitzstatus.Wohnhaft, (await PersonAsync())!.WohnsitzStatus);
    }

    [Theory]
    [InlineData("Domizilwechsel")]
    [InlineData("0")]
    [InlineData("5")]
    [InlineData("Zuzug,Wegzug")]
    [InlineData("zuzug")]
    [UseCase("UC-001", Scenario = "A1: Unvollständige oder ungültige Adressmutation", BusinessRules = ["BR-001"])]
    public async Task WeistUnbekannteMutationsartZurueck(string art)
    {
        var result = await handler.HandleAsync(Zuzug() with { Mutationsart = art, Strasse = null, Postleitzahl = null, Ort = null }, CancellationToken.None);

        Assert.Equal(["Mutationsart ist nicht Zuzug, Umzug oder Wegzug."], result.Gruende);
    }

    [Theory]
    [InlineData("756.1112.2233.30")]  // falsche Prüfziffer
    [InlineData("755.1112.2233.39")]  // beginnt nicht mit 756
    [InlineData("756.1112.2233")]     // zu kurz
    [InlineData("756.111A.2233.39")]  // keine Ziffer
    [UseCase("UC-001", Scenario = "A1: Unvollständige oder ungültige Adressmutation", BusinessRules = ["BR-002"])]
    public async Task WeistUngueltigeAhvNummerZurueck(string ahv)
    {
        var result = await handler.HandleAsync(Zuzug(ahv: ahv), CancellationToken.None);

        Assert.False(result.Uebernommen);
        Assert.Equal(["AHV-Nummer ist ungültig."], result.Gruende);
    }

    [Fact]
    [UseCase("UC-001", BusinessRules = ["BR-002"])]
    public async Task NimmtAhvNummerOhnePunkteAnUndSpeichertSieMitPunkten()
    {
        var ohnePunkte = Ahv.Replace(".", "");

        var result = await handler.HandleAsync(Zuzug(ahv: ohnePunkte), CancellationToken.None);

        Assert.True(result.Uebernommen);
        Assert.Matches(@"^756\.\d{4}\.\d{4}\.\d{2}$", (await PersonAsync())!.AhvNummer);
    }

    [Fact]
    [UseCase("UC-001", Scenario = "A1: Unvollständige oder ungültige Adressmutation", BusinessRules = ["BR-003"])]
    public async Task WeistMutationFuerAndereGemeindeZurueck()
    {
        var result = await handler.HandleAsync(Zuzug(bfs: 942), CancellationToken.None);

        Assert.False(result.Uebernommen);
        Assert.Equal(["BFS-Gemeindenummer ist nicht die Gemeinde des Einwohnerregisters."], result.Gruende);
        Assert.Null(await PersonAsync());
    }

    [Fact]
    [UseCase("UC-001", Scenario = "A1: Unvollständige oder ungültige Adressmutation", BusinessRules = ["BR-005"])]
    public async Task WeistStichtagInDerZukunftZurueck()
    {
        var result = await handler.HandleAsync(Zuzug(stichtag: Zeit.Heute.AddDays(1)), CancellationToken.None);

        Assert.Equal(["Stichtag liegt in der Zukunft."], result.Gruende);
    }

    [Fact]
    [UseCase("UC-001", BusinessRules = ["BR-005"])]
    public async Task UebernimmtStichtagAmTagDesEmpfangs()
    {
        var result = await handler.HandleAsync(Zuzug(stichtag: Zeit.Heute), CancellationToken.None);

        Assert.True(result.Uebernommen);
    }

    [Fact]
    [UseCase("UC-001", Scenario = "A1: Unvollständige oder ungültige Adressmutation", BusinessRules = ["BR-002", "BR-003", "BR-005"])]
    public async Task MeldetMehrereGruendeEinzeln()
    {
        var result = await handler.HandleAsync(
            Zuzug(bfs: 942, ahv: "756.0000.0000.00", stichtag: Zeit.Heute.AddDays(3)), CancellationToken.None);

        Assert.Equal(3, result.Gruende.Count);
        Assert.Contains("AHV-Nummer ist ungültig.", result.Gruende);
        Assert.Contains("Stichtag liegt in der Zukunft.", result.Gruende);
        Assert.Contains("BFS-Gemeindenummer ist nicht die Gemeinde des Einwohnerregisters.", result.Gruende);
    }

    [Fact]
    [UseCase("UC-001", Scenario = "A2: Person ist im NAD noch nicht erfasst")]
    public async Task ErfasstNeuePersonBeiZuzug()
    {
        var result = await handler.HandleAsync(Zuzug(), CancellationToken.None);

        Assert.True(result.Uebernommen);
        Assert.True(result.Wirksam);
        var person = await PersonAsync();
        Assert.NotNull(person);
        Assert.Equal("Muster", person.Name);
        Assert.Equal("Anna", person.Vorname);
        Assert.Equal(Geboren, person.Geburtsdatum);
        Assert.Equal("Bahnhofstrasse", person.Strasse);
        Assert.Equal(351, person.Wohnsitzgemeinde);
        Assert.Equal(Wohnsitzstatus.Wohnhaft, person.WohnsitzStatus);
        Assert.Equal(1, await AnzahlMutationenAsync());
    }

    [Theory]
    [InlineData("Umzug")]
    [InlineData("Wegzug")]
    [UseCase("UC-001", Scenario = "A3: Unbekannte Person bei Umzug oder Wegzug")]
    public async Task WeistUmzugOderWegzugEinerUnbekanntenPersonZurueck(string art)
    {
        var command = art == "Umzug" ? Umzug() : Wegzug();

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.False(result.Uebernommen);
        Assert.Equal(["Person unbekannt"], result.Gruende);
        Assert.Null(await PersonAsync());
        Assert.Equal(0, await AnzahlMutationenAsync());
    }

    [Fact]
    [UseCase("UC-001", Scenario = "A4: Geburtsdatum passt nicht zur AHV-Nummer", BusinessRules = ["BR-006"])]
    public async Task WeistAbweichendesGeburtsdatumZurueck()
    {
        await ErfassteWohnhaftePersonAsync();

        var result = await handler.HandleAsync(Umzug() with { Geburtsdatum = new DateOnly(1986, 3, 12) }, CancellationToken.None);

        Assert.False(result.Uebernommen);
        Assert.Equal(["Geburtsdatum passt nicht zur AHV-Nummer"], result.Gruende);
        Assert.Equal("Bahnhofstrasse", (await PersonAsync())!.Strasse);
        Assert.Equal(1, await AnzahlMutationenAsync());
    }

    [Fact]
    [UseCase("UC-001", Scenario = "A5: Adressmutation ist nicht wirksam", BusinessRules = ["BR-004"])]
    public async Task SpeichertAeltereMutationOhnePersonZuAendern()
    {
        await ErfassteWohnhaftePersonAsync();

        var result = await handler.HandleAsync(Umzug(stichtag: new DateOnly(2026, 10, 1)), CancellationToken.None);

        Assert.True(result.Uebernommen);
        Assert.False(result.Wirksam);
        var person = await PersonAsync();
        Assert.Equal("Bahnhofstrasse", person!.Strasse);
        Assert.Equal(new DateOnly(2026, 11, 1), person.Stichtag);
        Assert.Equal(2, await AnzahlMutationenAsync());
    }

    [Fact]
    [UseCase("UC-001", BusinessRules = ["BR-004"])]
    public async Task BeiGleichemStichtagGiltDieZuletztEmpfangene()
    {
        await ErfassteWohnhaftePersonAsync();

        var result = await handler.HandleAsync(Umzug(stichtag: new DateOnly(2026, 11, 1)), CancellationToken.None);

        Assert.True(result.Wirksam);
        Assert.Equal("Kramgasse", (await PersonAsync())!.Strasse);
    }

    [Fact]
    [UseCase("UC-001", Scenario = "A5: Adressmutation ist nicht wirksam", BusinessRules = ["BR-004"])]
    public async Task UmzugAusAndererGemeindeIstNichtWirksam()
    {
        await ErfassteWohnhaftePersonAsync();

        var result = await handler.HandleAsync(Umzug(user: TestBenutzer.RegisterThun, bfs: 942, plz: 3600), CancellationToken.None);

        Assert.True(result.Uebernommen);
        Assert.False(result.Wirksam);
        Assert.Equal("Bahnhofstrasse", (await PersonAsync())!.Strasse);
    }

    [Fact]
    [UseCase("UC-001", Scenario = "A5: Adressmutation ist nicht wirksam", BusinessRules = ["BR-004"])]
    public async Task WegzugAusAndererGemeindeIstNichtWirksam()
    {
        await ErfassteWohnhaftePersonAsync();

        var result = await handler.HandleAsync(Wegzug(user: TestBenutzer.RegisterThun, bfs: 942), CancellationToken.None);

        Assert.False(result.Wirksam);
        Assert.Equal(Wohnsitzstatus.Wohnhaft, (await PersonAsync())!.WohnsitzStatus);
    }

    [Fact]
    [UseCase("UC-001", Scenario = "A5: Adressmutation ist nicht wirksam", BusinessRules = ["BR-004"])]
    public async Task UmzugEinerWeggezogenenPersonIstNichtWirksam()
    {
        await ErfassteWohnhaftePersonAsync();
        await handler.HandleAsync(Wegzug(), CancellationToken.None);

        var result = await handler.HandleAsync(Umzug(stichtag: new DateOnly(2026, 12, 12)), CancellationToken.None);

        Assert.False(result.Wirksam);
        var person = await PersonAsync();
        Assert.Equal(Wohnsitzstatus.Weggezogen, person!.WohnsitzStatus);
        Assert.Equal("Bahnhofstrasse", person.Strasse);
    }

    [Fact]
    [UseCase("UC-001", Scenario = "A6: Wegzug")]
    public async Task WegzugSetztWeggezogenUndBehaeltLetzteAdresse()
    {
        await ErfassteWohnhaftePersonAsync();

        var result = await handler.HandleAsync(Wegzug(), CancellationToken.None);

        Assert.True(result.Wirksam);
        var person = await PersonAsync();
        Assert.Equal(Wohnsitzstatus.Weggezogen, person!.WohnsitzStatus);
        Assert.Equal(new DateOnly(2026, 12, 10), person.Stichtag);
        Assert.Equal("Bahnhofstrasse", person.Strasse);
        Assert.Equal(351, person.Wohnsitzgemeinde);
    }

    [Fact]
    [UseCase("UC-001", BusinessRules = ["BR-004"])]
    public async Task ZuzugAusAndererGemeindeSetztNeueWohnsitzgemeinde()
    {
        await ErfassteWohnhaftePersonAsync();

        var result = await handler.HandleAsync(
            Zuzug(user: TestBenutzer.RegisterThun, bfs: 942, stichtag: new DateOnly(2026, 12, 1), strasse: "Marktgasse", plz: 3600, ort: "Thun"),
            CancellationToken.None);

        Assert.True(result.Wirksam);
        var person = await PersonAsync();
        Assert.Equal(942, person!.Wohnsitzgemeinde);
        Assert.Equal("Thun", person.Ort);
    }

    [Fact]
    [UseCase("UC-001", BusinessRules = ["BR-004"])]
    public async Task ZuzugMachtWeggezogenePersonWiederWohnhaft()
    {
        await ErfassteWohnhaftePersonAsync();
        await handler.HandleAsync(Wegzug(), CancellationToken.None);

        var result = await handler.HandleAsync(
            Zuzug(user: TestBenutzer.RegisterThun, bfs: 942, stichtag: new DateOnly(2026, 12, 11), strasse: "Marktgasse", plz: 3600, ort: "Thun"),
            CancellationToken.None);

        Assert.True(result.Wirksam);
        var person = await PersonAsync();
        Assert.Equal(Wohnsitzstatus.Wohnhaft, person!.WohnsitzStatus);
        Assert.Equal(942, person.Wohnsitzgemeinde);
    }

    [Fact]
    [UseCase("UC-001", Scenario = "A5: Adressmutation ist nicht wirksam", BusinessRules = ["BR-004"])]
    public async Task AeltererZuzugIstNichtWirksam()
    {
        await ErfassteWohnhaftePersonAsync();

        var result = await handler.HandleAsync(
            Zuzug(user: TestBenutzer.RegisterThun, bfs: 942, stichtag: new DateOnly(2026, 9, 1), strasse: "Marktgasse", plz: 3600, ort: "Thun"),
            CancellationToken.None);

        Assert.False(result.Wirksam);
        Assert.Equal(351, (await PersonAsync())!.Wohnsitzgemeinde);
    }

    [Fact]
    [UseCase("UC-001", BusinessRules = ["BR-006"], Requirements = ["C-005"])]
    public async Task UebernimmtNamenDerWirksamenMutation()
    {
        await ErfassteWohnhaftePersonAsync();

        await handler.HandleAsync(Umzug() with { Name = "Muster-Keller" }, CancellationToken.None);

        Assert.Equal("Muster-Keller", (await PersonAsync())!.Name);
    }

    [Fact]
    [UseCase("UC-001", Requirements = ["NFR-002"])]
    public async Task EinwohnerregisterOhneGemeindeDarfNichtLiefern()
    {
        var ohneGemeinde = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(
            [new(System.Security.Claims.ClaimTypes.Role, "Einwohnerregister")], "Test"));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.HandleAsync(Zuzug(user: ohneGemeinde), CancellationToken.None));
        Assert.Null(await PersonAsync());
    }

    [Fact]
    [UseCase("UC-001", Requirements = ["NFR-002"])]
    public async Task NurEinwohnerregisterDuerfenLiefern()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.HandleAsync(Zuzug(user: TestBenutzer.SachbearbeitendeSteueramt), CancellationToken.None));
    }
}
