using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Peticiones;
using ApiInvestigacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using ApiInvestigacion.Autorizacion;
using Microsoft.AspNetCore.Authorization;

namespace ApiInvestigacion.Controllers;

[ApiController]
[Route("api/area_conocimiento")]
[Authorize]
[ExigePermiso("interfaz.areas-conocimiento")] 
public class AreaConocimientoController : ControllerBase
{
    private readonly IServicioAreaConocimiento _servicio;

    public AreaConocimientoController(IServicioAreaConocimiento servicio)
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
            return Ok(new { tabla = "area_conocimiento", limite, total = lista.Count, datos = lista });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Obtener(string id)
    {
        try
        {
            var entidad = await _servicio.ObtenerAsync(id);
            return Ok(entidad);
        }
        catch (NoEncontradoExcepcion ex)
        {
            return NotFound(new { estado = 404, mensaje = "Área de conocimiento no encontrada.", detalle = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] AreaConocimientoCrear peticion)
    {
        try
        {
            var entidad = new AreaConocimiento
            {
                Id = peticion.Id!,
                GranArea = peticion.GranArea!,
                Area = peticion.Area!,
                Disciplina = peticion.Disciplina!
            };
            await _servicio.CrearAsync(entidad);
            return Ok(new { estado = 200, mensaje = "Área de conocimiento creada exitosamente." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Reemplazar(string id, [FromBody] AreaConocimientoReemplazo peticion)
    {
        try
        {
            var entidad = new AreaConocimiento
            {
                Id = id,
                GranArea = peticion.GranArea!,
                Area = peticion.Area!,
                Disciplina = peticion.Disciplina!
            };
            var filas = await _servicio.ReemplazarAsync(id, entidad);
            return Ok(new { estado = 200, mensaje = "Área de conocimiento reemplazada.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex)
        {
            return NotFound(new { estado = 404, mensaje = "Área de conocimiento no encontrada.", detalle = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message });
        }
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> ActualizarParcial(string id, [FromBody] AreaConocimientoActualizar peticion)
    {
        try
        {
            var datos = new Dictionary<string, object>();
            if (peticion.GranArea is not null) datos["GranArea"] = peticion.GranArea;
            if (peticion.Area is not null) datos["Area"] = peticion.Area;
            if (peticion.Disciplina is not null) datos["Disciplina"] = peticion.Disciplina;

            var filas = await _servicio.ActualizarParcialAsync(id, datos);
            return Ok(new { estado = 200, mensaje = "Área de conocimiento actualizada.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex)
        {
            return NotFound(new { estado = 404, mensaje = "Área de conocimiento no encontrada.", detalle = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(string id)
    {
        try
        {
            var filas = await _servicio.EliminarAsync(id);
            return Ok(new { estado = 200, mensaje = "Área de conocimiento eliminada.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex)
        {
            return NotFound(new { estado = 404, mensaje = "Área de conocimiento no encontrada.", detalle = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message });
        }
    }
}