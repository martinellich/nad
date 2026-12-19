using System.Security.Claims;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Nad.Web.Anmeldung;
using Nad.Web.Data;
using Nad.Web.Domain;

namespace Nad.Web.Features.UC002_AdresseAbfragen;

public sealed class UC002_Handler(
    IDbContextFactory<NadDbContext> dbFactory,
    IValidator<UC002_Query> validator,
    TimeProvider zeit)
{
    public const string KeinePersonGefunden = "Keine Person gefunden";
    public const string ZweckNichtZulaessig = "Zweck ist für Ihre berechtigte Stelle nicht zulässig.";

    /// <summary>Schritt 3: die zulässigen Zwecke der berechtigten Stelle des angemeldeten Benutzers.</summary>
    public async Task<IReadOnlyList<UC002_Zweck>> ZweckeAsync(ClaimsPrincipal user, CancellationToken ct)
    {
        var (_, stelleId) = PruefeRolle(user);
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        // UC-002 BR-001: Zur Auswahl stehen nur die Zwecke, die der berechtigten Stelle zugeordnet sind.
        return await db.Zwecke.AsNoTracking()
            .Where(z => z.Stellen.Any(s => s.Id == stelleId))
            .OrderBy(z => z.Bezeichnung)
            .Select(z => new UC002_Zweck(z.Id, z.Bezeichnung, z.Grundlage))
            .ToListAsync(ct);
    }

    public async Task<UC002_Result> HandleAsync(UC002_Query query, CancellationToken ct)
    {
        var (benutzerId, stelleId) = PruefeRolle(query.User);

        // Schritt 6, A3: Zweck und Identifikationsmerkmale prüfen; jedes betroffene Feld erhält seinen Fehler.
        var fehler = new Dictionary<string, string>();
        foreach (var f in (await validator.ValidateAsync(query, ct)).Errors)
            fehler.TryAdd(f.PropertyName, f.ErrorMessage);

        await using var db = await dbFactory.CreateDbContextAsync(ct);

        // UC-002 BR-001: Die Sachbearbeitende kann nur einen Zweck ihrer berechtigten Stelle wählen.
        if (query.ZweckId is { } zweckId
            && !await db.BerechtigteStellen.AnyAsync(s => s.Id == stelleId && s.Zwecke.Any(z => z.Id == zweckId), ct))
            fehler.TryAdd(UC002_Validator.FeldZweck, ZweckNichtZulaessig);

        // UC-002 BR-004: Eine zurückgewiesene Eingabe ist keine Abfrage und wird nicht protokolliert.
        if (fehler.Count > 0) return UC002_Result.Ungueltig(fehler);

        // Schritt 7: Personen suchen, die zu den Identifikationsmerkmalen der gewählten Suche passen.
        var personen = db.Personen.AsNoTracking();
        string identifikationsmerkmale;
        if (query.Suche == UC002_Suche.AhvNummer)
        {
            // UC-002 BR-002: Gesucht wird nur mit der AHV-Nummer der gewählten Suche.
            var ahv = AhvNummer.Normalisieren(query.AhvNummer)!;
            personen = personen.Where(p => p.AhvNummer == ahv);
            // UC-002 BR-004: Die AHV-Nummer wird im Format 756.XXXX.XXXX.XX protokolliert.
            identifikationsmerkmale = $"AHV-Nummer {ahv}";
        }
        else
        {
            // UC-002 BR-002: Name und Vorname werden ohne Unterschied von Gross- und Kleinschreibung verglichen.
            var name = query.Name!.Trim().ToLowerInvariant();
            var vorname = query.Vorname!.Trim().ToLowerInvariant();
            var geburtsdatum = query.Geburtsdatum!.Value;
            personen = personen.Where(p =>
                p.Name.ToLower() == name && p.Vorname.ToLower() == vorname && p.Geburtsdatum == geburtsdatum);
            // UC-002 BR-004: Name, Vorname und Geburtsdatum werden so protokolliert, wie sie eingegeben wurden.
            identifikationsmerkmale = $"{query.Name}, {query.Vorname}, {geburtsdatum:dd.MM.yyyy}";
        }

        var anzahl = await personen.CountAsync(ct);

        // UC-002 BR-003: Die Daten einer Person gibt es nur bei genau einem Treffer; sonst nur die Anzahl (A4, A5).
        var person = anzahl == 1
            ? await personen.Select(p => new
            {
                p.Id,
                Daten = new UC002_Person(p.Name, p.Vorname, p.Geburtsdatum, p.Strasse, p.Hausnummer, p.Postleitzahl,
                    p.Ort, p.WohnsitzgemeindeRef.Name, p.Wohnsitzgemeinde, p.WohnsitzStatus, p.Stichtag),
            }).SingleAsync(ct)
            : null;

        // Schritt 8, A4, A5. UC-002 BR-004: Jede durchgeführte Abfrage erzeugt genau einen Protokolleintrag mit
        // Zeitpunkt, Sachbearbeitender, berechtigter Stelle, Zweck, Identifikationsmerkmalen, Anzahl Treffer und,
        // bei genau einem Treffer, der gefundenen Person.
        db.Protokolleintraege.Add(new Protokolleintrag
        {
            Zeitpunkt = zeit.GetUtcNow(),
            BenutzerId = benutzerId,
            BerechtigteStelleId = stelleId,
            ZweckId = query.ZweckId!.Value,
            Identifikationsmerkmale = identifikationsmerkmale,
            AnzahlTreffer = anzahl,
            PersonId = person?.Id,
        });
        await db.SaveChangesAsync(ct);

        // Schritt 9, A6: Die Seite kennzeichnet nach einem Wegzug Wohnadresse und Wohnsitzgemeinde als letzte bekannte Werte.
        return new UC002_Result(new Dictionary<string, string>(), anzahl, person?.Daten);
    }

    private static (long BenutzerId, long StelleId) PruefeRolle(ClaimsPrincipal user)
    {
        // UC-002 BR-005: Nur Sachbearbeitende einer berechtigten Stelle fragen Adressen ab (Schritt 2, A1).
        if (!user.IsInRole(nameof(Rolle.Sachbearbeitende))
            || user.LongClaim(NadClaims.BenutzerId) is not { } benutzerId
            || user.LongClaim(NadClaims.StelleId) is not { } stelleId)
            throw new UnauthorizedAccessException();
        return (benutzerId, stelleId);
    }
}
