using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Peticiones;
using ApiInvestigacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using ApiInvestigacion.Autorizacion;
using Microsoft.AspNetCore.Authorization;

namespace ApiInvestigacion.Controllers;

[ApiController]
[Route("api/semillero")]
[Authorize]
[ExigePermiso("interfaz.semilleros")]
public class SemilleroController : ControllerBase
{
    private readonly IServicioSemillero _servicio;
    public SemilleroController(IServicioSemillero servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int limite = 1000)
    {
        try
        {
            var lista = await _servicio.ListarAsync(limite);
            if (lista.Count == 0) return NoContent();
            return Ok(new { tabla = "semillero", limite, total = lista.Count, datos = lista });
        }
        catch (ArgumentException ex) { return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id)
    {
        try { return Ok(await _servicio.ObtenerAsync(id)); }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Semillero no encontrado.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] SemilleroCrear peticion)
    {
        try
        {
            var entidad = new Semillero
            {
                Id = peticion.Id!.Value,
                Nombre = peticion.Nombre!,
                FechaFundacion = peticion.FechaFundacion!.Value,
                GrupoInvestigacion = peticion.GrupoInvestigacion!.Value
            };
            await _servicio.CrearAsync(entidad);
            return Ok(new { estado = 200, mensaje = "Semillero creado exitosamente." });
        }
        catch (ConflictoExcepcion ex) { return Conflict(new { estado = 409, mensaje = "Conflicto con el estado de la base de datos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Reemplazar(int id, [FromBody] SemilleroReemplazo peticion)
    {
        try
        {
            var entidad = new Semillero
            {
                Id = id, Nombre = peticion.Nombre!, FechaFundacion = peticion.FechaFundacion!.Value, GrupoInvestigacion = peticion.GrupoInvestigacion!.Value
            };
            var filas = await _servicio.ReemplazarAsync(id, entidad);
            return Ok(new { estado = 200, mensaje = "Semillero reemplazado.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Semillero no encontrado.", detalle = ex.Message }); }
        catch (ConflictoExcepcion ex) { return Conflict(new { estado = 409, mensaje = "Conflicto con el estado de la base de datos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> ActualizarParcial(int id, [FromBody] SemilleroActualizar peticion)
    {
        try
        {
            var datos = new Dictionary<string, object>();
            if (peticion.Nombre is not null) datos["Nombre"] = peticion.Nombre;
            if (peticion.FechaFundacion is not null) datos["FechaFundacion"] = peticion.FechaFundacion.Value;
            if (peticion.GrupoInvestigacion is not null) datos["GrupoInvestigacion"] = peticion.GrupoInvestigacion.Value;

            var filas = await _servicio.ActualizarParcialAsync(id, datos);
            return Ok(new { estado = 200, mensaje = "Semillero actualizado.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Semillero no encontrado.", detalle = ex.Message }); }
        catch (ConflictoExcepcion ex) { return Conflict(new { estado = 409, mensaje = "Conflicto con el estado de la base de datos.", detalle = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            var filas = await _servicio.EliminarAsync(id);
            return Ok(new { estado = 200, mensaje = "Semillero eliminado.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Semillero no encontrado.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }
}