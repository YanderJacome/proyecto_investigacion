using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Peticiones;
using ApiInvestigacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using ApiInvestigacion.Autorizacion;
using Microsoft.AspNetCore.Authorization;

namespace ApiInvestigacion.Controllers;

[ApiController]
[Route("api/universidad")]
[Authorize]
[ExigePermiso("interfaz.universidades")]
public class UniversidadController : ControllerBase
{
    private readonly IServicioUniversidad _servicio;

    public UniversidadController(IServicioUniversidad servicio)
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
            return Ok(new { tabla = "universidad", limite, total = lista.Count, datos = lista });
        }
        catch (ArgumentException ex) { return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id)
    {
        try { return Ok(await _servicio.ObtenerAsync(id)); }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Universidad no encontrada.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] UniversidadCrear peticion)
    {
        try
        {
            await _servicio.CrearAsync(new Universidad
            {
                Id = peticion.Id!.Value,
                Nombre = peticion.Nombre!,
                Tipo = peticion.Tipo!,
                Ciudad = peticion.Ciudad!
            });
            return Ok(new { estado = 200, mensaje = "Universidad creada exitosamente." });
        }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Reemplazar(int id, [FromBody] UniversidadReemplazo peticion)
    {
        try
        {
            var filas = await _servicio.ReemplazarAsync(id, new Universidad
            {
                Id = id, Nombre = peticion.Nombre!, Tipo = peticion.Tipo!, Ciudad = peticion.Ciudad!
            });
            return Ok(new { estado = 200, mensaje = "Universidad reemplazada.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Universidad no encontrada.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> ActualizarParcial(int id, [FromBody] UniversidadActualizar peticion)
    {
        try
        {
            var datos = new Dictionary<string, object>();
            if (peticion.Nombre is not null) datos["Nombre"] = peticion.Nombre;
            if (peticion.Tipo is not null) datos["Tipo"] = peticion.Tipo;
            if (peticion.Ciudad is not null) datos["Ciudad"] = peticion.Ciudad;

            var filas = await _servicio.ActualizarParcialAsync(id, datos);
            return Ok(new { estado = 200, mensaje = "Universidad actualizada.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Universidad no encontrada.", detalle = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { estado = 400, mensaje = "Parámetros inválidos.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            var filas = await _servicio.EliminarAsync(id);
            return Ok(new { estado = 200, mensaje = "Universidad eliminada.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex) { return NotFound(new { estado = 404, mensaje = "Universidad no encontrada.", detalle = ex.Message }); }
        catch (Exception ex) { return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message }); }
    }
}