using ApiInvestigacion.Peticiones;
using ApiInvestigacion.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ApiInvestigacion.Autorizacion;


namespace ApiInvestigacion.Controllers;

[ApiController]
[Route("api/sesion")]
[AllowAnonymous] // ¡Es el único controlador abierto!
public class SesionController : ControllerBase
{
    private readonly IServicioSesion _servicio;
    public SesionController(IServicioSesion servicio) => _servicio = servicio;

    [HttpPost]
    public async Task<IActionResult> Login([FromBody] SesionCrear peticion)
    {
        var resultado = await _servicio.IniciarSesionAsync(peticion);
        
        if (resultado == null)
            return Unauthorized(new { estado = 401, mensaje = "El correo o la contrasena no son correctos." });

        return Ok(resultado);
    }
}