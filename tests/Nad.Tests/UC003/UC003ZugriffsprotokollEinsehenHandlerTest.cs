using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Nad.Tests.Infrastruktur;
using Nad.Web.Data;
using Nad.Web.Domain;
using Nad.Web.Features.UC003_ZugriffsprotokollEinsehen;
using Npgsql;

namespace Nad.Tests.UC003;

[Collection(PostgresCollection.Name)]
public sealed class UC003ZugriffsprotokollEinsehenHandlerTest(PostgresFixture postgres) : IAsyncLifetime
{
    private DbContextOptions<NadDbContext> options = null!;
    private UC003_Handler handler = null!;
    private Person anna = null!;
    private static readonly ClaimsPrincipal Dsv = TestBenutzer.Datenschutzverantwortliche;

    public async Task InitializeAsync()
    {
        options = await postgres.NeueDatenbankAsync();
        handler = new UC003_Handler(new TestDbContextFactory(options), new FakeTimeProvider(Zeit.Jetzt));
        await using var db = new NadDbContext(options);
        anna = new Person
        {
            AhvNummer = DemoDaten.Ahv("123456789"), Name = "Muster", Vorname = "Anna", Geburtsdatum = new(1985, 3, 12),
            Strasse = "Bahnhofstrasse", Postleitzahl = 3011, Ort = "Bern", Wohnsitzgemeinde = 351, Stichtag = new(2026, 10, 1),
        };
        db.Personen.Add(anna);
        await db.SaveChangesAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    /// <summary>Protokolleintrag zur Schweizer Ortszeit.</summary>
    private async Task EintragAsync(DateTime lokal, long stelle = 1, int treffer = 1, string merkmale = "AHV-Nummer")
    {
        await using var db = new NadDbContext(options);
        var zeitpunkt = new DateTimeOffset(lokal, TimeZoneInfo.FindSystemTimeZoneById("Europe/Zurich").GetUtcOffset(lokal));
        db.Protokolleintraege.Add(new Protokolleintrag
        {
            Zeitpunkt = zeitpunkt.ToUniversalTime(), BenutzerId = stelle == 1 ? 3 : 4, BerechtigteStelleId = stelle,
            ZweckId = stelle == 1 ? 1 : 2, Identifikationsmerkmale = merkmale, AnzahlTreffer = treffer,
            PersonId = treffer == 1 ? anna.Id : null,
        });
        await db.SaveChangesAsync();
    }

    [Fact]
    [UseCase("UC-003", BusinessRules = ["BR-004"])]
    public async Task ZeigtHeuteUndDie29TageDavorNeuesteZuerst()
    {
        await EintragAsync(new DateTime(2026, 11, 16, 0, 0, 0));   // 29 Tage vor heute, erster Moment
        await EintragAsync(new DateTime(2026, 11, 15, 23, 59, 59)); // 30 Tage vor heute
        await EintragAsync(new DateTime(2026, 12, 15, 10, 30, 0));  // heute

        var result = await handler.HandleAsync(new UC003_Query(Dsv), CancellationToken.None);

        Assert.Equal(2, result.Anzahl);
        Assert.True(result.Eintraege[0].Zeitpunkt > result.Eintraege[1].Zeitpunkt);
    }

    [Fact]
    [UseCase("UC-003")]
    public async Task ZeigtAlleAngabenEinesEintrags()
    {
        await EintragAsync(new DateTime(2026, 12, 14, 9, 0, 0), merkmale: "AHV-Nummer 756.1234.5678.97");

        var zeile = (await handler.HandleAsync(new UC003_Query(Dsv), CancellationToken.None)).Eintraege.Single();

        Assert.Equal("Steueramt Kanton Bern", zeile.BerechtigteStelle);
        Assert.Equal("Sandra Keller", zeile.Sachbearbeitende);
        Assert.Equal("Steuerveranlagung", zeile.Zweck);
        Assert.Equal("AHV-Nummer 756.1234.5678.97", zeile.Identifikationsmerkmale);
        Assert.Equal(1, zeile.AnzahlTreffer);
        Assert.Equal(anna.AhvNummer, zeile.PersonAhvNummer);
        Assert.Equal("Muster", zeile.PersonName);
        Assert.Equal("Anna", zeile.PersonVorname);
    }

    [Fact]
    [UseCase("UC-003")]
    public async Task ZeigtKeinePersonOhneGenauEinenTreffer()
    {
        await EintragAsync(new DateTime(2026, 12, 14, 9, 0, 0), treffer: 2);

        var zeile = (await handler.HandleAsync(new UC003_Query(Dsv), CancellationToken.None)).Eintraege.Single();

        Assert.Null(zeile.PersonAhvNummer);
        Assert.Null(zeile.PersonName);
    }

    [Fact]
    [UseCase("UC-003")]
    public async Task KombiniertFilter()
    {
        await EintragAsync(new DateTime(2026, 12, 1, 9, 0, 0), stelle: 1);
        await EintragAsync(new DateTime(2026, 12, 1, 10, 0, 0), stelle: 2);
        await EintragAsync(new DateTime(2026, 12, 5, 9, 0, 0), stelle: 1);

        var result = await handler.HandleAsync(
            new UC003_Query(Dsv, Beginn: new(2026, 12, 1), Ende: new(2026, 12, 1), BerechtigteStelleId: 1), CancellationToken.None);

        Assert.Equal(1, result.Anzahl);
        Assert.Equal("Steueramt Kanton Bern", result.Eintraege[0].BerechtigteStelle);
    }

    [Fact]
    [UseCase("UC-003", BusinessRules = ["BR-004"])]
    public async Task ZeitraumUmfasstErstenUndLetztenTag()
    {
        await EintragAsync(new DateTime(2026, 12, 1, 0, 0, 0));
        await EintragAsync(new DateTime(2026, 12, 3, 23, 59, 59));
        await EintragAsync(new DateTime(2026, 12, 4, 0, 0, 0));

        var result = await handler.HandleAsync(new UC003_Query(Dsv, new(2026, 12, 1), new(2026, 12, 3)), CancellationToken.None);

        Assert.Equal(2, result.Anzahl);
    }

    [Fact]
    [UseCase("UC-003", BusinessRules = ["BR-004"])]
    public async Task NurBeginnReichtBisHeute()
    {
        await EintragAsync(new DateTime(2026, 1, 10, 9, 0, 0));
        await EintragAsync(new DateTime(2026, 12, 15, 9, 0, 0));

        var result = await handler.HandleAsync(new UC003_Query(Dsv, Beginn: new(2026, 1, 10)), CancellationToken.None);

        Assert.Equal(2, result.Anzahl);
    }

    [Fact]
    [UseCase("UC-003", BusinessRules = ["BR-004"])]
    public async Task NurEndeUmfasstAlleTageBisZumEnde()
    {
        await EintragAsync(new DateTime(2025, 5, 1, 9, 0, 0));
        await EintragAsync(new DateTime(2026, 6, 30, 9, 0, 0));
        await EintragAsync(new DateTime(2026, 7, 1, 9, 0, 0));

        var result = await handler.HandleAsync(new UC003_Query(Dsv, Ende: new(2026, 6, 30)), CancellationToken.None);

        Assert.Equal(2, result.Anzahl);
    }

    [Fact]
    [UseCase("UC-003", BusinessRules = ["BR-003"])]
    public async Task FiltertNachAhvNummerDerGefundenenPerson()
    {
        await EintragAsync(new DateTime(2026, 12, 14, 9, 0, 0), treffer: 1);
        await EintragAsync(new DateTime(2026, 12, 14, 10, 0, 0), treffer: 2);
        await EintragAsync(new DateTime(2026, 12, 14, 11, 0, 0), treffer: 0);

        var result = await handler.HandleAsync(
            new UC003_Query(Dsv, AhvNummer: anna.AhvNummer.Replace(".", "")), CancellationToken.None);

        Assert.Equal(1, result.Anzahl);
        Assert.Equal(1, result.Eintraege[0].AnzahlTreffer);
    }

    [Fact]
    [UseCase("UC-003", Scenario = "A1: Keine Berechtigung", BusinessRules = ["BR-001"], Requirements = ["NFR-002"])]
    public async Task VerweigertSachbearbeitendenDenZugriff()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.HandleAsync(new UC003_Query(TestBenutzer.SachbearbeitendeSteueramt), CancellationToken.None));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.HandleAsync(new UC003_Query(TestBenutzer.RegisterBern), CancellationToken.None));
    }

    [Fact]
    [UseCase("UC-003", Scenario = "A1: Keine Berechtigung", Requirements = ["NFR-002"])]
    public async Task VerweigertNichtAngemeldetenDenZugriff()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.HandleAsync(new UC003_Query(new System.Security.Claims.ClaimsPrincipal()), CancellationToken.None));
    }

    [Fact]
    [UseCase("UC-003", Scenario = "A2: Keine Protokolleinträge zu den Filtern")]
    public async Task FindetKeineEintraegeZuDenFiltern()
    {
        await EintragAsync(new DateTime(2026, 12, 14, 9, 0, 0), stelle: 1);

        var result = await handler.HandleAsync(new UC003_Query(Dsv, BerechtigteStelleId: 3), CancellationToken.None);

        Assert.True(result.Gueltig);
        Assert.Equal(0, result.Anzahl);
    }

    [Fact]
    [UseCase("UC-003", Scenario = "A3: Ungültiger Filter", BusinessRules = ["BR-004"])]
    public async Task MeldetEndeVorBeginn()
    {
        var result = await handler.HandleAsync(new UC003_Query(Dsv, new(2026, 12, 10), new(2026, 12, 1)), CancellationToken.None);

        Assert.False(result.Gueltig);
        Assert.Equal("Das Ende darf nicht vor dem Beginn liegen.", result.Fehler[UC003_Handler.FilterZeitraum]);
    }

    [Fact]
    [UseCase("UC-003", Scenario = "A3: Ungültiger Filter", BusinessRules = ["BR-003"])]
    public async Task MeldetUngueltigeAhvNummer()
    {
        var result = await handler.HandleAsync(new UC003_Query(Dsv, AhvNummer: "756.1234"), CancellationToken.None);

        Assert.Equal("AHV-Nummer ist ungültig.", result.Fehler[UC003_Handler.FilterAhvNummer]);
    }

    [Fact]
    [UseCase("UC-003", Scenario = "A4: Keine Protokolleinträge in den letzten 30 Tagen")]
    public async Task FindetKeineEintraegeInDenLetzten30Tagen()
    {
        await EintragAsync(new DateTime(2026, 10, 1, 9, 0, 0));

        var result = await handler.HandleAsync(new UC003_Query(Dsv), CancellationToken.None);

        Assert.Equal(0, result.Anzahl);
    }

    [Theory]
    [InlineData("UPDATE protokolleintrag SET anzahl_treffer = 0, person_id = NULL")]
    [InlineData("DELETE FROM protokolleintrag")]
    [InlineData("TRUNCATE protokolleintrag")]
    [UseCase("UC-003", BusinessRules = ["BR-002"], Requirements = ["NFR-003"])]
    public async Task ProtokolleintragKannNichtGeaendertOderGeloeschtWerden(string sql)
    {
        await EintragAsync(new DateTime(2026, 12, 14, 9, 0, 0));
        await using var db = new NadDbContext(options);

        var fehler = await Assert.ThrowsAsync<PostgresException>(() => db.Database.ExecuteSqlRawAsync(sql));

        Assert.Contains("NFR-003", fehler.MessageText);
        Assert.Equal(1, await db.Protokolleintraege.CountAsync());
    }
}
