using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Peticiones;
using ApiInvestigacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using ApiInvestigacion.Autorizacion;
using Microsoft.AspNetCore.Authorization;

namespace ApiInvestigacion.Controllers;

[ApiController]
[Route("api/participa_grupo")]
[Authorize]
[ExigePermiso("interfaz.participa-grupo")]
public class ParticipaGrupoController : ControllerBase
{
    private readonly IServicioParticipaGrupo _servicio;
    public ParticipaGrupoController(IServicioParticipaGrupo servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int limite = 1000)
    {
        try
        {
            var lista = await _servicio.ListarAsync(limite);
            if (lista.Count == 0) return NoContent();
            return Ok(new { tabla = "participa_grupo", limite, total = lista.Count, datos = lista });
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
            return Ok(new { tabla = "participa_grupo", total = lista.Count, datos = lista });
        }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpGet("grupo/{id:int}")]
    public async Task<IActionResult> ListarPorGrupo(int id)
    {
        try
        {
            var lista = await _servicio.ListarPorGrupoAsync(id);
            if (lista.Count == 0) return NoContent();
            return Ok(new { tabla = "participa_grupo", total = lista.Count, datos = lista });
        }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] ParticipaGrupoCrear peticion)
    {
        try
        {
            await _servicio.CrearAsync(new ParticipaGrupo
            {
                DocenteCedula = peticion.DocenteCedula!.Value,
                GrupoInvestigacionId = peticion.GrupoInvestigacionId!.Value,
                Rol = peticion.Rol!,
                FechaInicio = peticion.FechaInicio!.Value,
                FechaFin = peticion.FechaFin
            });
            return Ok(new { estado = 200, mensaje = "Pareja agregada exitosamente." });
        }
        catch (ConflictoExcepcion ex) { return Conflict(new { estado = 409, mensaje = "Conflicto con el estado de la base de datos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpDelete("{docenteCedula:int}/{grupoId:int}")]
    public async Task<IActionResult> Eliminar(int docenteCedula, int grupoId)
    {
        try
        {
            var filas = await _servicio.EliminarAsync(docenteCedula, grupoId);
            return Ok(new { estado = 200, mensaje = "Pareja retirada.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Pareja no encontrada.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }
}