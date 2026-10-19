# Plan técnico — Versión 2: las tablas con clave foránea

> | | |
> |---|---|
> | **Lo que hay que construir** | [2_spec.md](2_spec.md) |
> | **Los formatos exactos** | [6_contracts.md](6_contracts.md) |
> | **El orden** | [8_tasks.md](8_tasks.md) |

---

## 1. La pila, que no cambia

| Pieza | Elección |
|---|---|
| **Lenguaje** | C# sobre ASP.NET Core (**.NET 10**) |
| **Base** | SQL Server 2022 |
| **Acceso a datos** | **Dapper** — SQL a la vista, sin ORM |
| **Interfaz gráfica** | **Blazor Server**, en su propio proyecto y su propio contenedor |
| **Todo** | Docker Compose, con un solo `up` |

> **No se cambia nada de la pila en la v2.** Si en el plan apareciera un
> paquete nuevo, un ORM o un framework de front, sería anticipación — y la
> constitución la prohíbe.

## 2. Las capas, que tampoco cambian
**HTTP → CONTROLADOR → SERVICIO → REPOSITORIO → SQL Server**  
sabe de HTTP sabe de sabe de SQL  
y de nada más reglas y de nada más


| Capa | Qué sabe | Qué NO sabe |
|---|---|---|
| **Controlador** | Verbos, códigos de estado, el sobre de la respuesta | Nada de SQL |
| **Servicio** | Las reglas del dominio | **Nada de HTTP.** No conoce `IActionResult` ni los códigos |
| **Repositorio** | El `EXEC` del procedimiento | Nada de reglas |

**Y la regla que la v2 pone a prueba:** el servicio **no puede** devolver un
código HTTP. Lanza una excepción del dominio —`NoEncontradoExcepcion`,
`ConflictoExcepcion`— y **el controlador** la traduce. Si el servicio
devolviera un 409, la capa de reglas sabría de HTTP y la frontera estaría
rota.

## 3. Lo que la v2 agrega, archivo por archivo

### 3.1 Los tres recursos con FK simple

Los tres siguen el molde de la v1, pero ahora con **claves foráneas**:
```
Modelos/Docente.cs Modelos/GrupoInvestigacion.cs Modelos/Semillero.cs  
Peticiones/DocenteCrear.cs Peticiones/GrupoCrear.cs Peticiones/SemilleroCrear.cs  
Peticiones/DocenteReemplazo.cs Peticiones/GrupoReemplazo.cs Peticiones/SemilleroReemplazo.cs  
Peticiones/DocenteActualizar.cs Peticiones/GrupoActualizar.cs Peticiones/SemilleroActualizar.cs  
Repositorios/IRepositorioDocente.cs …Grupo… …Semillero…  
Repositorios/RepositorioDocenteSqlServer.cs …GrupoSqlServer.cs …SemilleroSqlServer.cs  
Servicios/IServicioDocente.cs …Grupo… …Semillero…  
Servicios/ServicioDocente.cs …Grupo… …Semillero…  
Controllers/DocenteController.cs Controllers/GrupoController.cs Controllers/SemilleroController.cs
```
> **Tres peticiones por recurso y no una, y es la lección que la v1 ya dejó:**
> `Crear` tiene todo obligatorio, `Reemplazo` también —de ahí el **422** del
> PUT— y `Actualizar` todo opcional —de ahí el **200** del PATCH con el mismo
> cuerpo—. **Una sola clase para los tres verbos haría imposible esa
> diferencia.**

**Lo único nuevo de verdad:** traducir el error de clave foránea del motor.
SqlException con el error 547 (foreign_key_violation)  
SqlException con los errores 2627 y 2601 (unique_violation)  
↓ el repositorio  
ConflictoExcepcion  
↓ el controlador  
409

### 3.2 Los 7 puentes — tablas con PK compuesta
```
Modelos/ParticipaGrupo.cs Modelos/ParticipaSemillero.cs  
Modelos/GrupoLinea.cs Modelos/SemilleroLinea.cs  
Modelos/AcLinea.cs Modelos/OdsLinea.cs  
Modelos/AaLinea.cs

Peticiones/ParticipaGrupoCrear.cs Peticiones/ParticipaSemilleroCrear.cs  
… (una por puente, sin Reemplazo ni Actualizar: NO HAY PUT NI PATCH)

Repositorios/IParticipaGrupoRepositorio.cs …  
Repositorios/RepositorioParticipaGrupoSqlServer.cs …

Servicios/IServicioParticipaGrupo.cs …  
Controllers/ParticipaGrupoController.cs …
```

**Y las rutas, que hay que mirar y no adivinar:**

| Tabla | Ruta |
|---|---|
| `participa_grupo` | `api/participa_grupo` — con guion bajo, porque el nombre de la tabla lo tiene |
| `participa_semillero` | `api/participa_semillero` |
| `grupo_linea` | `api/grupo_linea` |
| `semillero_linea` | `api/semillero_linea` |
| `ac_linea` | `api/ac_linea` |
| `ods_linea` | `api/ods_linea` |
| `aa_linea` | `api/aa_linea` |

> **Todas llevan guion bajo, porque los nombres de tabla en Investigación lo
> llevan.** Es la convención SQL trasladada a la URL, y hay que respetarla
> porque asumir otra da **404**. Se lee el `[Route]` del controlador.

**Lo que una puente necesita y nada más:**

| Operación | Comportamiento |
|---|---|
| **Listar por los DOS lados** | `/docente/{cedula}` y `/grupo/{id}` |
| **Agregar una pareja** | Repetirla → **409** |
| **Quitarla con las DOS claves** | Con una sola no se sabe cuál pareja quitar |
| **Sin PUT ni PATCH** | La fila no tiene campos editables |

### 3.3 Los 80 procedimientos almacenados

**El cambio más grande de la v2.** Las 16 tablas del módulo tienen **5 SPs cada una**:
```
db/procedimientos/  
├── sp_area_conocimiento.sql (5 SPs)  
├── sp_objetivo_desarrollo.sql (5 SPs)  
├── sp_area_aplicacion.sql (5 SPs)  
├── sp_termino_clave.sql (5 SPs)  
├── sp_universidad.sql (5 SPs)  
├── sp_linea_investigacion.sql (5 SPs)  
├── sp_docente.sql (5 SPs)  
├── sp_grupo_investigacion.sql (5 SPs)  
├── sp_semillero.sql (5 SPs)  
├── sp_participa_grupo.sql (5 SPs)  
├── sp_participa_semillero.sql (5 SPs)  
├── sp_grupo_linea.sql (5 SPs)  
├── sp_semillero_linea.sql (5 SPs)  
├── sp_ac_linea.sql (5 SPs)  
├── sp_ods_linea.sql (5 SPs)  
└── sp_aa_linea.sql (5 SPs)
```

**Nomenclatura estándar:**

| SP | Operación SQL |
|---|---|
| `sp_listar_<tabla>` | `SELECT ... WHERE activo = 1 ORDER BY ...` |
| `sp_consultar_<tabla>` | `SELECT ... WHERE pk = @pk AND activo = 1` |
| `sp_crear_<tabla>` | `INSERT` + `SELECT` de la fila recién creada |
| `sp_actualizar_<tabla>` | `UPDATE ... WHERE pk = @pk AND activo = 1` |
| `sp_eliminar_<tabla>` | `UPDATE ... SET activo = 0` (borrado lógico) |

**Ejemplo completo — `sp_listar_docente`:**

```sql
CREATE OR ALTER PROCEDURE sp_listar_docente
AS
BEGIN
    SET NOCOUNT ON;
    SELECT cedula, nombres, apellidos, genero, cargo,
           fecha_nacimiento, correo, telefono, url_cvlac,
           fecha_actualizacion, escalafon, perfil,
           cat_minciencia, conv_minciencia, nacionalidaad,
           linea_investigacion_principal, activo
    FROM docente
    WHERE activo = 1
    ORDER BY cedula;
END;
```
**Nomenclatura estándar:**

| SP | Operación SQL |
|---|---|
| `sp_listar_<tabla>` | `SELECT ... WHERE activo = 1 ORDER BY ...` |
| `sp_consultar_<tabla>` | `SELECT ... WHERE pk = @pk AND activo = 1` |
| `sp_crear_<tabla>` | `INSERT` + `SELECT` de la fila recién creada |
| `sp_actualizar_<tabla>` | `UPDATE ... WHERE pk = @pk AND activo = 1` |
| `sp_eliminar_<tabla>` | `UPDATE ... SET activo = 0` (borrado lógico) |

**Ejemplo completo — `sp_listar_docente`:**

```sql
CREATE OR ALTER PROCEDURE sp_listar_docente
AS
BEGIN
    SET NOCOUNT ON;
    SELECT cedula, nombres, apellidos, genero, cargo,
           fecha_nacimiento, correo, telefono, url_cvlac,
           fecha_actualizacion, escalafon, perfil,
           cat_minciencia, conv_minciencia, nacionalidaad,
           linea_investigacion_principal, activo
    FROM docente
    WHERE activo = 1
    ORDER BY cedula;
END;
```
**Ejemplo — `sp_crear_docente` (devuelve la fila como quedó):**
```sql
CREATE OR ALTER PROCEDURE sp_crear_docente
 @cedula INT,
 @nombres VARCHAR(60),
 @apellidos VARCHAR(60),
 @genero VARCHAR(12),
 @cargo VARCHAR(30),
 @fecha_nacimiento DATE,
 @correo VARCHAR(70),
 @telefono VARCHAR(20),
 @url_cvlac VARCHAR(128),
 @fecha_actualizacion DATE,
 @escalafon VARCHAR(45),
 @perfil VARCHAR(MAX),
 @cat_minciencia VARCHAR(45) = NULL,
 @conv_minciencia VARCHAR(45),
 @nacionalidaad VARCHAR(45),
 @linea_investigacion_principal INT = NULL
AS
BEGIN
 SET NOCOUNT ON;
 INSERT INTO docente (cedula, nombres, apellidos, genero, cargo,
 fecha_nacimiento, correo, telefono, url_cvlac, fecha_actualizacion,
 escalafon, perfil, cat_minciencia, conv_minciencia, nacionalidaad,
 linea_investigacion_principal)
 VALUES (@cedula, @nombres, @apellidos, @genero, @cargo,
 @fecha_nacimiento, @correo, @telefono, @url_cvlac, @fecha_actualizacion,
 @escalafon, @perfil, @cat_minciencia, @conv_minciencia, @nacionalidaad,
 @linea_investigacion_principal);
 -- Devuelve la fila COMO QUEDÓ GUARDADA
 SELECT * FROM docente WHERE cedula = @cedula;
END;
```
> **El procedimiento devuelve la fila COMO QUEDÓ GUARDADA**, no como la mandó  
> el formulario. Así la API responde con los valores por defecto que puso la  
> base de datos.

**Cómo se llama desde el repositorio (Dapper):**

```csharp

public async Task<List<Docente>> ObtenerTodosAsync(int limite)
{
 await using var conexion = new SqlConnection(_cadenaConexion);
 var filas = await conexion.QueryAsync<Docente>(
 "EXEC sp_listar_docente",
 commandType: CommandType.StoredProcedure);
 return filas.ToList();
}
public async Task<Docente?> ObtenerPorIdAsync(int cedula)
{
 await using var conexion = new SqlConnection(_cadenaConexion);
 return await conexion.QueryFirstOrDefaultAsync<Docente>(
 "EXEC sp_consultar_docente @Cedula",
 new { Cedula = cedula },
 commandType: CommandType.StoredProcedure);
}
public async Task CrearAsync(Docente entidad)
{
 await using var conexion = new SqlConnection(_cadenaConexion);
 await conexion.QueryFirstOrDefaultAsync<Docente>(
 "EXEC sp_crear_docente @Cedula, @Nombres, @Apellidos, ...",
 entidad,
 commandType: CommandType.StoredProcedure);
}
```
### 3.4 El disparador `total_semilleros`

**El único trigger de la v2.** Mantiene actualizado  
`grupo_investigacion.total_semilleros` sin que la API lo envíe.

```sql
-- Primero, la columna en la tabla maestra
ALTER TABLE grupo_investigacion
ADD total_semilleros INT NOT NULL DEFAULT 0;
GO
-- El disparador
CREATE OR ALTER TRIGGER trg_contar_semilleros
ON semillero
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
 SET NOCOUNT ON;
 UPDATE g
 SET g.total_semilleros = (
 SELECT COUNT(*)
 FROM semillero s
 WHERE s.grupo_investigacion = g.id AND s.activo = 1
 )
 FROM grupo_investigacion g
 WHERE g.id IN (
 SELECT grupo_investigacion FROM inserted
 UNION
 SELECT grupo_investigacion FROM deleted
 );
END;
```
> **Escucha el INSERT, el UPDATE y el DELETE.** Con borrado lógico, retirar  
> un semillero es un `UPDATE` — y un disparador que solo oiga `INSERT` y  
> `DELETE`  **no se entera**. El contador queda mal justo cuando alguien retira  
> algo, que es el caso que nadie prueba.

### 3.5 El ensamblador — lo único de la v1 que crece

`Program.cs` suma 10 recursos nuevos (docente, grupo, semillero + 7 puentes).  
**Agrupado por versión y sin un solo registro repetido:** registrar dos veces  
la misma interfaz no rompe nada —gana el último— y por eso nadie lo nota,  
pero el que lo lee no sabe cuál manda.

```csharp
// ─────────────────────────────────────────────────────────────
// Registros de la v2 (los de la v1 ya están arriba)
// ─────────────────────────────────────────────────────────────
builder.Services.AddScoped<IRepositorioDocente>(
 _ => new RepositorioDocenteSqlServer(cadenaConexion));
builder.Services.AddScoped<IRepositorioGrupo>(
 _ => new RepositorioGrupoSqlServer(cadenaConexion));
builder.Services.AddScoped<IRepositorioSemillero>(
 _ => new RepositorioSemilleroSqlServer(cadenaConexion));
// … y los 7 puentes
builder.Services.AddScoped<IServicioDocente, ServicioDocente>();
builder.Services.AddScoped<IServicioGrupo, ServicioGrupo>();
builder.Services.AddScoped<IServicioSemillero, ServicioSemillero>();
// … y los 7 puentes
```
### 3.6 Las interfaces gráficas

| Archivo | Qué enseña |
|---|---|
| **Docentes.razor** | Un desplegable opcional con «(ninguna)» → null (línea de investigación) |
| **Grupos.razor** | Un desplegable opcional (universidad) + la columna total_semilleros que se actualiza sola |
| **Semilleros.razor** | Un desplegable obligatorio (grupo) |
| **ParticipaGrupo.razor** | Puente cruda: dos desplegables, sin editar, quitar con dos claves |
| **ParticipaSemillero.razor** | La misma estructura |
| **GrupoLinea.razor, SemilleroLinea.razor** | Las otras dos puentes del mismo patrón |
| **AcLinea.razor, OdsLinea.razor, AaLinea.razor** | Las tres puentes de catálogos |
| **Universidades.razor** (modificada) | Ahora tiene el detalle embebido: al ver una universidad, muestra sus grupos |
| **LineasInvestigacion.razor** (modificada) | Ahora tiene el detalle embebido: al ver una línea, muestra sus docentes |

Un servicio del front POR RECURSO, igual que en la v1 — 10 servicios nuevos en el Program.cs del front. Un ApiService genérico sería más corto y es justamente lo que no se hace: con 16 recursos, el que lee ya no sabe qué rutas existen.

Y el nombre del archivo `.razor` ES el nombre de una clase. Un `Docente.razor` tapa el modelo Docente y no compila. De ahí que las interfaces se llamen en plural —«Docentes», «Grupos», «Semilleros»— y no como la tabla.

### 3.7 Migrar los 6 recursos de la v1 a SPs

Los 6 repositorios de la v1 (`RepositorioAreaConocimientoSqlServer.cs`, `RepositorioObjetivoDesarrolloSqlServer.cs`, `RepositorioAreaAplicacionSqlServer.cs`, `RepositorioTerminoClaveSqlServer.cs`, `RepositorioUniversidadSqlServer.cs`, `RepositorioLineaInvestigacionSqlServer.cs`) se reescriben para llamar SPs en vez de escribir SQL directo.

| Antes (v1) | Después (v2) |
|---|---|
| `SELECT TOP (@limite) ... FROM area_conocimiento WHERE activo = 1` escrito en C# | `EXEC sp_listar_area_conocimiento` |
| `INSERT INTO area_conocimiento ...` escrito en C# | `EXEC sp_crear_area_conocimiento @Id, @GranArea, ...` |
| `UPDATE area_conocimiento SET ...` escrito en C# | `EXEC sp_actualizar_area_conocimiento @Id, ...` |
| `UPDATE area_conocimiento SET activo = 0 WHERE id = @id` escrito en C# | `EXEC sp_eliminar_area_conocimiento @Id` |

Consecuencia para la regresión: los criterios de la v1 se vuelven a correr para verificar que la migración no rompió nada. Es una reescritura mecánica: los contratos HTTP no cambian, los SPs devuelven las mismas filas, y las interfaces de los repositorios se mantienen intactas.

---

## 4. Los cinco tropiezos que esta versión tiene preparados

| # | Qué pasa | Cómo se ve |
|---|---|---|
| **1** | El front deserializa el sobre a `List<T>` | La interfaz sale vacía sin un solo error. La API devuelve `{tabla, limite, total, datos[]}` — hay que entrar a `datos` |
| **2** | Dapper mapea por **NOMBRE** de columna | Una propiedad que no se llama igual que su columna llega null en silencio, con HTTP 200 y la celda en blanco. Se arregla con un alias en el SELECT del SP: `SELECT nombre AS Nombre` |
| **3** | El disparador sordo al UPDATE | Con borrado lógico, retirar un semillero es un UPDATE. Un disparador que solo oiga INSERT y DELETE no se entera |
| **4** | La cadena vacía de un desplegable opcional | `""` no es null. La anotación `[Range(1, int.MaxValue)]` o `[StringLength]` lo atrapa en la petición y responde 422 — sin ella llegaría a la base de datos y sería un 409 |
| **5** | Los desplegables cargados EN FILA | Con la API apagada, cada petición espera sus 10 segundos de timeout. Una pantalla con 3 desplegables en fila son 30 segundos en blanco antes de mostrar el aviso. Con `Task.WhenAll` son 10 |

El quinto no se encuentra leyendo: se encuentra MIDIENDO. Apareció cronometrando el criterio 18 —«apague la API y la interfaz sigue en pie»—. La interfaz sí quedaba en pie y sí mostraba su aviso: lo hacía casi medio minuto después, que para quien la usa es lo mismo que estar roto. Un criterio que se comprueba «a ojo» lo habría dado por bueno.

Los cuatro primeros fallan **EN SILENCIO**, y es lo que los hace caros. No hay excepción, no hay log: hay un dato equivocado. Por eso el cierre de la versión se hace mirando la interfaz, no solo leyendo respuestas de la API.

---

## 5. Lo que este plan deja FUERA a propósito

| Elemento | Dónde va |
|---|---|
| Token, 401, 403, hash de contraseña | v3 |
| CRUD de usuario, rol, rol_usuario | v3 |
| Consultas multitabla, tablero, marca, publicación | v4 |
| Segundo motor y la fábrica | v5 |

Adelantarlos no suma, resta. Una v2 que ya trae media sesión le quita a la v3 la mitad de su razón de ser. Si sobra tiempo, cierre bien lo de la v2 — empezando por los criterios 6, 13 y 18.