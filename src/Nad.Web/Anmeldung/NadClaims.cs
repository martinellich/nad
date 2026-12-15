using System.Security.Claims;
using Nad.Web.Data;

namespace Nad.Web.Anmeldung;

/// <summary>Claims eines angemeldeten Benutzers (NFR-002).</summary>
public static class NadClaims
{
    public const string BenutzerId = "nad:benutzer_id";
    public const string StelleId = "nad:berechtigte_stelle_id";
    public const string BfsNummer = "nad:bfs_nummer";

    public static ClaimsPrincipal Principal(Benutzer benutzer, string schema)
    {
        List<Claim> claims =
        [
            new(ClaimTypes.Name, benutzer.Name),
            new(ClaimTypes.NameIdentifier, benutzer.Benutzername),
            new(ClaimTypes.Role, benutzer.Rolle.ToString()),
            new(BenutzerId, benutzer.Id.ToString()),
        ];
        if (benutzer.BerechtigteStelleId is { } stelle) claims.Add(new(StelleId, stelle.ToString()));
        if (benutzer.BfsNummer is { } bfs) claims.Add(new(BfsNummer, bfs.ToString()));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, schema));
    }

    public static long? LongClaim(this ClaimsPrincipal user, string type) =>
        long.TryParse(user.FindFirstValue(type), out var v) ? v : null;
}
