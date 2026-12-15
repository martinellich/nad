using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace Nad.Web.Features.UC003_ZugriffsprotokollEinsehen;

public partial class UC003_Page
{
    [Inject] private UC003_Handler Handler { get; set; } = default!;
    [CascadingParameter] private Task<AuthenticationState> AuthState { get; set; } = default!;

    private static readonly TimeZoneInfo Schweiz = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zurich");

    private DateOnly? beginn;
    private DateOnly? ende;
    private long? stelleId;
    private string? ahvNummer;
    private IReadOnlyList<UC003_Stelle> stellen = [];
    private UC003_Result? ergebnis;
    private IReadOnlyDictionary<string, string> fehler = new Dictionary<string, string>();
    private bool laedt;

    protected override async Task OnInitializedAsync()
    {
        // Schritte 1 bis 3: Protokolleinträge von heute und den 29 Tagen davor.
        laedt = true;
        var user = (await AuthState).User;
        stellen = await Handler.StellenAsync(new UC003_Query(user), CancellationToken.None);
        ergebnis = await Handler.HandleAsync(new UC003_Query(user), CancellationToken.None);
        laedt = false;
    }

    private async Task Filtern()
    {
        // Schritte 4 bis 6.
        laedt = true;
        var user = (await AuthState).User;
        var neu = await Handler.HandleAsync(new UC003_Query(user, beginn, ende, stelleId, ahvNummer), CancellationToken.None);
        fehler = neu.Fehler;
        // A3: Bei ungültigen Filtern bleibt die bisherige Anzeige.
        if (neu.Gueltig) ergebnis = neu;
        laedt = false;
    }

    private string? Fehler(string filter) => fehler.TryGetValue(filter, out var f) ? f : null;

    private static string Lokal(DateTimeOffset zeitpunkt) =>
        TimeZoneInfo.ConvertTime(zeitpunkt, Schweiz).ToString("dd.MM.yyyy HH:mm:ss");
}
