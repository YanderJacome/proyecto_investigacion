using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Peticiones;
using ApiInvestigacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using ApiInvestigacion.Autorizacion;
using Microsoft.AspNetCore.Authorization;

namespace ApiInvestigacion.Controllers;

[ApiController]
[Route("api/semillero_linea")]
[Authorize]
[ExigePermiso("interfaz.semillero-linea")]
public class SemilleroLineaController : ControllerBase
{
    private readonly IServicioSemilleroLinea _servicio;
    public SemilleroLineaController(IServicioSemilleroLinea servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int limite = 1000)
    {
        try
        {
            var lista = await _servicio.ListarAsync(limite);
            if (lista.Count == 0) return NoContent();
            return Ok(new { tabla = "semillero_linea", limite, total = lista.Count, datos = lista });
        }
        catch (ArgumentException ex) { return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpGet("semillero/{id:int}")]
    public async Task<IActionResult> ListarPorSemillero(int id)
    {
        try
        {
            var lista = await _servicio.ListarPorSemilleroAsync(id);
            if (lista.Count == 0) return NoContent();
            return Ok(new { tabla = "semillero_linea", total = lista.Count, datos = lista });
        }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpGet("linea/{id:int}")]
    public async Task<IActionResult> ListarPorLinea(int id)
    {
        try
        {
            var lista = await _servicio.ListarPorLineaAsync(id);
            if (lista.Count == 0) return NoContent();
            return Ok(new { tabla = "semillero_linea", total = lista.Count, datos = lista });
        }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] SemilleroLineaCrear peticion)
    {
        try
        {
            await _servicio.CrearAsync(new SemilleroLinea
            {
                Semillero = peticion.Semillero!.Value,
                LineaInvestigacion = peticion.LineaInvestigacion!.Value
            });
            return Ok(new { estado = 200, mensaje = "Pareja agregada exitosamente." });
        }
        catch (ConflictoExcepcion ex) { return Conflict(new { estado = 409, mensaje = "Conflicto con el estado de la base de datos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpDelete("{semilleroId:int}/{lineaId:int}")]
    public async Task<IActionResult> Eliminar(int semilleroId, int lineaId)
    {
        try
        {
            var filas = await _servicio.EliminarAsync(semilleroId, lineaId);
            return Ok(new { estado = 200, mensaje = "Pareja retirada.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Pareja no encontrada.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }
}