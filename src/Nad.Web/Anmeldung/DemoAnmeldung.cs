using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Nad.Web.Data;

namespace Nad.Web.Anmeldung;

/// <summary>
/// Anmeldung mit synthetischen Demo-Benutzern (ADR-001). Alle Demo-Benutzer haben dasselbe Passwort aus der
/// Konfiguration <c>Demo:Passwort</c> (lokal über user-secrets). In der Produktion ersetzt eIAM diese Klasse.
/// </summary>
public sealed class DemoAnmeldung(IDbContextFactory<NadDbContext> dbFactory, IConfiguration configuration)
{
    public async Task<Benutzer?> PruefenAsync(string? benutzername, string? passwort, CancellationToken ct)
    {
        var erwartet = configuration["Demo:Passwort"];
        if (string.IsNullOrEmpty(erwartet) || string.IsNullOrEmpty(benutzername) || passwort is null) return null;
        if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(passwort), Encoding.UTF8.GetBytes(erwartet)))
            return null;
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        return await db.Benutzer.AsNoTracking().SingleOrDefaultAsync(b => b.Benutzername == benutzername, ct);
    }
}
