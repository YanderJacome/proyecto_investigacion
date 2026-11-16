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

// La URL de la API viene de appsettings.json (local) o de la variable
// de entorno ApiBaseUrl (Docker). Así el mismo código sirve en los dos entornos.
var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("Falta ApiBaseUrl en appsettings.json.");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl)
});
//Servicios de la V1
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioAreaConocimiento>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioObjetivoDesarrollo>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioAreaAplicacion>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioTerminoClave>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioUniversidad>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioLineaInvestigacion>();
//Servicios de la V2
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioDocente>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioGrupo>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioSemillero>();
// Fase 7: Tablas Puente
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioParticipaGrupo>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioGrupoLinea>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioParticipaSemillero>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioSemilleroLinea>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioAcLinea>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioOdsLinea>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioAaLinea>();
//V3 CONTROL DE ACCESOS
// ── FASE 7: Sesión ──
builder.Services.AddScoped<FrontInvestigacion.Servicios.EstadoSesion>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioSesion>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioUsuario>();
//V4 Aplicativo
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioConsultas>();

builder.WebHost.UseUrls("http://0.0.0.0:8071");

var app = builder.Build();

// MapStaticAssets sirve TODO: wwwroot/ (CSS) y _framework/ (blazor.web.js)
app.MapStaticAssets();

app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();