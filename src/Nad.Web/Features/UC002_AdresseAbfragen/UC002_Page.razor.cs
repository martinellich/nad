using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace Nad.Web.Features.UC002_AdresseAbfragen;

public partial class UC002_Page
{
    [Inject] private UC002_Handler Handler { get; set; } = default!;
    [CascadingParameter] private Task<AuthenticationState> AuthState { get; set; } = default!;

    private IReadOnlyList<UC002_Zweck>? zwecke;
    private long? zweckId;
    private UC002_Suche suche = UC002_Suche.AhvNummer;
    private string? ahvNummer;
    private string? name;
    private string? vorname;
    private DateOnly? geburtsdatum;
    private UC002_Result? ergebnis;
    private IReadOnlyDictionary<string, string> fehler = new Dictionary<string, string>();
    private bool laeuft;

    protected override async Task OnInitializedAsync()
    {
        // Schritte 1 bis 3: Die Seite verlangt die Rolle, der Handler prüft sie erneut und liefert die Zwecke.
        var user = (await AuthState).User;
        zwecke = await Handler.ZweckeAsync(user, CancellationToken.None);
    }

    private void SucheWaehlen(UC002_Suche neu)
    {
        // Schritt 4, A2: Die Wahl der Suche blendet die Felder der anderen aus.
        suche = neu;
        fehler = new Dictionary<string, string>();
    }

    private void AhvNummerSetzen(string? eingabe) => ahvNummer = MitPunkten(eingabe);

    private async Task Abfragen()
    {
        // Schritte 5 bis 9; ein neues Ergebnis ersetzt das bisherige, auch bei ungültiger Eingabe (A3).
        laeuft = true;
        ergebnis = null;
        var user = (await AuthState).User;
        // UC-002 BR-002: Nur die Angaben der gewählten Suche gehen in die Abfrage.
        var query = suche == UC002_Suche.AhvNummer
            ? new UC002_Query(user, zweckId, suche, AhvNummer: ahvNummer)
            : new UC002_Query(user, zweckId, suche, Name: name, Vorname: vorname, Geburtsdatum: geburtsdatum);
        var neu = await Handler.HandleAsync(query, CancellationToken.None);
        fehler = neu.Fehler;
        if (neu.Gueltig) ergebnis = neu;
        laeuft = false;
    }

    /// <summary>Formatiert die Ziffern beim Tippen als 756.XXXX.XXXX.XX.</summary>
    internal static string MitPunkten(string? eingabe)
    {
        var ziffern = new string((eingabe ?? "").Where(char.IsAsciiDigit).Take(13).ToArray());
        int[] punkte = [3, 7, 11];
        var teile = new List<string>();
        var start = 0;
        foreach (var p in punkte.Where(p => p < ziffern.Length))
        {
            teile.Add(ziffern[start..p]);
            start = p;
        }
        teile.Add(ziffern[start..]);
        return string.Join('.', teile);
    }

    private string? Fehler(string feld) => fehler.TryGetValue(feld, out var f) ? f : null;

    private string Ungueltig(string feld) => fehler.ContainsKey(feld) ? "is-invalid" : "";

    private string? AriaUngueltig(string feld) => fehler.ContainsKey(feld) ? "true" : null;

    private static string Beschriftung(UC002_Zweck z)
    {
        // Mockup: «Steuerveranlagung (StHG)»; die Abkürzung steht in der Grundlage in Klammern.
        var auf = z.Grundlage.LastIndexOf('(');
        var abkuerzung = auf >= 0 && z.Grundlage.EndsWith(')') ? z.Grundlage[(auf + 1)..^1] : z.Grundlage;
        return $"{z.Bezeichnung} ({abkuerzung})";
    }

    private static string Datum(DateOnly d) => d.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
}
