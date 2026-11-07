using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Peticiones;
using ApiInvestigacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using ApiInvestigacion.Autorizacion;
using Microsoft.AspNetCore.Authorization;

namespace ApiInvestigacion.Controllers;

[ApiController]
[Route("api/participa_semillero")]
[Authorize]
[ExigePermiso("interfaz.participa-semillero")]
public class ParticipaSemilleroController : ControllerBase
{
    private readonly IServicioParticipaSemillero _servicio;
    public ParticipaSemilleroController(IServicioParticipaSemillero servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int limite = 1000)
    {
        try
        {
            var lista = await _servicio.ListarAsync(limite);
            if (lista.Count == 0) return NoContent();
            return Ok(new { tabla = "participa_semillero", limite, total = lista.Count, datos = lista });
        }
        catch (ArgumentException ex) { return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpGet("docente/{cedula:int}")]
    public async Task<IActionResult> ListarPorDocente(int cedula)
    {
        try
        {
            var lista = await _servicio.ListarPorDocenteAsync(cedula);
            if (lista.Count == 0) return NoContent();
            return Ok(new { tabla = "participa_semillero", total = lista.Count, datos = lista });
        }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpGet("semillero/{id:int}")]
    public async Task<IActionResult> ListarPorSemillero(int id)
    {
        try
        {
            var lista = await _servicio.ListarPorSemilleroAsync(id);
            if (lista.Count == 0) return NoContent();
            return Ok(new { tabla = "participa_semillero", total = lista.Count, datos = lista });
        }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] ParticipaSemilleroCrear peticion)
    {
        try
        {
            await _servicio.CrearAsync(new ParticipaSemillero
            {
                Docente = peticion.Docente!.Value,
                Semillero = peticion.Semillero!.Value,
                Rol = peticion.Rol!,
                FechaInicio = peticion.FechaInicio!.Value,
                FechaFin = peticion.FechaFin
            });
            return Ok(new { estado = 200, mensaje = "Pareja agregada exitosamente." });
        }
        catch (ConflictoExcepcion ex) { return Conflict(new { estado = 409, mensaje = "Conflicto con el estado de la base de datos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpDelete("{docente:int}/{semillero:int}")]
    public async Task<IActionResult> Eliminar(int docente, int semillero)
    {
        try
        {
            var filas = await _servicio.EliminarAsync(docente, semillero);
            return Ok(new { estado = 200, mensaje = "Pareja retirada.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Pareja no encontrada.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }
}