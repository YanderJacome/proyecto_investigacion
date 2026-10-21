using ApiInvestigacion.Repositorios;
using ApiInvestigacion.Servicios;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://0.0.0.0:8070");

// ---------------------------------------------------------------------------
// La cadena de conexión viene de appsettings.json (o de la variable de
// entorno ConnectionStrings__SqlServer cuando corre dentro de Docker).
// ---------------------------------------------------------------------------
var cadenaConexion = builder.Configuration.GetConnectionString("SqlServer")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'SqlServer'.");

// ---------------------------------------------------------------------------
// EL ENSAMBLADOR: el único lugar donde una clase concreta aparece junto a su
// interfaz. Todo lo demás recibe interfaces por constructor.
// ---------------------------------------------------------------------------

// Repositorios de la v1 (6)
builder.Services.AddScoped<IRepositorioAreaConocimiento>(
    _ => new RepositorioAreaConocimientoSqlServer(cadenaConexion));
builder.Services.AddScoped<IRepositorioObjetivoDesarrollo>(
    _ => new RepositorioObjetivoDesarrolloSqlServer(cadenaConexion));
builder.Services.AddScoped<IRepositorioAreaAplicacion>(
    _ => new RepositorioAreaAplicacionSqlServer(cadenaConexion));
builder.Services.AddScoped<IRepositorioTerminoClave>(
    _ => new RepositorioTerminoClaveSqlServer(cadenaConexion));
builder.Services.AddScoped<IRepositorioUniversidad>(
    _ => new RepositorioUniversidadSqlServer(cadenaConexion));
builder.Services.AddScoped<IRepositorioLineaInvestigacion>(
    _ => new RepositorioLineaInvestigacionSqlServer(cadenaConexion));

// Repositorios (v2)
builder.Services.AddScoped<IRepositorioDocente>(_ => new RepositorioDocenteSqlServer(cadenaConexion));
builder.Services.AddScoped<IRepositorioGrupo>(_ => new RepositorioGrupoSqlServer(cadenaConexion));
builder.Services.AddScoped<IRepositorioSemillero>(_ => new RepositorioSemilleroSqlServer(cadenaConexion));

// Servicios de la v1 (6)
builder.Services.AddScoped<IServicioAreaConocimiento, ServicioAreaConocimiento>();
builder.Services.AddScoped<IServicioObjetivoDesarrollo, ServicioObjetivoDesarrollo>();
builder.Services.AddScoped<IServicioAreaAplicacion, ServicioAreaAplicacion>();
builder.Services.AddScoped<IServicioTerminoClave, ServicioTerminoClave>();
builder.Services.AddScoped<IServicioUniversidad, ServicioUniversidad>();
builder.Services.AddScoped<IServicioLineaInvestigacion, ServicioLineaInvestigacion>();

// Servicios (v2)
builder.Services.AddScoped<IServicioDocente, ServicioDocente>();
builder.Services.AddScoped<IServicioGrupo, ServicioGrupo>();
builder.Services.AddScoped<IServicioSemillero, ServicioSemillero>();

// ── FASE 5: TABLAS PUENTE ──
builder.Services.AddScoped<IRepositorioParticipaGrupo>(_ => new RepositorioParticipaGrupoSqlServer(cadenaConexion));
builder.Services.AddScoped<IServicioParticipaGrupo, ServicioParticipaGrupo>();
builder.Services.AddScoped<IRepositorioParticipaSemillero>(_ => new RepositorioParticipaSemilleroSqlServer(cadenaConexion));
builder.Services.AddScoped<IServicioParticipaSemillero, ServicioParticipaSemillero>();
builder.Services.AddScoped<IRepositorioGrupoLinea>(_ => new RepositorioGrupoLineaSqlServer(cadenaConexion));
builder.Services.AddScoped<IServicioGrupoLinea, ServicioGrupoLinea>();
builder.Services.AddScoped<IRepositorioSemilleroLinea>(_ => new RepositorioSemilleroLineaSqlServer(cadenaConexion));
builder.Services.AddScoped<IServicioSemilleroLinea, ServicioSemilleroLinea>();
builder.Services.AddScoped<IRepositorioAcLinea>(_ => new RepositorioAcLineaSqlServer(cadenaConexion));
builder.Services.AddScoped<IServicioAcLinea, ServicioAcLinea>();
builder.Services.AddScoped<IRepositorioOdsLinea>(_ => new RepositorioOdsLineaSqlServer(cadenaConexion));
builder.Services.AddScoped<IServicioOdsLinea, ServicioOdsLinea>();
builder.Services.AddScoped<IRepositorioAaLinea>(_ => new RepositorioAaLineaSqlServer(cadenaConexion));
builder.Services.AddScoped<IServicioAaLinea, ServicioAaLinea>();

// Controladores y Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ---------------------------------------------------------------------------
// El 422 no sale solo: ASP.NET responde 400 con otro formato por defecto.
// Aquí lo reemplazamos para cumplir el contrato al pie de la letra.
// ---------------------------------------------------------------------------
builder.Services.Configure<ApiBehaviorOptions>(opciones =>
{
    opciones.InvalidModelStateResponseFactory = contexto =>
    {
        var errores = contexto.ModelState
            .Where(e => e.Value?.Errors.Count > 0)
            .SelectMany(e => e.Value!.Errors.Select(x => x.ErrorMessage))
            .ToList();

        return new ObjectResult(new
        {
            estado = 422,
            mensaje = "Datos inválidos.",
            errores
        })
        { StatusCode = 422 };
    };
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

// Diagnóstico: la versión ahora es "v2"
app.MapGet("/", () => new
{
    mensaje = "API Investigación — catálogos del módulo",
    version = "v2",
    contratos = "/swagger"
});

app.Run();