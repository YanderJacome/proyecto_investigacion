using ApiInvestigacion.Autorizacion;
using ApiInvestigacion.Peticiones;
using ApiInvestigacion.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiInvestigacion.Controllers;

[ApiController]
[Route("api/usuario")]
[Authorize]
[ExigePermiso("interfaz.usuarios")]
public class UsuarioController : ControllerBase
{
    private readonly IRepositorioUsuario _repo;
    public UsuarioController(IRepositorioUsuario repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var usuarios = await _repo.ListarConRolesAsync();
        return Ok(new { tabla = "usuario", total = usuarios.Count, datos = usuarios });
    }

    [HttpGet("roles")]
    public async Task<IActionResult> ListarRoles()
    {
        var roles = await _repo.ListarRolesAsync();
        return Ok(new { datos = roles });
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] UsuarioCrear peticion)
    {
        try
        {
            await _repo.CrearConRolesAsync(peticion.Username!, peticion.Email!, peticion.Password!, peticion.NombreCompleto!, peticion.RolesIds);
            return Ok(new { estado = 200, mensaje = "Usuario creado exitosamente." });
        }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 2627)
        {
            return Conflict(new { estado = 409, mensaje = "El correo o el username ya están registrados." });
        }
    }

        [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] UsuarioReemplazo peticion) // <-- CAMBIO AQUÍ
    {
        try
        {
            await _repo.ActualizarConRolesAsync(id, peticion.NombreCompleto!, peticion.Password, peticion.RolesIds);
            return Ok(new { estado = 200, mensaje = "Usuario actualizado exitosamente." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { estado = 500, mensaje = "Error al actualizar.", detalle = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _repo.EliminarAsync(id);
        return Ok(new { estado = 200, mensaje = "Usuario inactivado exitosamente." });
    }
}