using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Servicios;
public interface IServicioOdsLinea
{
    Task<List<OdsLinea>> ListarAsync(int limite);
    Task<List<OdsLinea>> ListarPorLineaAsync(int lineaId);
    Task<List<OdsLinea>> ListarPorOdsAsync(int odsId);
    Task CrearAsync(OdsLinea entidad);
    Task<int> EliminarAsync(int lineaId, int odsId);
}