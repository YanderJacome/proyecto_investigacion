using ApiInvestigacion.Modelos;
namespace ApiInvestigacion.Servicios;
public interface IServicioAcLinea
{
    Task<List<AcLinea>> ListarAsync(int limite);
    Task<List<AcLinea>> ListarPorLineaAsync(int lineaId);
    Task<List<AcLinea>> ListarPorAreaAsync(string areaId);
    Task CrearAsync(AcLinea entidad);
    Task<int> EliminarAsync(int lineaId, string areaId);
}