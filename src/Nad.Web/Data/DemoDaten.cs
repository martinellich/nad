using Microsoft.EntityFrameworkCore;
using Nad.Web.Domain;

namespace Nad.Web.Data;

/// <summary>
/// Synthetische Demo-Daten für die lokale Vorführung (C-007): Personen und Protokolleinträge, wie UC-001 und UC-002
/// sie erzeugen würden. Nur in der Entwicklung, nur wenn die Datenbank noch keine Person enthält.
/// </summary>
public static class DemoDaten
{
    public static string Ahv(string neunZiffern)
    {
        var zwoelf = "756" + neunZiffern;
        return Domain.AhvNummer.Normalisieren(zwoelf + AhvNummer.Pruefziffer(zwoelf))!;
    }

    public static async Task EinspielenAsync(NadDbContext db, TimeProvider zeit)
    {
        if (await db.Personen.AnyAsync()) return;

        Person P(string ahv, string name, string vorname, int jahr, string strasse, string nr, int plz, string ort, int gemeinde) => new()
        {
            AhvNummer = Ahv(ahv), Name = name, Vorname = vorname, Geburtsdatum = new DateOnly(jahr, 3, 12),
            Strasse = strasse, Hausnummer = nr, Postleitzahl = plz, Ort = ort, Wohnsitzgemeinde = gemeinde,
            Stichtag = new DateOnly(2026, 10, 1), WohnsitzStatus = Wohnsitzstatus.Wohnhaft,
        };

        var muster = P("123456789", "Muster", "Anna", 1985, "Bahnhofstrasse", "12", 3000, "Bern", 351);
        var meier1 = P("234567891", "Meier", "Peter", 1970, "Marktgasse", "5", 3600, "Thun", 942);
        var meier2 = P("345678912", "Meier", "Peter", 1970, "Seestrasse", "41", 3011, "Bern", 351);
        var keller = P("456789123", "Brunner", "Lea", 1999, "Kramgasse", "8", 3011, "Bern", 351);
        keller.WohnsitzStatus = Wohnsitzstatus.Weggezogen;
        db.Personen.AddRange(muster, meier1, meier2, keller);
        await db.SaveChangesAsync();

        var jetzt = zeit.GetUtcNow();
        db.Protokolleintraege.AddRange(
            new Protokolleintrag { Zeitpunkt = jetzt.AddDays(-2), BenutzerId = 3, BerechtigteStelleId = 1, ZweckId = 1,
                Identifikationsmerkmale = $"AHV-Nummer {muster.AhvNummer}", AnzahlTreffer = 1, PersonId = muster.Id },
            new Protokolleintrag { Zeitpunkt = jetzt.AddDays(-1), BenutzerId = 3, BerechtigteStelleId = 1, ZweckId = 4,
                Identifikationsmerkmale = "Meier, Peter, 12.03.1970", AnzahlTreffer = 2 },
            new Protokolleintrag { Zeitpunkt = jetzt.AddHours(-3), BenutzerId = 4, BerechtigteStelleId = 2, ZweckId = 2,
                Identifikationsmerkmale = $"AHV-Nummer {keller.AhvNummer}", AnzahlTreffer = 1, PersonId = keller.Id },
            new Protokolleintrag { Zeitpunkt = jetzt.AddDays(-45), BenutzerId = 4, BerechtigteStelleId = 2, ZweckId = 2,
                Identifikationsmerkmale = "Unbekannt, Max, 01.01.1960", AnzahlTreffer = 0 });
        await db.SaveChangesAsync();
    }
}
