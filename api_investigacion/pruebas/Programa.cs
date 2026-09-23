using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Repositorios;
using ApiInvestigacion.Servicios;

// ============================================================================
// Prueba de capas — Criterio 7 de la spec
//
// Demuestra que el servicio funciona SIN SQL Server, enchufándole
// repositorios falsos en memoria. Si esta prueba exigiera la base,
// las capas no estarían desacopladas.
// ============================================================================

Console.WriteLine("=== PRUEBA DE CAPAS ===");
Console.WriteLine();

// ---------------------------------------------------------------------------
// Repositorio falso: implementa la interfaz pero guarda en una lista en memoria
// ---------------------------------------------------------------------------
var repoFalso = new RepositorioFalsoAreaConocimiento();
var servicio = new ServicioAreaConocimiento(repoFalso);

// 1. Listar vacío
var lista = await servicio.ListarAsync(100);
if (lista.Count != 0) throw new Exception("FALLO: la lista debería estar vacía");
Console.WriteLine("OK: listar vacío");

// 2. Crear
await servicio.CrearAsync(new AreaConocimiento
{
    Id = "9Z01",
    GranArea = "Prueba",
    Area = "Prueba",
    Disciplina = "Prueba"
});
Console.WriteLine("OK: crear");

// 3. Obtener
var entidad = await servicio.ObtenerAsync("9Z01");
if (entidad.GranArea != "Prueba") throw new Exception("FALLO: no se obtuvo la entidad");
Console.WriteLine("OK: obtener");

// 4. Listar con 1 elemento
lista = await servicio.ListarAsync(100);
if (lista.Count != 1) throw new Exception("FALLO: debería haber 1 elemento");
Console.WriteLine("OK: listar con 1 elemento");

// 5. Obtener inexistente → NoEncontradoExcepcion
try
{
    await servicio.ObtenerAsync("NOEXISTE");
    throw new Exception("FALLO: debería haber lanzado NoEncontradoExcepcion");
}
catch (NoEncontradoExcepcion)
{
    Console.WriteLine("OK: 404 cuando no existe");
}

// 6. Límite inválido → ArgumentException
try
{
    await servicio.ListarAsync(0);
    throw new Exception("FALLO: debería haber lanzado ArgumentException");
}
catch (ArgumentException)
{
    Console.WriteLine("OK: 400 con límite <= 0");
}

// 7. PATCH vacío → ArgumentException
try
{
    await servicio.ActualizarParcialAsync("9Z01", new Dictionary<string, object>());
    throw new Exception("FALLO: debería haber lanzado ArgumentException");
}
catch (ArgumentException)
{
    Console.WriteLine("OK: 400 con PATCH vacío");
}

// 8. Eliminar
await servicio.EliminarAsync("9Z01");
Console.WriteLine("OK: eliminar");

// 9. Después de eliminar → NoEncontradoExcepcion (borrado lógico)
try
{
    await servicio.ObtenerAsync("9Z01");
    throw new Exception("FALLO: después de eliminar debería dar 404");
}
catch (NoEncontradoExcepcion)
{
    Console.WriteLine("OK: 404 después de eliminar");
}

Console.WriteLine();
Console.WriteLine("=== CRITERIO 7 OK: el servicio funciona con el repositorio falso, sin SQL Server ===");

// ===========================================================================
// Repositorio falso en memoria
// ===========================================================================
public class RepositorioFalsoAreaConocimiento : IRepositorioAreaConocimiento
{
    private readonly List<AreaConocimiento> _filas = new();

    public Task<List<AreaConocimiento>> ObtenerTodosAsync(int limite)
        => Task.FromResult(_filas.Where(a => a.Activo).Take(limite).ToList());

    public Task<AreaConocimiento?> ObtenerPorIdAsync(string id)
        => Task.FromResult(_filas.FirstOrDefault(a => a.Id == id && a.Activo));

    public Task CrearAsync(AreaConocimiento entidad)
    {
        _filas.Add(entidad);
        return Task.CompletedTask;
    }

    public Task<int> ActualizarAsync(string id, Dictionary<string, object> datos)
    {
        var fila = _filas.FirstOrDefault(a => a.Id == id && a.Activo);
        if (fila is null) return Task.FromResult(0);
        if (datos.ContainsKey("GranArea")) fila.GranArea = datos["GranArea"].ToString()!;
        if (datos.ContainsKey("Area")) fila.Area = datos["Area"].ToString()!;
        if (datos.ContainsKey("Disciplina")) fila.Disciplina = datos["Disciplina"].ToString()!;
        return Task.FromResult(1);
    }

    public Task<int> EliminarAsync(string id)
    {
        var fila = _filas.FirstOrDefault(a => a.Id == id && a.Activo);
        if (fila is null) return Task.FromResult(0);
        fila.Activo = false;
        return Task.FromResult(1);
    }
}