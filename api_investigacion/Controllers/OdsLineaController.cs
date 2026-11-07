using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Peticiones;
using ApiInvestigacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using ApiInvestigacion.Autorizacion;
using Microsoft.AspNetCore.Authorization;

namespace ApiInvestigacion.Controllers;

[ApiController]
[Route("api/ods_linea")]
[Authorize]
[ExigePermiso("interfaz.ods-linea")]
public class OdsLineaController : ControllerBase
{
    private readonly IServicioOdsLinea _servicio;
    public OdsLineaController(IServicioOdsLinea servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int limite = 1000)
    {
        try
        {
            var lista = await _servicio.ListarAsync(limite);
            if (lista.Count == 0) return NoContent();
            return Ok(new { tabla = "ods_linea", limite, total = lista.Count, datos = lista });
        }
        catch (ArgumentException ex) { return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpGet("linea/{id:int}")]
    public async Task<IActionResult> ListarPorLinea(int id)
    {
        try
        {
            var lista = await _servicio.ListarPorLineaAsync(id);
            if (lista.Count == 0) return NoContent();
            return Ok(new { tabla = "ods_linea", total = lista.Count, datos = lista });
        }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpGet("ods/{id:int}")]
    public async Task<IActionResult> ListarPorOds(int id)
    {
        try
        {
            var lista = await _servicio.ListarPorOdsAsync(id);
            if (lista.Count == 0) return NoContent();
            return Ok(new { tabla = "ods_linea", total = lista.Count, datos = lista });
        }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] OdsLineaCrear peticion)
    {
        try
        {
            await _servicio.CrearAsync(new OdsLinea
            {
                LineaInvestigacion = peticion.LineaInvestigacion!.Value,
                Ods = peticion.Ods!.Value
            });
            return Ok(new { estado = 200, mensaje = "Pareja agregada exitosamente." });
        }
        catch (ConflictoExcepcion ex) { return Conflict(new { estado = 409, mensaje = "Conflicto con el estado de la base de datos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpDelete("{lineaId:int}/{odsId:int}")]
    public async Task<IActionResult> Eliminar(int lineaId, int odsId)
    {
        try
        {
            var filas = await _servicio.EliminarAsync(lineaId, odsId);
            return Ok(new { estado = 200, mensaje = "Pareja retirada.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Pareja no encontrada.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }
}