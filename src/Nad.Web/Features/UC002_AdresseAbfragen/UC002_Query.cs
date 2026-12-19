using System.Security.Claims;
using Nad.Web.Domain;

namespace Nad.Web.Features.UC002_AdresseAbfragen;

/// <summary>UC-002 Schritt 4 und A2: die zwei Suchen nach UC-002 BR-002.</summary>
public enum UC002_Suche { AhvNummer, NameVornameGeburtsdatum }

/// <summary>UC-002 Schritte 4 und 5: Zweck, gewählte Suche und deren Identifikationsmerkmale.</summary>
public sealed record UC002_Query(
    ClaimsPrincipal User,
    long? ZweckId,
    UC002_Suche Suche,
    string? AhvNummer = null,
    string? Name = null,
    string? Vorname = null,
    DateOnly? Geburtsdatum = null);

/// <summary>Ein zulässiger Zweck der berechtigten Stelle (Schritt 3).</summary>
public sealed record UC002_Zweck(long Id, string Bezeichnung, string Grundlage);

/// <summary>Die Daten der gefundenen Person (Schritt 9, A6).</summary>
public sealed record UC002_Person(
    string Name,
    string Vorname,
    DateOnly Geburtsdatum,
    string Strasse,
    string? Hausnummer,
    int Postleitzahl,
    string Ort,
    string Wohnsitzgemeinde,
    int BfsNummer,
    Wohnsitzstatus WohnsitzStatus,
    DateOnly Stichtag)
{
    public bool Weggezogen => WohnsitzStatus == Wohnsitzstatus.Weggezogen;
}

/// <summary>
/// Ergebnis: die Fehler je Feld (A3), oder die Anzahl Treffer einer protokollierten Abfrage und, bei genau einem
/// Treffer, die Person.
/// </summary>
public sealed record UC002_Result(IReadOnlyDictionary<string, string> Fehler, int? AnzahlTreffer, UC002_Person? Person)
{
    public bool Gueltig => Fehler.Count == 0;

    public static UC002_Result Ungueltig(IReadOnlyDictionary<string, string> fehler) => new(fehler, null, null);
}
