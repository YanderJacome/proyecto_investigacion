using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Peticiones;
using ApiInvestigacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using ApiInvestigacion.Autorizacion;
using Microsoft.AspNetCore.Authorization;

namespace ApiInvestigacion.Controllers;

[ApiController]
[Route("api/grupo_investigacion")]
[Authorize]
[ExigePermiso("interfaz.grupos")]
public class GrupoController : ControllerBase
{
    private readonly IServicioGrupo _servicio;
    public GrupoController(IServicioGrupo servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int limite = 1000)
    {
        try
        {
            var lista = await _servicio.ListarAsync(limite);
            if (lista.Count == 0) return NoContent();
            return Ok(new { tabla = "grupo_investigacion", limite, total = lista.Count, datos = lista });
        }
        catch (ArgumentException ex) { return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id)
    {
        try { return Ok(await _servicio.ObtenerAsync(id)); }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Grupo no encontrado.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] GrupoCrear peticion)
    {
        try
        {
            var entidad = new GrupoInvestigacion
            {
                Id = peticion.Id!.Value,
                Nombre = peticion.Nombre!,
                UrlGruplac = peticion.UrlGruplac,
                Categoria = peticion.Categoria,
                Convocatoria = peticion.Convocatoria,
                FechaFundacion = peticion.FechaFundacion!.Value,
                Universidsad = peticion.Universidsad,
                Interno = peticion.Interno!.Value,
                Ambito = peticion.Ambito!
            };
            await _servicio.CrearAsync(entidad);
            return Ok(new { estado = 200, mensaje = "Grupo creado exitosamente." });
        }
        catch (ConflictoExcepcion ex) { return Conflict(new { estado = 409, mensaje = "Conflicto con el estado de la base de datos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Reemplazar(int id, [FromBody] GrupoReemplazo peticion)
    {
        try
        {
            var entidad = new GrupoInvestigacion
            {
                Id = id, Nombre = peticion.Nombre!, UrlGruplac = peticion.UrlGruplac, Categoria = peticion.Categoria,
                Convocatoria = peticion.Convocatoria, FechaFundacion = peticion.FechaFundacion!.Value,
                Universidsad = peticion.Universidsad, Interno = peticion.Interno!.Value, Ambito = peticion.Ambito!
            };
            var filas = await _servicio.ReemplazarAsync(id, entidad);
            return Ok(new { estado = 200, mensaje = "Grupo reemplazado.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Grupo no encontrado.", detalle = ex.Message }); }
        catch (ConflictoExcepcion ex) { return Conflict(new { estado = 409, mensaje = "Conflicto con el estado de la base de datos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> ActualizarParcial(int id, [FromBody] GrupoActualizar peticion)
    {
        try
        {
            var datos = new Dictionary<string, object>();
            if (peticion.Nombre is not null) datos["Nombre"] = peticion.Nombre;
            if (peticion.UrlGruplac is not null) datos["UrlGruplac"] = peticion.UrlGruplac;
            if (peticion.Categoria is not null) datos["Categoria"] = peticion.Categoria;
            if (peticion.Convocatoria is not null) datos["Convocatoria"] = peticion.Convocatoria;
            if (peticion.FechaFundacion is not null) datos["FechaFundacion"] = peticion.FechaFundacion.Value;
            if (peticion.Universidsad is not null) datos["Universidsad"] = peticion.Universidsad.Value;
            if (peticion.Interno is not null) datos["Interno"] = peticion.Interno.Value;
            if (peticion.Ambito is not null) datos["Ambito"] = peticion.Ambito;

            var filas = await _servicio.ActualizarParcialAsync(id, datos);
            return Ok(new { estado = 200, mensaje = "Grupo actualizado.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Grupo no encontrado.", detalle = ex.Message }); }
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
            return Ok(new { estado = 200, mensaje = "Grupo eliminado.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Grupo no encontrado.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }
}