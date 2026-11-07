using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Peticiones;
using ApiInvestigacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using ApiInvestigacion.Autorizacion;
using Microsoft.AspNetCore.Authorization;

namespace ApiInvestigacion.Controllers;

[ApiController]
[Route("api/termino_clave")]
[Authorize]
[ExigePermiso("interfaz.terminos-clave")]
public class TerminoClaveController : ControllerBase
{
    private readonly IServicioTerminoClave _servicio;

    public TerminoClaveController(IServicioTerminoClave servicio)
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
            return Ok(new { tabla = "termino_clave", limite, total = lista.Count, datos = lista });
        }
        catch (ArgumentException ex) { return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpGet("{termino}")]
    public async Task<IActionResult> Obtener(string termino)
    {
        try { return Ok(await _servicio.ObtenerAsync(termino)); }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Término clave no encontrado.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] TerminoClaveCrear peticion)
    {
        try
        {
            await _servicio.CrearAsync(new TerminoClave
            {
                Termino = peticion.Termino!,
                TerminoIngles = peticion.TerminoIngles
            });
            return Ok(new { estado = 200, mensaje = "Término clave creado exitosamente." });
        }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPut("{termino}")]
    public async Task<IActionResult> Reemplazar(string termino, [FromBody] TerminoClaveReemplazo peticion)
    {
        try
        {
            var filas = await _servicio.ReemplazarAsync(termino, new TerminoClave
            {
                Termino = termino, TerminoIngles = peticion.TerminoIngles
            });
            return Ok(new { estado = 200, mensaje = "Término clave reemplazado.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Término clave no encontrado.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPatch("{termino}")]
    public async Task<IActionResult> ActualizarParcial(string termino, [FromBody] TerminoClaveActualizar peticion)
    {
        try
        {
            var datos = new Dictionary<string, object>();
            if (peticion.TerminoIngles is not null) datos["TerminoIngles"] = peticion.TerminoIngles;

            var filas = await _servicio.ActualizarParcialAsync(termino, datos);
            return Ok(new { estado = 200, mensaje = "Término clave actualizado.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Término clave no encontrado.", detalle = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpDelete("{termino}")]
    public async Task<IActionResult> Eliminar(string termino)
    {
        try
        {
            var filas = await _servicio.EliminarAsync(termino);
            return Ok(new { estado = 200, mensaje = "Término clave eliminado.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Término clave no encontrado.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }
}