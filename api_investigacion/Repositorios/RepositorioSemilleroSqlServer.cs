using ApiInvestigacion.Excepciones;
using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioSemilleroSqlServer : IRepositorioSemillero
{
    private readonly string _cadenaConexion;
    public RepositorioSemilleroSqlServer(string cadenaConexion) => _cadenaConexion = cadenaConexion;

    public async Task<List<Semillero>> ObtenerTodosAsync(int limite)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<Semillero>("sp_listar_semillero", commandType: CommandType.StoredProcedure);
        return filas.Take(limite).ToList();
    }

    public async Task<Semillero?> ObtenerPorIdAsync(int id)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.QueryFirstOrDefaultAsync<Semillero>("sp_consultar_semillero", new { Id = id }, commandType: CommandType.StoredProcedure);
    }

    public async Task CrearAsync(Semillero entidad)
    {
        try
        {
            await using var conexion = new SqlConnection(_cadenaConexion);
            await conexion.ExecuteAsync("sp_crear_semillero", 
                new { Id = entidad.Id, Nombre = entidad.Nombre, FechaFundacion = entidad.FechaFundacion, GrupoInvestigacion = entidad.GrupoInvestigacion }, 
                commandType: CommandType.StoredProcedure);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new ConflictoExcepcion("El grupo de investigación especificado no existe.");
        }
    }

    public async Task<int> ActualizarAsync(int id, Dictionary<string, object> datos)
    {
        var actual = await ObtenerPorIdAsync(id);
        if (actual == null) return 0;

        if (datos.ContainsKey("Nombre")) actual.Nombre = datos["Nombre"].ToString()!;
        if (datos.ContainsKey("FechaFundacion")) actual.FechaFundacion = Convert.ToDateTime(datos["FechaFundacion"]);
        if (datos.ContainsKey("GrupoInvestigacion")) actual.GrupoInvestigacion = Convert.ToInt32(datos["GrupoInvestigacion"]);

        try
        {
            await using var conexion = new SqlConnection(_cadenaConexion);
            var actualizado = await conexion.QueryFirstOrDefaultAsync<Semillero>("sp_actualizar_semillero", 
                new { Id = id, Nombre = actual.Nombre, FechaFundacion = actual.FechaFundacion, GrupoInvestigacion = actual.GrupoInvestigacion }, 
                commandType: CommandType.StoredProcedure);
            return actualizado != null ? 1 : 0;
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new ConflictoExcepcion("El grupo de investigación especificado no existe.");
        }
    }

    public async Task<int> EliminarAsync(int id)
    {
        await using var conexion = new SqlConnection(_cadenaConexion);
        return await conexion.ExecuteAsync("sp_eliminar_semillero", new { Id = id }, commandType: CommandType.StoredProcedure);
    }
}