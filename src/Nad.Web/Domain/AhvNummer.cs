namespace Nad.Web.Domain;

/// <summary>AHV-Nummer nach UC-001 BR-002; von UC-001, UC-002 und UC-003 verwendet.</summary>
public static class AhvNummer
{
    /// <summary>
    /// Liefert die AHV-Nummer im Format 756.XXXX.XXXX.XX, oder null, wenn sie ungültig ist.
    /// </summary>
    public static string? Normalisieren(string? eingabe)
    {
        if (string.IsNullOrWhiteSpace(eingabe)) return null;
        var ziffern = eingabe.Trim().Replace(".", "");
        // UC-001 BR-002: 13 Ziffern, mit oder ohne Punkte, beginnt mit 756, gültige Prüfziffer nach EAN-13.
        if (ziffern.Length != 13 || !ziffern.All(char.IsAsciiDigit) || !ziffern.StartsWith("756"))
            return null;
        if (Pruefziffer(ziffern[..12]) != ziffern[12] - '0') return null;
        return $"{ziffern[..3]}.{ziffern[3..7]}.{ziffern[7..11]}.{ziffern[11..]}";
    }

    public static bool IstGueltig(string? eingabe) => Normalisieren(eingabe) is not null;

    /// <summary>Prüfziffer nach EAN-13 für die ersten zwölf Ziffern.</summary>
    public static int Pruefziffer(string zwoelfZiffern)
    {
        var summe = 0;
        for (var i = 0; i < 12; i++)
            summe += (zwoelfZiffern[i] - '0') * (i % 2 == 0 ? 1 : 3);
        return (10 - summe % 10) % 10;
    }
}
