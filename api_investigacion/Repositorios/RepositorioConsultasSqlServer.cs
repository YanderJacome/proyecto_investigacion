using ApiInvestigacion.Modelos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiInvestigacion.Repositorios;

public class RepositorioConsultasSqlServer : IRepositorioConsultas
{
    private readonly string _cadenaConexion;
    public RepositorioConsultasSqlServer(string cadenaConexion) => _cadenaConexion = cadenaConexion;

    public async Task<List<DocentesPorGrupo>> ObtenerDocentesPorGrupoAsync()
    {
        const string sql = @"
            SELECT g.nombre AS Grupo, 
                   d.nombres + ' ' + d.apellidos AS Docente, 
                   pg.rol AS Rol
            FROM grupo_investigacion g
            INNER JOIN participa_grupo pg ON g.id = pg.grupo_investigacion_id
            INNER JOIN docente d ON pg.docente_cedula = d.cedula
            ORDER BY g.nombre, d.apellidos";
            
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<DocentesPorGrupo>(sql);
        return filas.ToList();
    }

        public async Task<List<SemillerosPorGrupo>> ObtenerSemillerosPorGrupoAsync()
    {
        const string sql = @"
            SELECT g.nombre AS Grupo, 
                   s.nombre AS Semillero, 
                   s.fecha_fundacion AS FechaFundacion
            FROM grupo_investigacion g
            INNER JOIN semillero s ON g.id = s.grupo_investigacion
            ORDER BY g.nombre, s.nombre";
            
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<SemillerosPorGrupo>(sql);
        return filas.ToList();
    }

    public async Task<List<LineasDeDocentes>> ObtenerLineasDeDocentesAsync()
    {
        const string sql = @"
            SELECT d.nombres + ' ' + d.apellidos AS Docente, 
                   l.nombre AS Linea
            FROM docente d
            INNER JOIN linea_investigacion l ON d.linea_investigacion_principal = l.id
            ORDER BY d.apellidos";
            
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<LineasDeDocentes>(sql);
        return filas.ToList();
    }

        public async Task<List<SemillerosPorLinea>> ObtenerSemillerosPorLineaAsync()
    {
        const string sql = @"
            SELECT l.nombre AS Linea, 
                   s.nombre AS Semillero
            FROM linea_investigacion l
            INNER JOIN semillero_linea sl ON l.id = sl.linea_investigacion
            INNER JOIN semillero s ON sl.semillero = s.id
            ORDER BY l.nombre, s.nombre";
            
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<SemillerosPorLinea>(sql);
        return filas.ToList();
    }

    public async Task<List<AreasPorLinea>> ObtenerAreasPorLineaAsync()
    {
        const string sql = @"
            SELECT l.nombre AS Linea, 
                   a.area AS Area, 
                   a.gran_area AS GranArea
            FROM linea_investigacion l
            INNER JOIN ac_linea ac ON l.id = ac.linea_investigacion
            INNER JOIN area_conocimiento a ON ac.area_conocimiento = a.id
            ORDER BY l.nombre, a.gran_area";
            
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<AreasPorLinea>(sql);
        return filas.ToList();
    }

        public async Task<List<OdsPorLinea>> ObtenerOdsPorLineaAsync()
    {
        const string sql = @"
            SELECT l.nombre AS Linea, 
                   o.nombre AS Ods
            FROM linea_investigacion l
            INNER JOIN ods_linea ol ON l.id = ol.linea_investigacion
            INNER JOIN objetivo_desarrollo_sostenible o ON ol.ods = o.id
            ORDER BY l.nombre, o.nombre";
            
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<OdsPorLinea>(sql);
        return filas.ToList();
    }

        public async Task<List<LineasSinDocentes>> ObtenerLineasSinDocentesAsync()
    {
        const string sql = @"
            SELECT l.id AS Id, 
                   l.nombre AS Linea, 
                   l.descripcion AS Descripcion
            FROM linea_investigacion l
            LEFT JOIN docente d ON l.id = d.linea_investigacion_principal
            WHERE d.cedula IS NULL AND l.activo = 1";
            
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<LineasSinDocentes>(sql);
        return filas.ToList();
    }

    public async Task<List<GruposSinSemilleros>> ObtenerGruposSinSemillerosAsync()
    {
        const string sql = @"
            SELECT g.id AS Id, 
                   g.nombre AS Grupo, 
                   g.ambito AS Ambito
            FROM grupo_investigacion g
            LEFT JOIN semillero s ON g.id = s.grupo_investigacion
            WHERE s.id IS NULL AND g.activo = 1";
            
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<GruposSinSemilleros>(sql);
        return filas.ToList();
    }

        public async Task<List<AlcanceDeUsuarios>> ObtenerAlcanceDeUsuariosAsync()
    {
        const string sql = @"
            SELECT u.email AS Email, 
                   CAST(COUNT(DISTINCT ru.rol_id) AS INT) AS Roles,
                   CAST(COUNT(DISTINCT rr.ruta_id) AS INT) AS Interfaces,
                   STRING_AGG(r.nombre, ', ') AS SusRoles
            FROM usuario u
            LEFT JOIN rol_usuario ru ON u.id = ru.usuario_id
            LEFT JOIN rol r ON ru.rol_id = r.id
            LEFT JOIN rutarol rr ON r.id = rr.rol_id
            GROUP BY u.email
            ORDER BY u.email";
            
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<AlcanceDeUsuarios>(sql);
        return filas.ToList();
    }

    public async Task<List<UniversidadesConGrupos>> ObtenerUniversidadesConGruposAsync()
    {
        const string sql = @"
            SELECT u.nombre AS Universidad, 
                   CAST(COUNT(g.id) AS INT) AS TotalGrupos
            FROM universidad u
            INNER JOIN grupo_investigacion g ON u.id = g.universidsad
            GROUP BY u.nombre
            ORDER BY u.nombre";
            
        await using var conexion = new SqlConnection(_cadenaConexion);
        var filas = await conexion.QueryAsync<UniversidadesConGrupos>(sql);
        return filas.ToList();
    }
} // <-- Llave de cierre de la clase