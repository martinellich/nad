using FluentValidation;

namespace Nad.Web.Features.UC002_AdresseAbfragen;

/// <summary>UC-002 Schritt 6, A3: prüft den Zweck und die Identifikationsmerkmale der gewählten Suche.</summary>
public sealed class UC002_Validator : AbstractValidator<UC002_Query>
{
    public const string FeldZweck = "Zweck";
    public const string FeldAhvNummer = "AhvNummer";
    public const string FeldName = "Name";
    public const string FeldVorname = "Vorname";
    public const string FeldGeburtsdatum = "Geburtsdatum";

    /// <summary>Länge von Name und Vorname im Entity Model.</summary>
    public const int MaxLaengeName = 100;

    public UC002_Validator()
    {
        // UC-002 BR-001: Ohne Zweck findet keine Abfrage statt.
        RuleFor(q => q.ZweckId).NotNull().OverridePropertyName(FeldZweck).WithMessage("Zweck fehlt.");

        // UC-002 BR-002: Es zählen nur die Angaben der gewählten Suche; die AHV-Nummer muss gültig sein (UC-001 BR-002).
        When(q => q.Suche == UC002_Suche.AhvNummer, () =>
        {
            RuleFor(q => q.AhvNummer).NotEmpty().OverridePropertyName(FeldAhvNummer).WithMessage("AHV-Nummer fehlt.");
            RuleFor(q => q.AhvNummer).Must(Domain.AhvNummer.IstGueltig).When(q => !string.IsNullOrWhiteSpace(q.AhvNummer))
                .OverridePropertyName(FeldAhvNummer).WithMessage("AHV-Nummer ist ungültig.");
        });

        // UC-002 BR-002: Name, Vorname und Geburtsdatum nur zusammen.
        When(q => q.Suche == UC002_Suche.NameVornameGeburtsdatum, () =>
        {
            RuleFor(q => q.Name).NotEmpty().OverridePropertyName(FeldName).WithMessage("Name fehlt.");
            RuleFor(q => q.Name).MaximumLength(MaxLaengeName).OverridePropertyName(FeldName)
                .WithMessage($"Name ist länger als {MaxLaengeName} Zeichen.");
            RuleFor(q => q.Vorname).NotEmpty().OverridePropertyName(FeldVorname).WithMessage("Vorname fehlt.");
            RuleFor(q => q.Vorname).MaximumLength(MaxLaengeName).OverridePropertyName(FeldVorname)
                .WithMessage($"Vorname ist länger als {MaxLaengeName} Zeichen.");
            RuleFor(q => q.Geburtsdatum).NotNull().OverridePropertyName(FeldGeburtsdatum).WithMessage("Geburtsdatum fehlt.");
        });
    }
}
