using Microsoft.EntityFrameworkCore;
using Nad.Web.Data;
using Nad.Web.Domain;

namespace Nad.Web.Features.UC003_ZugriffsprotokollEinsehen;

public sealed class UC003_Handler(IDbContextFactory<NadDbContext> dbFactory, TimeProvider zeit)
{
    public const string KeineEintraege = "Keine Protokolleinträge gefunden";
    public const string EndeVorBeginn = "Das Ende darf nicht vor dem Beginn liegen.";
    public const string AhvUngueltig = "AHV-Nummer ist ungültig.";
    public const string FilterZeitraum = "Zeitraum";
    public const string FilterAhvNummer = "AhvNummer";

    private static readonly TimeZoneInfo Schweiz = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zurich");

    public async Task<UC003_Result> HandleAsync(UC003_Query query, CancellationToken ct)
    {
        PruefeRolle(query);

        // Schritt 5, A3: Filter prüfen.
        var fehler = new Dictionary<string, string>();
        if (query.Beginn is { } b && query.Ende is { } e && e < b)
            fehler[FilterZeitraum] = EndeVorBeginn;
        string? ahv = null;
        if (!string.IsNullOrWhiteSpace(query.AhvNummer))
        {
            // UC-003 BR-003: Die AHV-Nummer des Filters muss gültig sein (UC-001 BR-002).
            ahv = AhvNummer.Normalisieren(query.AhvNummer);
            if (ahv is null) fehler[FilterAhvNummer] = AhvUngueltig;
        }
        if (fehler.Count > 0) return new UC003_Result([], fehler);

        var (von, bis) = Zeitraum(query.Beginn, query.Ende);

        await using var db = await dbFactory.CreateDbContextAsync(ct);
        // UC-003 BR-002: Das Zugriffsprotokoll wird nur gelesen.
        var eintraege = db.Protokolleintraege.AsNoTracking();
        if (von is { } v) eintraege = eintraege.Where(p => p.Zeitpunkt >= v);
        if (bis is { } x) eintraege = eintraege.Where(p => p.Zeitpunkt < x);
        if (query.BerechtigteStelleId is { } stelle) eintraege = eintraege.Where(p => p.BerechtigteStelleId == stelle);
        // UC-003 BR-003: Filter nach der AHV-Nummer der gefundenen Person; Suchen ohne genau einen Treffer erscheinen nicht.
        if (ahv is not null) eintraege = eintraege.Where(p => p.Person != null && p.Person.AhvNummer == ahv);

        var zeilen = await eintraege
            .OrderByDescending(p => p.Zeitpunkt).ThenByDescending(p => p.Id)
            .Select(p => new UC003_Zeile(
                p.Zeitpunkt,
                p.BerechtigteStelle.Name,
                p.Benutzer.Name,
                p.Zweck.Bezeichnung,
                p.Identifikationsmerkmale,
                p.AnzahlTreffer,
                // Schritt 3: von der gefundenen Person nur AHV-Nummer, Name und Vorname, und nur bei genau einem Treffer.
                p.AnzahlTreffer == 1 ? p.Person!.AhvNummer : null,
                p.AnzahlTreffer == 1 ? p.Person!.Name : null,
                p.AnzahlTreffer == 1 ? p.Person!.Vorname : null))
            .ToListAsync(ct);

        return new UC003_Result(zeilen, fehler);
    }

    public async Task<IReadOnlyList<UC003_Stelle>> StellenAsync(UC003_Query query, CancellationToken ct)
    {
        PruefeRolle(query);
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        return await db.BerechtigteStellen.AsNoTracking().OrderBy(s => s.Name)
            .Select(s => new UC003_Stelle(s.Id, s.Name)).ToListAsync(ct);
    }

    private static void PruefeRolle(UC003_Query query)
    {
        // UC-003 BR-001: Nur Datenschutzverantwortliche sehen das Zugriffsprotokoll (Schritt 2, A1).
        if (!query.User.IsInRole(nameof(Rolle.Datenschutzverantwortliche)))
            throw new UnauthorizedAccessException();
    }

    /// <summary>Zeitraum in UTC, halboffen [von, bis).</summary>
    private (DateTimeOffset? Von, DateTimeOffset? Bis) Zeitraum(DateOnly? beginn, DateOnly? ende)
    {
        var heute = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(zeit.GetUtcNow(), Schweiz).DateTime);
        // UC-003 BR-004: Ohne Zeitraum gelten heute und die 29 Tage davor. Ist nur der Beginn gesetzt, reicht der
        // Zeitraum bis heute; ist nur das Ende gesetzt, umfasst er alle Tage bis zum Ende. Beide Tage zählen mit.
        DateOnly? von, bis;
        if (beginn is null && ende is null) (von, bis) = (heute.AddDays(-29), heute);
        else if (ende is null) (von, bis) = (beginn, heute);
        else (von, bis) = (beginn, ende);
        return (von is { } v ? TagesBeginn(v) : null, bis is { } b ? TagesBeginn(b.AddDays(1)) : null);
    }

    private static DateTimeOffset TagesBeginn(DateOnly tag)
    {
        var lokal = tag.ToDateTime(TimeOnly.MinValue);
        return new DateTimeOffset(lokal, Schweiz.GetUtcOffset(lokal)).ToUniversalTime();
    }
}
