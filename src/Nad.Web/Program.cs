using FluentValidation;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Nad.Web.Anmeldung;
using Nad.Web.Components;
using Nad.Web.Data;
using Nad.Web.Features.UC001_AdressmutationUebernehmen;
using Nad.Web.Features.UC002_AdresseAbfragen;
using Nad.Web.Features.UC003_ZugriffsprotokollEinsehen;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<NadDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Nad")));
builder.Services.AddSingleton(TimeProvider.System);

// NFR-002: Anmeldung auf allen Masken (Cookie) und Schnittstellen (HTTP Basic), ADR-001.
builder.Services.AddScoped<DemoAnmeldung>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/anmelden";
        o.AccessDeniedPath = "/kein-zugriff";
        o.Cookie.Name = "nad";
        o.Cookie.HttpOnly = true;
        o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        o.Cookie.SameSite = SameSiteMode.Strict;
    })
    .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>(BasicAuthenticationHandler.Schema, null);
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddProblemDetails();

// Use Cases
builder.Services.AddScoped<IValidator<UC001_Command>, UC001_Validator>();
builder.Services.AddScoped<UC001_Handler>();
builder.Services.AddScoped<IValidator<UC002_Query>, UC002_Validator>();
builder.Services.AddScoped<UC002_Handler>();
builder.Services.AddScoped<UC003_Handler>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
// Status-Seiten nur für die Masken; die Schnittstelle antwortet mit ihrem Statuscode (401, 403, 422).
app.UseWhen(c => !c.Request.Path.StartsWithSegments("/api"),
    b => b.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true));
app.UseHttpsRedirection();
// Ausdrücklich nach den Status-Seiten: sonst wählt die erneute Ausführung den Endpunkt /not-found nicht aus.
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapAnmeldung();
app.MapUC001();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

if (app.Configuration.GetValue<bool>("Datenbank:BeimStartMigrieren"))
{
    await using var scope = app.Services.CreateAsyncScope();
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<NadDbContext>>();
    await using var db = await factory.CreateDbContextAsync();
    await db.Database.MigrateAsync();
    if (app.Configuration.GetValue<bool>("Demo:DatenEinspielen"))
        await DemoDaten.EinspielenAsync(db, TimeProvider.System);
}

app.Run();

public partial class Program;
