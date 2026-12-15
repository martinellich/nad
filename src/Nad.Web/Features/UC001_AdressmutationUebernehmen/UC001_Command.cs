using System.Security.Claims;

namespace Nad.Web.Features.UC001_AdressmutationUebernehmen;

/// <summary>UC-001 Schritt 1: die Adressmutation, wie das Einwohnerregister sie liefert.</summary>
public sealed record UC001_Command(
    ClaimsPrincipal User,
    int? BfsNummer,
    string? Mutationsart,
    DateOnly? Stichtag,
    string? AhvNummer,
    string? Name,
    string? Vorname,
    DateOnly? Geburtsdatum,
    string? Strasse,
    string? Hausnummer,
    int? Postleitzahl,
    string? Ort);

/// <summary>
/// UC-001 Schritt 7 und A1/A3/A4: übernommen mit Angabe der Wirksamkeit, oder zurückgewiesen mit allen Gründen.
/// </summary>
public sealed record UC001_Result(bool Uebernommen, bool Wirksam, long? AdressmutationId, IReadOnlyList<string> Gruende)
{
    public static UC001_Result Zurueckgewiesen(params IEnumerable<string> gruende) => new(false, false, null, [.. gruende]);
}
