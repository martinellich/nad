using System.Net.Http.Headers;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace Nad.Tests.Infrastruktur;

/// <summary>Die Anwendung in-process gegen eine eigene Testdatenbank.</summary>
public sealed class NadWebFactory(string verbindung) : WebApplicationFactory<Program>
{
    /// <summary>Testwert für die synthetischen Demo-Benutzer, kein Zugangsdatum.</summary>
    public const string TestPasswort = "test-nur-fuer-tests";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test");
        builder.UseStaticWebAssets(); // blazor.web.js und CSS auch ausserhalb von Development
        builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Nad"] = verbindung,
            ["Demo:Passwort"] = TestPasswort,
            ["Datenbank:BeimStartMigrieren"] = "false",
        }));
        builder.ConfigureServices(s => s.AddSingleton<TimeProvider>(new FakeTimeProvider(Zeit.Jetzt)));
    }

    public HttpClient Register(string benutzername, string passwort = TestPasswort)
    {
        var client = CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic",
            Convert.ToBase64String(Encoding.UTF8.GetBytes($"{benutzername}:{passwort}")));
        return client;
    }
}
