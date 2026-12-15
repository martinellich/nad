using FluentValidation;
using Nad.Web.Domain;

namespace Nad.Web.Features.UC001_AdressmutationUebernehmen;

/// <summary>UC-001 Schritt 2: prüft die Adressmutation nach BR-001, BR-002 und BR-005.</summary>
public sealed class UC001_Validator : AbstractValidator<UC001_Command>
{
    public UC001_Validator(TimeProvider zeit)
    {
        // UC-001 BR-001: BFS-Gemeindenummer, Mutationsart, Stichtag, AHV-Nummer, Name, Vorname, Geburtsdatum sind Pflicht.
        RuleFor(c => c.BfsNummer).NotNull().WithMessage("BFS-Gemeindenummer fehlt.");
        RuleFor(c => c.Mutationsart).NotEmpty().WithMessage("Mutationsart fehlt.");
        RuleFor(c => c.Mutationsart)
            .Must(m => Enum.TryParse<Mutationsart>(m, ignoreCase: false, out _))
            .When(c => !string.IsNullOrEmpty(c.Mutationsart))
            .WithMessage("Mutationsart ist nicht Zuzug, Umzug oder Wegzug.");
        RuleFor(c => c.Stichtag).NotNull().WithMessage("Stichtag fehlt.");
        RuleFor(c => c.AhvNummer).NotEmpty().WithMessage("AHV-Nummer fehlt.");
        RuleFor(c => c.Name).NotEmpty().WithMessage("Name fehlt.");
        RuleFor(c => c.Vorname).NotEmpty().WithMessage("Vorname fehlt.");
        RuleFor(c => c.Geburtsdatum).NotNull().WithMessage("Geburtsdatum fehlt.");

        // UC-001 BR-001: Bei Zuzug und Umzug sind Strasse, Postleitzahl und Ort Pflicht; die Postleitzahl ist vierstellig.
        When(c => c.Mutationsart is nameof(Mutationsart.Zuzug) or nameof(Mutationsart.Umzug), () =>
        {
            RuleFor(c => c.Strasse).NotEmpty().WithMessage("Strasse fehlt.");
            RuleFor(c => c.Postleitzahl).NotNull().WithMessage("Postleitzahl fehlt.");
            RuleFor(c => c.Postleitzahl).InclusiveBetween(1000, 9999).When(c => c.Postleitzahl is not null)
                .WithMessage("Postleitzahl ist nicht vierstellig.");
            RuleFor(c => c.Ort).NotEmpty().WithMessage("Ort fehlt.");
        });

        // UC-001 BR-001: Ein Wegzug enthält keine Wohnadresse.
        RuleFor(c => c)
            .Must(c => c.Strasse is null && c.Hausnummer is null && c.Postleitzahl is null && c.Ort is null)
            .When(c => c.Mutationsart == nameof(Mutationsart.Wegzug))
            .WithMessage("Ein Wegzug enthält keine Wohnadresse.");

        // UC-001 BR-002: Die AHV-Nummer ist gültig (13 Ziffern, 756, Prüfziffer nach EAN-13).
        RuleFor(c => c.AhvNummer).Must(AhvNummer.IstGueltig).When(c => !string.IsNullOrEmpty(c.AhvNummer))
            .WithMessage("AHV-Nummer ist ungültig.");

        // UC-001 BR-005: Der Stichtag liegt nicht nach dem Tag des Empfangs.
        RuleFor(c => c.Stichtag).Must(s => s <= Heute(zeit)).When(c => c.Stichtag is not null)
            .WithMessage("Stichtag liegt in der Zukunft.");
    }

    internal static DateOnly Heute(TimeProvider zeit) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(zeit.GetUtcNow(), Schweiz).DateTime);

    internal static readonly TimeZoneInfo Schweiz = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zurich");
}
