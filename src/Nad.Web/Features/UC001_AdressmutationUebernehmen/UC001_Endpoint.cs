using System.Security.Claims;
using Nad.Web.Anmeldung;
using Nad.Web.Domain;

namespace Nad.Web.Features.UC001_AdressmutationUebernehmen;

/// <summary>Schnittstelle des Einwohnerregisters für UC-001 (Schichten: API).</summary>
public static class UC001_Endpoint
{
    public sealed record Anfrage(
        int? BfsNummer, string? Mutationsart, DateOnly? Stichtag, string? AhvNummer, string? Name, string? Vorname,
        DateOnly? Geburtsdatum, string? Strasse, string? Hausnummer, int? Postleitzahl, string? Ort);

    public sealed record Bestaetigung(long AdressmutationId, bool Wirksam);

    public static void MapUC001(this WebApplication app)
    {
        app.MapPost("/api/adressmutationen", async (Anfrage a, ClaimsPrincipal user, UC001_Handler handler, CancellationToken ct) =>
            {
                var result = await handler.HandleAsync(new UC001_Command(user, a.BfsNummer, a.Mutationsart, a.Stichtag,
                    a.AhvNummer, a.Name, a.Vorname, a.Geburtsdatum, a.Strasse, a.Hausnummer, a.Postleitzahl, a.Ort), ct);
                return result.Uebernommen
                    ? Results.Ok(new Bestaetigung(result.AdressmutationId!.Value, result.Wirksam))
                    : Results.Problem(statusCode: StatusCodes.Status422UnprocessableEntity,
                        title: "Adressmutation zurückgewiesen",
                        extensions: new Dictionary<string, object?> { ["gruende"] = result.Gruende });
            })
            .RequireAuthorization(p => p
                .AddAuthenticationSchemes(BasicAuthenticationHandler.Schema)
                .RequireRole(nameof(Rolle.Einwohnerregister)))
            .DisableAntiforgery();
    }
}
