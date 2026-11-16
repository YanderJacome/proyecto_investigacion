using ApiInvestigacion.Autorizacion;
using ApiInvestigacion.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiInvestigacion.Controllers;

[ApiController]
[Route("api/consultas")]
[Authorize] // Exige token JWT
[ExigePermiso("interfaz.inicio")] // Exige el permiso base
public class ConsultasController : ControllerBase
{
    private readonly IServicioConsultas _servicio;

    public ConsultasController(IServicioConsultas servicio)
    {
        _servicio = servicio;
    }

    [HttpGet("docentes-por-grupo")]
    public async Task<IActionResult> GetDocentesPorGrupo()
    {
        var datos = await _servicio.ObtenerDocentesPorGrupoAsync();
        return Ok(new { consulta = "docentes_por_grupo", total = datos.Count, datos });
    }

    [HttpGet("semilleros-por-grupo")]
    public async Task<IActionResult> GetSemillerosPorGrupo()
    {
        var datos = await _servicio.ObtenerSemillerosPorGrupoAsync();
        return Ok(new { consulta = "semilleros_por_grupo", total = datos.Count, datos });
    }

    [HttpGet("lineas-de-docentes")]
    public async Task<IActionResult> GetLineasDeDocentes()
    {
        var datos = await _servicio.ObtenerLineasDeDocentesAsync();
        return Ok(new { consulta = "lineas_de_docentes", total = datos.Count, datos });
    }

    [HttpGet("semilleros-por-linea")]
    public async Task<IActionResult> GetSemillerosPorLinea()
    {
        var datos = await _servicio.ObtenerSemillerosPorLineaAsync();
        return Ok(new { consulta = "semilleros_por_linea", total = datos.Count, datos });
    }

    [HttpGet("areas-por-linea")]
    public async Task<IActionResult> GetAreasPorLinea()
    {
        var datos = await _servicio.ObtenerAreasPorLineaAsync();
        return Ok(new { consulta = "areas_por_linea", total = datos.Count, datos });
    }

    [HttpGet("ods-por-linea")]
    public async Task<IActionResult> GetOdsPorLinea()
    {
        var datos = await _servicio.ObtenerOdsPorLineaAsync();
        return Ok(new { consulta = "ods_por_linea", total = datos.Count, datos });
    }

    [HttpGet("lineas-sin-docentes")]
    public async Task<IActionResult> GetLineasSinDocentes()
    {
        var datos = await _servicio.ObtenerLineasSinDocentesAsync();
        return Ok(new { consulta = "lineas_sin_docentes", total = datos.Count, datos });
    }

    [HttpGet("grupos-sin-semilleros")]
    public async Task<IActionResult> GetGruposSinSemilleros()
    {
        var datos = await _servicio.ObtenerGruposSinSemillerosAsync();
        return Ok(new { consulta = "grupos_sin_semilleros", total = datos.Count, datos });
    }

    [HttpGet("alcance-de-usuarios")]
    public async Task<IActionResult> GetAlcanceDeUsuarios()
    {
        var datos = await _servicio.ObtenerAlcanceDeUsuariosAsync();
        return Ok(new { consulta = "alcance_de_usuarios", total = datos.Count, datos });
    }

    [HttpGet("universidades-con-grupos")]
    public async Task<IActionResult> GetUniversidadesConGrupos()
    {
        var datos = await _servicio.ObtenerUniversidadesConGruposAsync();
        return Ok(new { consulta = "universidades_con_grupos", total = datos.Count, datos });
    }
}