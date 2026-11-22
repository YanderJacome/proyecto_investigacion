using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ApiInvestigacion.Repositorios;
using ApiInvestigacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using ApiInvestigacion.Modelos;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. CORREGIDO: El puerto fijo solo se usa en Docker/Local (Desarrollo)
if (builder.Environment.IsDevelopment())
{
    builder.WebHost.UseUrls("http://0.0.0.0:8070");
}

// ---------------------------------------------------------------------------
// Cadena de conexión
// ---------------------------------------------------------------------------
var cadenaConexion = builder.Configuration.GetConnectionString("SqlServer")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'SqlServer'.");

// ---------------------------------------------------------------------------
// CONFIGURACIÓN DEL JWT (Fase 2)
// ---------------------------------------------------------------------------
var jwtConfig = builder.Configuration.GetSection("Jwt").Get<ConfiguracionJwt>();
if (jwtConfig == null || string.IsNullOrEmpty(jwtConfig.Key) || jwtConfig.Key.Length < 32)
    throw new InvalidOperationException("La clave Jwt:Key falta o tiene menos de 32 caracteres.");

builder.Services.AddSingleton(jwtConfig);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtConfig.Issuer,
            ValidAudience = jwtConfig.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig.Key)),
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = 401;
                context.Response.ContentType = "application/json";
                var result = System.Text.Json.JsonSerializer.Serialize(new { estado = 401, mensaje = "No hay una sesion valida. Inicie sesion." });
                return context.Response.WriteAsync(result);
            }
        };
    });

// ---------------------------------------------------------------------------
// EL ENSAMBLADOR: Repositorios y Servicios
// ---------------------------------------------------------------------------

// Repositorios de la v1 (6)
builder.Services.AddScoped<IRepositorioAreaConocimiento>(_ => new RepositorioAreaConocimientoSqlServer(cadenaConexion));
builder.Services.AddScoped<IRepositorioObjetivoDesarrollo>(_ => new RepositorioObjetivoDesarrolloSqlServer(cadenaConexion));
builder.Services.AddScoped<IRepositorioAreaAplicacion>(_ => new RepositorioAreaAplicacionSqlServer(cadenaConexion));
builder.Services.AddScoped<IRepositorioTerminoClave>(_ => new RepositorioTerminoClaveSqlServer(cadenaConexion));
builder.Services.AddScoped<IRepositorioUniversidad>(_ => new RepositorioUniversidadSqlServer(cadenaConexion));
builder.Services.AddScoped<IRepositorioLineaInvestigacion>(_ => new RepositorioLineaInvestigacionSqlServer(cadenaConexion));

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

// ── FASE 3: SESIÓN ──
builder.Services.AddScoped<IRepositorioSesion>(_ => new RepositorioSesionSqlServer(cadenaConexion));
builder.Services.AddScoped<IServicioSesion, ServicioSesion>();
builder.Services.AddScoped<IRepositorioAcceso>(_ => new RepositorioAccesoSqlServer(cadenaConexion));
builder.Services.AddScoped<IRepositorioUsuario>(_ => new RepositorioUsuarioSqlServer(cadenaConexion));

// Fase 4 V4: Consultas
builder.Services.AddScoped<IRepositorioConsultas>(_ => new RepositorioConsultasSqlServer(cadenaConexion));
builder.Services.AddScoped<IServicioConsultas, ServicioConsultas>();

// Controladores y Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// 2. CORREGIDO: Swagger solo se configura en Desarrollo
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddSwaggerGen(options =>
    {
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Ingrese el token JWT. Ejemplo: eyJhbGciOiJIUzI1NiIs..."
        });

        options.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                new List<string>()
            }
        });
    });
}

// ---------------------------------------------------------------------------
// El 422 personalizado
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

// 3. CORREGIDO: Middleware de Swagger solo en Desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware de autenticación y autorización
app.UseAuthentication(); // Primero: ¿Quién es?
app.UseAuthorization();  // Segundo: ¿Puede?

app.MapControllers();

// 4. CORREGIDO: El endpoint raíz ya no menciona Swagger si está en Producción
app.MapGet("/", () => new
{
    mensaje = "API Investigación — catálogos del módulo",
    version = "v2",
    contratos = app.Environment.IsDevelopment() ? "/swagger" : "No disponibles en producción"
});

app.Run();