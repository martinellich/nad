using System.Security.Claims;

namespace Nad.Web.Features.UC003_ZugriffsprotokollEinsehen;

/// <summary>UC-003 Schritt 4: die gesetzten Filter. Ohne Filter gilt die Anzeige von Schritt 3.</summary>
public sealed record UC003_Query(
    ClaimsPrincipal User,
    DateOnly? Beginn = null,
    DateOnly? Ende = null,
    long? BerechtigteStelleId = null,
    string? AhvNummer = null);

public sealed record UC003_Zeile(
    DateTimeOffset Zeitpunkt,
    string BerechtigteStelle,
    string Sachbearbeitende,
    string Zweck,
    string Identifikationsmerkmale,
    int AnzahlTreffer,
    string? PersonAhvNummer,
    string? PersonName,
    string? PersonVorname);

/// <summary>Ergebnis: die Protokolleinträge mit ihrer Anzahl, oder die Fehler je Filter (A3).</summary>
public sealed record UC003_Result(IReadOnlyList<UC003_Zeile> Eintraege, IReadOnlyDictionary<string, string> Fehler)
{
    public int Anzahl => Eintraege.Count;
    public bool Gueltig => Fehler.Count == 0;
}

public sealed record UC003_Stelle(long Id, string Name);
