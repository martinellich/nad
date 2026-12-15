using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Nad.Web.Anmeldung;
using Nad.Web.Data;
using Nad.Web.Domain;

namespace Nad.Web.Features.UC001_AdressmutationUebernehmen;

public sealed class UC001_Handler(
    IDbContextFactory<NadDbContext> dbFactory,
    IValidator<UC001_Command> validator,
    TimeProvider zeit)
{
    public const string PersonUnbekannt = "Person unbekannt";
    public const string GeburtsdatumPasstNicht = "Geburtsdatum passt nicht zur AHV-Nummer";

    public async Task<UC001_Result> HandleAsync(UC001_Command command, CancellationToken ct)
    {
        // Vorbedingung: angemeldetes Einwohnerregister mit genau einer Gemeinde (NFR-002). Die Schnittstelle prüft die
        // Rolle auch; der Handler verlässt sich nicht darauf.
        if (!command.User.IsInRole(nameof(Rolle.Einwohnerregister))
            || command.User.LongClaim(NadClaims.BfsNummer) is not { } registerGemeinde)
            throw new UnauthorizedAccessException();

        // Schritt 2, A1: alle Gründe einzeln sammeln.
        var gruende = (await validator.ValidateAsync(command, ct)).Errors.Select(e => e.ErrorMessage).ToList();

        await using var db = await dbFactory.CreateDbContextAsync(ct);

        // UC-001 BR-003: Die Adressmutation gilt der Gemeinde, der das liefernde Einwohnerregister zugeordnet ist.
        if (command.BfsNummer is { } bfs && (bfs != registerGemeinde || !await db.Gemeinden.AnyAsync(g => g.BfsNummer == bfs, ct)))
            gruende.Add("BFS-Gemeindenummer ist nicht die Gemeinde des Einwohnerregisters.");

        if (gruende.Count > 0) return UC001_Result.Zurueckgewiesen(gruende);

        var art = Enum.Parse<Mutationsart>(command.Mutationsart!);
        var ahv = AhvNummer.Normalisieren(command.AhvNummer)!;
        var stichtag = command.Stichtag!.Value;
        var gemeinde = command.BfsNummer!.Value;

        // Schritt 3: Person mit der AHV-Nummer suchen.
        var person = await db.Personen.SingleOrDefaultAsync(p => p.AhvNummer == ahv, ct);
        var neu = false;
        if (person is null)
        {
            // A3: Umzug oder Wegzug einer unbekannten Person.
            if (art != Mutationsart.Zuzug) return UC001_Result.Zurueckgewiesen(PersonUnbekannt);

            // A2: Die Person wird mit AHV-Nummer, Name, Vorname und Geburtsdatum erfasst.
            person = new Person
            {
                AhvNummer = ahv,
                Name = command.Name!,
                Vorname = command.Vorname!,
                Geburtsdatum = command.Geburtsdatum!.Value,
                Strasse = command.Strasse!,
                Postleitzahl = command.Postleitzahl!.Value,
                Ort = command.Ort!,
                Wohnsitzgemeinde = gemeinde,
                Stichtag = stichtag,
            };
            db.Personen.Add(person);
            neu = true;
        }
        // UC-001 BR-006: Das Geburtsdatum einer erfassten Person ändert sich nicht (A4).
        else if (person.Geburtsdatum != command.Geburtsdatum)
        {
            return UC001_Result.Zurueckgewiesen(GeburtsdatumPasstNicht);
        }

        // Schritt 4: Wirksamkeit prüfen.
        // UC-001 BR-004: Die erste Adressmutation einer neu erfassten Person ist immer wirksam.
        var wirksam = neu || IstWirksam(person, art, stichtag, gemeinde);

        if (wirksam)
        {
            // UC-001 BR-006: Name und Vorname einer wirksamen Adressmutation ersetzen die bisherigen Werte.
            person.Name = command.Name!;
            person.Vorname = command.Vorname!;
            person.Stichtag = stichtag;
            if (art == Mutationsart.Wegzug)
            {
                // A6: Wegzug; Wohnadresse und Wohnsitzgemeinde bleiben als letzte bekannte Werte.
                person.WohnsitzStatus = Wohnsitzstatus.Weggezogen;
            }
            else
            {
                // Schritt 5: Wohnadresse und Wohnsitzgemeinde übernehmen, Wohnsitzstatus «Wohnhaft».
                // UC-001 BR-004: Ein Zuzug setzt die liefernde Gemeinde als Wohnsitzgemeinde.
                person.Strasse = command.Strasse!;
                person.Hausnummer = command.Hausnummer;
                person.Postleitzahl = command.Postleitzahl!.Value;
                person.Ort = command.Ort!;
                person.Wohnsitzgemeinde = gemeinde;
                person.WohnsitzStatus = Wohnsitzstatus.Wohnhaft;
            }
        }
        // A5: nicht wirksam, die Person bleibt unverändert.

        // Schritt 6: Adressmutation mit dem Zeitpunkt der Übernahme speichern.
        var mutation = new Adressmutation
        {
            Person = person,
            Gemeinde = gemeinde,
            Mutationsart = art,
            Stichtag = stichtag,
            Strasse = command.Strasse,
            Hausnummer = command.Hausnummer,
            Postleitzahl = command.Postleitzahl,
            Ort = command.Ort,
            EmpfangenAm = zeit.GetUtcNow(),
        };
        db.Adressmutationen.Add(mutation);
        await db.SaveChangesAsync(ct);

        // Schritt 7: Empfang bestätigen und melden, ob die Adressmutation wirksam ist.
        return new UC001_Result(true, wirksam, mutation.Id, []);
    }

    private static bool IstWirksam(Person person, Mutationsart art, DateOnly stichtag, int gemeinde)
    {
        // UC-001 BR-004: Der Stichtag liegt nicht vor dem der letzten wirksamen Adressmutation; bei gleichem Stichtag
        // gilt die zuletzt empfangene. Diese Bedingung gilt für jede Mutationsart.
        if (stichtag < person.Stichtag) return false;

        // UC-001 BR-004: Umzug und Wegzug nur für eine wohnhafte Person aus ihrer Wohnsitzgemeinde; ein Zuzug aus jeder Gemeinde.
        return art == Mutationsart.Zuzug
               || (person.WohnsitzStatus == Wohnsitzstatus.Wohnhaft && person.Wohnsitzgemeinde == gemeinde);
    }
}
