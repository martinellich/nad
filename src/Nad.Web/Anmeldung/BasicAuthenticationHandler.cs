using System.Net.Http.Headers;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Nad.Web.Anmeldung;

/// <summary>HTTP-Basic-Anmeldung der Einwohnerregister an der Schnittstelle (NFR-002, ADR-001).</summary>
public sealed class BasicAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    DemoAnmeldung anmeldung) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string Schema = "Basic";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!AuthenticationHeaderValue.TryParse(Request.Headers.Authorization, out var header)
            || !string.Equals(header.Scheme, Schema, StringComparison.OrdinalIgnoreCase)
            || header.Parameter is null)
            return AuthenticateResult.NoResult();

        string decoded;
        try { decoded = Encoding.UTF8.GetString(Convert.FromBase64String(header.Parameter)); }
        catch (FormatException) { return AuthenticateResult.Fail("Ungültige Anmeldung"); }

        var teile = decoded.Split(':', 2);
        if (teile.Length != 2) return AuthenticateResult.Fail("Ungültige Anmeldung");

        var benutzer = await anmeldung.PruefenAsync(teile[0], teile[1], Context.RequestAborted);
        if (benutzer is null) return AuthenticateResult.Fail("Ungültige Anmeldung");

        return AuthenticateResult.Success(new AuthenticationTicket(NadClaims.Principal(benutzer, Schema), Schema));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Headers.WWWAuthenticate = "Basic realm=\"NAD\"";
        return base.HandleChallengeAsync(properties);
    }
}
