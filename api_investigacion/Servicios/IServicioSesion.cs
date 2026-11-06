using ApiInvestigacion.Modelos;
using ApiInvestigacion.Peticiones;

namespace ApiInvestigacion.Servicios;

public interface IServicioSesion
{
    Task<SesionRespuesta?> IniciarSesionAsync(SesionCrear peticion);
}