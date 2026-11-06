using ApiInvestigacion.Repositorios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace ApiInvestigacion.Autorizacion;

public class ExigePermisoAttribute : Attribute, IAsyncAuthorizationFilter
{
    private readonly string _nombreRuta;
    public ExigePermisoAttribute(string nombreRuta) => _nombreRuta = nombreRuta;

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        // Si el usuario no está autenticado, el [Authorize] ya lo atrapó
        if (!context.HttpContext.User.Identity?.IsAuthenticated ?? true)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var email = context.HttpContext.User.FindFirst(ClaimTypes.Email)?.Value 
                 ?? context.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(email))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var repositorio = context.HttpContext.RequestServices.GetRequiredService<IRepositorioAcceso>();
        var tieneAcceso = await repositorio.VerificarAccesoAsync(email, _nombreRuta);

        if (!tieneAcceso)
        {
            context.Result = new ObjectResult(new
            {
                estado = 403,
                mensaje = "Su rol no tiene permiso para esta operacion.",
                ruta = _nombreRuta
            })
            { StatusCode = 403 };
        }
    }
}