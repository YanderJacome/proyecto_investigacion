using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Servicios;
public interface IServicioAaLinea
{
    Task<List<AaLinea>> ListarAsync(int limite);
    Task<List<AaLinea>> ListarPorAreaAsync(int areaId);
    Task<List<AaLinea>> ListarPorLineaAsync(int lineaId);
    Task CrearAsync(AaLinea entidad);
    Task<int> EliminarAsync(int areaId, int lineaId);
}