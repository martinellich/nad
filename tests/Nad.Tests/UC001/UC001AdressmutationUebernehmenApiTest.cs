using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Nad.Tests.Infrastruktur;
using Nad.Web.Data;

namespace Nad.Tests.UC001;

[Collection(PostgresCollection.Name)]
public sealed class UC001AdressmutationUebernehmenApiTest(PostgresFixture postgres) : IAsyncLifetime
{
    private NadWebFactory factory = null!;

    private static object Zuzug(int bfs = 351) => new
    {
        bfsNummer = bfs, mutationsart = "Zuzug", stichtag = "2026-11-01", ahvNummer = DemoDaten.Ahv("222333444"),
        name = "Muster", vorname = "Anna", geburtsdatum = "1985-03-12", strasse = "Bahnhofstrasse", hausnummer = "12",
        postleitzahl = 3011, ort = "Bern",
    };

    public async Task InitializeAsync()
    {
        factory = new NadWebFactory(await postgres.NeueVerbindungAsync());
    }

    public async Task DisposeAsync() => await factory.DisposeAsync();

    [Fact]
    [UseCase("UC-001")]
    public async Task BestaetigtEmpfangUndWirksamkeit()
    {
        var antwort = await factory.Register("register-bern").PostAsJsonAsync("/api/adressmutationen", Zuzug());

        Assert.Equal(HttpStatusCode.OK, antwort.StatusCode);
        var json = await antwort.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(json.GetProperty("wirksam").GetBoolean());
        Assert.True(json.GetProperty("adressmutationId").GetInt64() > 0);
    }

    [Fact]
    [UseCase("UC-001", Scenario = "A1: Unvollständige oder ungültige Adressmutation", BusinessRules = ["BR-003"])]
    public async Task MeldetGruendeDerZurueckweisung()
    {
        var antwort = await factory.Register("register-bern").PostAsJsonAsync("/api/adressmutationen", Zuzug(bfs: 942));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, antwort.StatusCode);
        var json = await antwort.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("BFS-Gemeindenummer ist nicht die Gemeinde des Einwohnerregisters.",
            json.GetProperty("gruende")[0].GetString());
    }

    [Fact]
    [UseCase("UC-001", Requirements = ["NFR-002"])]
    public async Task VerlangtAnmeldung()
    {
        var client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });

        var antwort = await client.PostAsJsonAsync("/api/adressmutationen", Zuzug());

        Assert.Equal(HttpStatusCode.Unauthorized, antwort.StatusCode);
    }

    [Fact]
    [UseCase("UC-001", Requirements = ["NFR-002"])]
    public async Task WeistFalschesPasswortAb()
    {
        var antwort = await factory.Register("register-bern", "falsch").PostAsJsonAsync("/api/adressmutationen", Zuzug());

        Assert.Equal(HttpStatusCode.Unauthorized, antwort.StatusCode);
    }

    [Fact]
    [UseCase("UC-001", Requirements = ["NFR-002"])]
    public async Task NurEinwohnerregisterDuerfenLiefern()
    {
        var antwort = await factory.Register("s.keller").PostAsJsonAsync("/api/adressmutationen", Zuzug());

        Assert.Equal(HttpStatusCode.Forbidden, antwort.StatusCode);
    }
}
