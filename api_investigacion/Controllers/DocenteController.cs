using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using ApiInvestigacion.Peticiones;
using ApiInvestigacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using ApiInvestigacion.Autorizacion;
using Microsoft.AspNetCore.Authorization;
namespace ApiInvestigacion.Controllers;

[ApiController]
[Route("api/docente")]
[Authorize]
[ExigePermiso("interfaz.docentes")]
public class DocenteController : ControllerBase
{
    private readonly IServicioDocente _servicio;

    public DocenteController(IServicioDocente servicio)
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
            return Ok(new { tabla = "docente", limite, total = lista.Count, datos = lista });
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

    [HttpGet("{cedula:int}")]
    public async Task<IActionResult> Obtener(int cedula)
    {
        try
        {
            var entidad = await _servicio.ObtenerAsync(cedula);
            return Ok(entidad);
        }
        catch (NoEncontradoExcepcion ex)
        {
            return NotFound(new { estado = 404, mensaje = "Docente no encontrado.", detalle = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] DocenteCrear peticion)
    {
        try
        {
            var entidad = new Docente
            {
                Cedula = peticion.Cedula!.Value,
                Nombres = peticion.Nombres!,
                Apellidos = peticion.Apellidos!,
                Genero = peticion.Genero!,
                Cargo = peticion.Cargo!,
                FechaNacimiento = peticion.FechaNacimiento!.Value,
                Correo = peticion.Correo!,
                Telefono = peticion.Telefono!,
                UrlCvlac = peticion.UrlCvlac!,
                FechaActualizacion = peticion.FechaActualizacion!.Value,
                Escalafon = peticion.Escalafon!,
                Perfil = peticion.Perfil!,
                CatMinciencia = peticion.CatMinciencia,
                ConvMinciencia = peticion.ConvMinciencia!,
                Nacionalidaad = peticion.Nacionalidaad!,
                LineaInvestigacionPrincipal = peticion.LineaInvestigacionPrincipal
            };
            await _servicio.CrearAsync(entidad);
            return Ok(new { estado = 200, mensaje = "Docente creado exitosamente." });
        }
        catch (ConflictoExcepcion ex)
        {
            return Conflict(new { estado = 409, mensaje = "Conflicto con el estado de la base de datos.", detalle = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message });
        }
    }

    [HttpPut("{cedula:int}")]
    public async Task<IActionResult> Reemplazar(int cedula, [FromBody] DocenteReemplazo peticion)
    {
        try
        {
            var entidad = new Docente
            {
                Cedula = cedula,
                Nombres = peticion.Nombres!,
                Apellidos = peticion.Apellidos!,
                Genero = peticion.Genero!,
                Cargo = peticion.Cargo!,
                FechaNacimiento = peticion.FechaNacimiento!.Value,
                Correo = peticion.Correo!,
                Telefono = peticion.Telefono!,
                UrlCvlac = peticion.UrlCvlac!,
                FechaActualizacion = peticion.FechaActualizacion!.Value,
                Escalafon = peticion.Escalafon!,
                Perfil = peticion.Perfil!,
                CatMinciencia = peticion.CatMinciencia,
                ConvMinciencia = peticion.ConvMinciencia!,
                Nacionalidaad = peticion.Nacionalidaad!,
                LineaInvestigacionPrincipal = peticion.LineaInvestigacionPrincipal
            };
            var filas = await _servicio.ReemplazarAsync(cedula, entidad);
            return Ok(new { estado = 200, mensaje = "Docente reemplazado.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex)
        {
            return NotFound(new { estado = 404, mensaje = "Docente no encontrado.", detalle = ex.Message });
        }
        catch (ConflictoExcepcion ex)
        {
            return Conflict(new { estado = 409, mensaje = "Conflicto con el estado de la base de datos.", detalle = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message });
        }
    }

    [HttpPatch("{cedula:int}")]
    public async Task<IActionResult> ActualizarParcial(int cedula, [FromBody] DocenteActualizar peticion)
    {
        try
        {
            var datos = new Dictionary<string, object>();
            if (peticion.Nombres is not null) datos["Nombres"] = peticion.Nombres;
            if (peticion.Apellidos is not null) datos["Apellidos"] = peticion.Apellidos;
            if (peticion.Genero is not null) datos["Genero"] = peticion.Genero;
            if (peticion.Cargo is not null) datos["Cargo"] = peticion.Cargo;
            if (peticion.FechaNacimiento is not null) datos["FechaNacimiento"] = peticion.FechaNacimiento.Value;
            if (peticion.Correo is not null) datos["Correo"] = peticion.Correo;
            if (peticion.Telefono is not null) datos["Telefono"] = peticion.Telefono;
            if (peticion.UrlCvlac is not null) datos["UrlCvlac"] = peticion.UrlCvlac;
            if (peticion.FechaActualizacion is not null) datos["FechaActualizacion"] = peticion.FechaActualizacion.Value;
            if (peticion.Escalafon is not null) datos["Escalafon"] = peticion.Escalafon;
            if (peticion.Perfil is not null) datos["Perfil"] = peticion.Perfil;
            if (peticion.CatMinciencia is not null) datos["CatMinciencia"] = peticion.CatMinciencia;
            if (peticion.ConvMinciencia is not null) datos["ConvMinciencia"] = peticion.ConvMinciencia;
            if (peticion.Nacionalidaad is not null) datos["Nacionalidaad"] = peticion.Nacionalidaad;
            if (peticion.LineaInvestigacionPrincipal is not null) datos["LineaInvestigacionPrincipal"] = peticion.LineaInvestigacionPrincipal.Value;

            var filas = await _servicio.ActualizarParcialAsync(cedula, datos);
            return Ok(new { estado = 200, mensaje = "Docente actualizado.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex)
        {
            return NotFound(new { estado = 404, mensaje = "Docente no encontrado.", detalle = ex.Message });
        }
        catch (ConflictoExcepcion ex)
        {
            return Conflict(new { estado = 409, mensaje = "Conflicto con el estado de la base de datos.", detalle = ex.Message });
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

    [HttpDelete("{cedula:int}")]
    public async Task<IActionResult> Eliminar(int cedula)
    {
        try
        {
            var filas = await _servicio.EliminarAsync(cedula);
            return Ok(new { estado = 200, mensaje = "Docente eliminado.", filasAfectadas = filas });
        }
        catch (NoEncontradoExcepcion ex)
        {
            return NotFound(new { estado = 404, mensaje = "Docente no encontrado.", detalle = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = ex.Message });
        }
    }
}