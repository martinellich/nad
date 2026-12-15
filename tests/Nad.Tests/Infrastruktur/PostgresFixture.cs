using Microsoft.EntityFrameworkCore;
using Nad.Web.Data;
using Npgsql;
using Testcontainers.PostgreSql;

namespace Nad.Tests.Infrastruktur;

/// <summary>
/// Ein PostgreSQL-Container für alle Tests. Die Migrationen laufen einmal in eine Vorlage; jeder Test bekommt eine
/// eigene Datenbank als Kopie der Vorlage, weil Protokolleinträge nicht gelöscht werden können (NFR-003).
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer container = new PostgreSqlBuilder("postgres:17").Build();
    private int zaehler;

    public async Task InitializeAsync()
    {
        await container.StartAsync();
        var vorlage = Verbindung("vorlage");
        await ErstellenAsync("CREATE DATABASE vorlage");
        await using var db = new NadDbContext(Optionen(vorlage));
        await db.Database.MigrateAsync();
        NpgsqlConnection.ClearAllPools();
    }

    public Task DisposeAsync() => container.DisposeAsync().AsTask();

    /// <summary>Neue, leere Datenbank mit Schema und Stammdaten.</summary>
    public async Task<DbContextOptions<NadDbContext>> NeueDatenbankAsync() => Optionen(await NeueVerbindungAsync());

    /// <summary>Verbindung zu einer neuen, leeren Datenbank mit Schema und Stammdaten.</summary>
    public async Task<string> NeueVerbindungAsync()
    {
        var name = $"t{Interlocked.Increment(ref zaehler)}";
        await ErstellenAsync($"CREATE DATABASE {name} TEMPLATE vorlage");
        return Verbindung(name);
    }

    public string Verbindung(string datenbank) =>
        new NpgsqlConnectionStringBuilder(container.GetConnectionString()) { Database = datenbank }.ConnectionString;

    public static DbContextOptions<NadDbContext> Optionen(string verbindung) =>
        new DbContextOptionsBuilder<NadDbContext>().UseNpgsql(verbindung).Options;

    private async Task ErstellenAsync(string sql)
    {
        await using var c = new NpgsqlConnection(container.GetConnectionString());
        await c.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, c);
        await cmd.ExecuteNonQueryAsync();
    }
}

[CollectionDefinition(Name)]
public sealed class PostgresCollection : ICollectionFixture<PostgresFixture>
{
    public const string Name = "PostgreSQL";
}

public sealed class TestDbContextFactory(DbContextOptions<NadDbContext> options) : IDbContextFactory<NadDbContext>
{
    public NadDbContext CreateDbContext() => new(options);
}
