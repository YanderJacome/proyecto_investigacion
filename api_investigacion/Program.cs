// ============================================================================
// Program.cs — Punto de entrada de la API de Investigación
//
// Fase 1: el proyecto arranca y responde el diagnóstico GET /.
// En la Fase 6 este archivo crece con el ensamblador (DI) y los controladores.
// ============================================================================

var builder = WebApplication.CreateBuilder(args);

// La API escucha en el puerto 8070 (tanto en local como dentro de Docker).
// 0.0.0.0 permite que sea accesible desde fuera del contenedor.
builder.WebHost.UseUrls("http://0.0.0.0:8070");

// Registramos el soporte para controladores con atributos ([ApiController], [HttpGet]...).
// En la Fase 6 se agregan los 6 controladores reales.
builder.Services.AddControllers();

// Registramos los servicios que necesita Swagger para generar la documentación.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Construimos la aplicación con todo lo registrado arriba.
var app = builder.Build();

// Habilitamos Swagger en /swagger: la documentación interactiva de la API.
app.UseSwagger();
app.UseSwaggerUI();

// Mapeamos los controladores (todavía no hay ninguno, pero queda listo).
app.MapControllers();

// Endpoint de diagnóstico: GET / responde siempre aunque la base esté caída.
// Es la primera comprobación del smoke test de 7_quickstart.md.
app.MapGet("/", () => new
{
    mensaje = "API Investigación — catálogos del módulo",
    version = "v1",
    contratos = "/swagger"
});

// Arrancamos la API.
app.Run();