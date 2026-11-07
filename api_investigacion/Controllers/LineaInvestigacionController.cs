using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Peticiones;
using ApiInvestigacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using ApiInvestigacion.Autorizacion;
using Microsoft.AspNetCore.Authorization;

namespace ApiInvestigacion.Controllers;

[ApiController]
[Route("api/linea_investigacion")]
[Authorize]
[ExigePermiso("interfaz.lineas-investigacion")] 
public class LineaInvestigacionController : ControllerBase
{
    private readonly IServicioLineaInvestigacion _servicio;

    public LineaInvestigacionController(IServicioLineaInvestigacion servicio)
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
            return Ok(new { tabla = "linea_investigacion", limite, total = lista.Count, datos = lista });
        }
        catch (ArgumentException ex) { return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id)
    {
        try { return Ok(await _servicio.ObtenerAsync(id)); }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Línea de investigación no encontrada.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] LineaInvestigacionCrear peticion)
    {
        try
        {
            // El id es IDENTITY: la base lo genera, no viene en el cuerpo
            var entidad = new LineaInvestigacion
            {
                Nombre = peticion.Nombre!,
                Descripcion = peticion.Descripcion!
            };
            var idGenerado = await _servicio.CrearAsync(entidad);
            return Ok(new { estado = 200, mensaje = "Línea de investigación creada exitosamente.", id = idGenerado });
        }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Reemplazar(int id, [FromBody] LineaInvestigacionReemplazo peticion)
    {
        try
        {
            var filas = await _servicio.ReemplazarAsync(id, new LineaInvestigacion
            {
                Id = id, Nombre = peticion.Nombre!, Descripcion = peticion.Descripcion!
            });
            return Ok(new { estado = 200, mensaje = "Línea de investigación reemplazada.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Línea de investigación no encontrada.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> ActualizarParcial(int id, [FromBody] LineaInvestigacionActualizar peticion)
    {
        try
        {
            var datos = new Dictionary<string, object>();
            if (peticion.Nombre is not null) datos["Nombre"] = peticion.Nombre;
            if (peticion.Descripcion is not null) datos["Descripcion"] = peticion.Descripcion;

            var filas = await _servicio.ActualizarParcialAsync(id, datos);
            return Ok(new { estado = 200, mensaje = "Línea de investigación actualizada.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Línea de investigación no encontrada.", detalle = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            var filas = await _servicio.EliminarAsync(id);
            return Ok(new { estado = 200, mensaje = "Línea de investigación eliminada.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Línea de investigación no encontrada.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }
}