using FrontInvestigacion.Components;
using Microsoft.AspNetCore.Hosting.StaticWebAssets;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// ESTA es la línea que faltaba: habilita los Static Web Assets en modo
// dotnet run. Sin esto, MapStaticAssets no encuentra blazor.web.js y da 500.
// ---------------------------------------------------------------------------
StaticWebAssetsLoader.UseStaticWebAssets(builder.Environment, builder.Configuration);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("Falta ApiBaseUrl en appsettings.json.");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl)
});

builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioAreaConocimiento>();

builder.WebHost.UseUrls("http://0.0.0.0:8071");

var app = builder.Build();

// MapStaticAssets sirve TODO: wwwroot/ (CSS) y _framework/ (blazor.web.js)
app.MapStaticAssets();

app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();