namespace ApiInvestigacion.Modelos;

// 1. Docentes por grupo
public record DocentesPorGrupo(string Grupo, string Docente, string Rol);

// 2. Semilleros por grupo
public record SemillerosPorGrupo(string Grupo, string Semillero, DateTime FechaFundacion);

// 3. Líneas de docentes
public record LineasDeDocentes(string Docente, string Linea);

// 4. Semilleros por línea
public record SemillerosPorLinea(string Linea, string Semillero);

// 5. Áreas por línea
public record AreasPorLinea(string Linea, string Area, string GranArea);

// 6. ODS por línea
public record OdsPorLinea(string Linea, string Ods);

// 7. Líneas sin docentes (LEFT JOIN)
public record LineasSinDocentes(int Id, string Linea, string Descripcion);

// 8. Grupos sin semilleros (LEFT JOIN)
public record GruposSinSemilleros(int Id, string Grupo, string Ambito);

// 9. Alcance de usuarios (5 tablas)
public record AlcanceDeUsuarios(string Email, int Roles, int Interfaces, string SusRoles);

// 10. Universidades con grupos
public record UniversidadesConGrupos(string Universidad, int TotalGrupos);