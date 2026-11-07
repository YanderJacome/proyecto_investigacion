using ApiInvestigacion.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ApiInvestigacion.Controllers;

[ApiController]
[Route("api/permisos")]
[Authorize] // Exige token, pero NO exige permiso (es para armar el menú)
public class PermisosController : ControllerBase
{
    private readonly IRepositorioAcceso _repositorio;
    public PermisosController(IRepositorioAcceso repositorio) => _repositorio = repositorio;

    [HttpGet("mios")]
    public async Task<IActionResult> ObtenerMisPermisos()
    {
        // El correo sale del token, no de la URL
        var email = User.FindFirst(ClaimTypes.Email)?.Value 
                 ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(email)) return Unauthorized();

        var permisos = await _repositorio.ObtenerPermisosAsync(email);
        return Ok(new { email, total = permisos.Count, datos = permisos });
    }
}