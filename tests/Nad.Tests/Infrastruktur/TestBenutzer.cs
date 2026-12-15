using System.Security.Claims;
using Nad.Web.Anmeldung;
using Nad.Web.Data;

namespace Nad.Tests.Infrastruktur;

/// <summary>Die synthetischen Demo-Benutzer der Stammdaten als angemeldete Benutzer.</summary>
public static class TestBenutzer
{
    public static ClaimsPrincipal RegisterBern => Von("register-bern");
    public static ClaimsPrincipal RegisterThun => Von("register-thun");
    public static ClaimsPrincipal SachbearbeitendeSteueramt => Von("s.keller");
    public static ClaimsPrincipal SachbearbeitendeAusgleichsstelle => Von("m.roth");
    public static ClaimsPrincipal Datenschutzverantwortliche => Von("d.weber");

    private static ClaimsPrincipal Von(string benutzername) =>
        NadClaims.Principal(Stammdaten.Benutzer.Single(b => b.Benutzername == benutzername), "Test");
}

public static class Zeit
{
    /// <summary>Dienstag, 15. Dezember 2026, 11:00 Uhr in der Schweiz.</summary>
    public static readonly DateTimeOffset Jetzt = new(2026, 12, 15, 10, 0, 0, TimeSpan.Zero);
    public static readonly DateOnly Heute = new(2026, 12, 15);
}
