using Nad.Web.Domain;

namespace Nad.Web.Data;

/// <summary>
/// Stammdaten des NAD-Mini (Annahmen aus OQ-005 und OQ-009): Gemeinden aus dem Gemeindeverzeichnis des BFS,
/// berechtigte Stellen mit ihren Zwecken und synthetische Demo-Benutzer (C-007).
/// </summary>
public static class Stammdaten
{
    public static readonly Gemeinde[] Gemeinden =
    [
        new() { BfsNummer = 351, Name = "Bern", Kanton = "BE" },
        new() { BfsNummer = 355, Name = "Köniz", Kanton = "BE" },
        new() { BfsNummer = 371, Name = "Biel/Bienne", Kanton = "BE" },
        new() { BfsNummer = 942, Name = "Thun", Kanton = "BE" },
        new() { BfsNummer = 261, Name = "Zürich", Kanton = "ZH" },
        new() { BfsNummer = 2701, Name = "Basel", Kanton = "BS" },
        new() { BfsNummer = 5586, Name = "Lausanne", Kanton = "VD" },
        new() { BfsNummer = 6621, Name = "Genève", Kanton = "GE" },
    ];

    public static readonly BerechtigteStelle[] Stellen =
    [
        new() { Id = 1, Name = "Steueramt Kanton Bern", Ebene = Ebene.Kanton },
        new() { Id = 2, Name = "Zentrale Ausgleichsstelle", Ebene = Ebene.Bund },
        new() { Id = 3, Name = "Betreibungsamt Bern-Mittelland", Ebene = Ebene.Kanton },
    ];

    public static readonly Zweck[] Zwecke =
    [
        new() { Id = 1, Bezeichnung = "Steuerveranlagung", Grundlage = "Steuerharmonisierungsgesetz (StHG)" },
        new() { Id = 2, Bezeichnung = "Zustellung Versicherungsentscheid", Grundlage = "AHV-Gesetz (AHVG)" },
        new() { Id = 3, Bezeichnung = "Zustellung Betreibungsurkunde", Grundlage = "Schuldbetreibungs- und Konkursgesetz (SchKG)" },
        new() { Id = 4, Bezeichnung = "Bezug Quellensteuer", Grundlage = "Steuerharmonisierungsgesetz (StHG)" },
    ];

    public static readonly object[] StelleZweck =
    [
        new { berechtigte_stelle_id = 1L, zweck_id = 1L },
        new { berechtigte_stelle_id = 1L, zweck_id = 4L },
        new { berechtigte_stelle_id = 2L, zweck_id = 2L },
        new { berechtigte_stelle_id = 3L, zweck_id = 3L },
    ];

    public static readonly Benutzer[] Benutzer =
    [
        new() { Id = 1, Benutzername = "register-bern", Name = "Einwohnerregister Bern", Rolle = Rolle.Einwohnerregister, BfsNummer = 351 },
        new() { Id = 2, Benutzername = "register-thun", Name = "Einwohnerregister Thun", Rolle = Rolle.Einwohnerregister, BfsNummer = 942 },
        new() { Id = 3, Benutzername = "s.keller", Name = "Sandra Keller", Rolle = Rolle.Sachbearbeitende, BerechtigteStelleId = 1 },
        new() { Id = 4, Benutzername = "m.roth", Name = "Marco Roth", Rolle = Rolle.Sachbearbeitende, BerechtigteStelleId = 2 },
        new() { Id = 5, Benutzername = "d.weber", Name = "Daniel Weber", Rolle = Rolle.Datenschutzverantwortliche },
    ];
}
