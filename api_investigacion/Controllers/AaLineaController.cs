using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Peticiones;
using ApiInvestigacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ApiInvestigacion.Autorizacion;

namespace ApiInvestigacion.Controllers;

[ApiController]
[Route("api/aa_linea")]
[Authorize]
[ExigePermiso("interfaz.aa-linea")]
public class AaLineaController : ControllerBase
{
    private readonly IServicioAaLinea _servicio;
    public AaLineaController(IServicioAaLinea servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int limite = 1000)
    {
        try
        {
            var lista = await _servicio.ListarAsync(limite);
            if (lista.Count == 0) return NoContent();
            return Ok(new { tabla = "aa_linea", limite, total = lista.Count, datos = lista });
        }
        catch (ArgumentException ex) { return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpGet("area/{id:int}")]
    public async Task<IActionResult> ListarPorArea(int id)
    {
        try
        {
            var lista = await _servicio.ListarPorAreaAsync(id);
            if (lista.Count == 0) return NoContent();
            return Ok(new { tabla = "aa_linea", total = lista.Count, datos = lista });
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
            return Ok(new { tabla = "aa_linea", total = lista.Count, datos = lista });
        }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] AaLineaCrear peticion)
    {
        try
        {
            await _servicio.CrearAsync(new AaLinea
            {
                AreaAplicacion = peticion.AreaAplicacion!.Value,
                LineaInvestigacion = peticion.LineaInvestigacion!.Value
            });
            return Ok(new { estado = 200, mensaje = "Pareja agregada exitosamente." });
        }
        catch (ConflictoExcepcion ex) { return Conflict(new { estado = 409, mensaje = "Conflicto con el estado de la base de datos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpDelete("{areaId:int}/{lineaId:int}")]
    public async Task<IActionResult> Eliminar(int areaId, int lineaId)
    {
        try
        {
            var filas = await _servicio.EliminarAsync(areaId, lineaId);
            return Ok(new { estado = 200, mensaje = "Pareja retirada.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Pareja no encontrada.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }
}