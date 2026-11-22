using FrontInvestigacion.Components;
using Microsoft.AspNetCore.Hosting.StaticWebAssets;

var builder = WebApplication.CreateBuilder(args);

// Habilitar Static Web Assets
StaticWebAssetsLoader.UseStaticWebAssets(builder.Environment, builder.Configuration);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 1. CORREGIDO: El nombre es ApiBaseUrl
var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("Falta ApiBaseUrl en la configuración.");

builder.Services.AddScoped(sp => new HttpClient
{
    // 2. CORREGIDO: Asegurar que la URL termine en '/' para HttpClient
    BaseAddress = new Uri(apiBaseUrl.EndsWith("/") ? apiBaseUrl : apiBaseUrl + "/")
});

// Servicios de la V1
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioAreaConocimiento>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioObjetivoDesarrollo>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioAreaAplicacion>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioTerminoClave>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioUniversidad>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioLineaInvestigacion>();

// Servicios de la V2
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

// V3 CONTROL DE ACCESOS
builder.Services.AddScoped<FrontInvestigacion.Servicios.EstadoSesion>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioSesion>();
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioUsuario>();

// V4 Aplicativo
builder.Services.AddScoped<FrontInvestigacion.Servicios.ServicioConsultas>();

// 3. CORREGIDO: ELIMINADO builder.WebHost.UseUrls(...)
// En MonsterASP.NET, IIS asigna el puerto dinámicamente. Forzar el 8071 rompe el sitio.
// Si necesitas mantener el 8071 para Docker, usa esto:
if (builder.Environment.IsDevelopment())
{
    builder.WebHost.UseUrls("http://0.0.0.0:8071");
}

var app = builder.Build();

app.MapStaticAssets();
app.UseAntiforgery();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();