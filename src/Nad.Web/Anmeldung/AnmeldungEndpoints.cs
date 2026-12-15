using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Antiforgery;

namespace Nad.Web.Anmeldung;

public static class AnmeldungEndpoints
{
    public static void MapAnmeldung(this WebApplication app)
    {
        app.MapPost("/konto/anmelden", async (HttpContext http, DemoAnmeldung anmeldung, IAntiforgery antiforgery, CancellationToken ct) =>
        {
            await antiforgery.ValidateRequestAsync(http);
            var form = await http.Request.ReadFormAsync(ct);
            var benutzer = await anmeldung.PruefenAsync(form["benutzername"], form["passwort"], ct);
            var zurueck = form["returnUrl"].ToString();
            if (string.IsNullOrEmpty(zurueck) || !zurueck.StartsWith('/') || zurueck.StartsWith("//")) zurueck = "/";
            if (benutzer is null)
                return Results.Redirect($"/anmelden?fehler=1&returnUrl={Uri.EscapeDataString(zurueck)}");
            await http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                NadClaims.Principal(benutzer, CookieAuthenticationDefaults.AuthenticationScheme));
            return Results.LocalRedirect(zurueck);
        });

        app.MapPost("/konto/abmelden", async (HttpContext http, IAntiforgery antiforgery) =>
        {
            await antiforgery.ValidateRequestAsync(http);
            await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.LocalRedirect("/anmelden");
        });
    }
}
