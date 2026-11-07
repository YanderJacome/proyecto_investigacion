using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Peticiones;
using ApiInvestigacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ApiInvestigacion.Autorizacion;

namespace ApiInvestigacion.Controllers;

[ApiController]
[Route("api/area_aplicacion")]
[Authorize]
[ExigePermiso("interfaz.areas-aplicacion")] 
public class AreaAplicacionController : ControllerBase
{
    private readonly IServicioAreaAplicacion _servicio;

    public AreaAplicacionController(IServicioAreaAplicacion servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int limite = 1000)
    {
        try
        {
            var lista = await _servicio.ListarAsync(limite);
            if (lista.Count == 0) return NoContent();
            return Ok(new { tabla = "area_aplicacion", limite, total = lista.Count, datos = lista });
        }
        catch (ArgumentException ex) { return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id)
    {
        try { return Ok(await _servicio.ObtenerAsync(id)); }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Área de aplicación no encontrada.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] AreaAplicacionCrear peticion)
    {
        try
        {
            await _servicio.CrearAsync(new AreaAplicacion
            {
                Id = peticion.Id!.Value,
                Nombre = peticion.Nombre!
            });
            return Ok(new { estado = 200, mensaje = "Área de aplicación creada exitosamente." });
        }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Reemplazar(int id, [FromBody] AreaAplicacionReemplazo peticion)
    {
        try
        {
            var filas = await _servicio.ReemplazarAsync(id, new AreaAplicacion { Id = id, Nombre = peticion.Nombre! });
            return Ok(new { estado = 200, mensaje = "Área de aplicación reemplazada.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Área de aplicación no encontrada.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> ActualizarParcial(int id, [FromBody] AreaAplicacionActualizar peticion)
    {
        try
        {
            var datos = new Dictionary<string, object>();
            if (peticion.Nombre is not null) datos["Nombre"] = peticion.Nombre;

            var filas = await _servicio.ActualizarParcialAsync(id, datos);
            return Ok(new { estado = 200, mensaje = "Área de aplicación actualizada.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Área de aplicación no encontrada.", detalle = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            var filas = await _servicio.EliminarAsync(id);
            return Ok(new { estado = 200, mensaje = "Área de aplicación eliminada.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Área de aplicación no encontrada.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }
}