# Modelo de datos — Versión 2: las 16 tablas con SPs

> **Las 19 tablas existen en la base de datos desde la v1** (Artículo 5 de la
> [constitución](../../1_constitution.md)). Lo que este documento describe es
> **lo que el código de la v2 empieza a usar**, no lo que se crea: **la v2 no
> crea ni modifica ninguna tabla.**
>
> La base de datos viene **dada** en `db/investigacion.sql`.
>
> **Y en la v2 se le agregan dos cosas, ambas documentadas en la enmienda al
> Artículo 5 (D-v2-1):**
>
> - **1 disparador** sobre `semillero` (`trg_contar_semilleros`).
> - **80 procedimientos almacenados** (5 por cada una de las **16 tablas**
>   del módulo).
>
> Los **6 repositorios de la v1** se reescriben para llamar SPs (D-v2-12).
> La arquitectura no cambia — solo el cuerpo del repositorio.

---

## 1. Las diez tablas con clave foránea

### 1.1 Las tres con FK simple

| Tabla | Clave primaria | Sus claves foráneas |
|---|---|---|
| `docente` | `cedula` **INT** | `linea_investigacion_principal` → `linea_investigacion.id` **opcional** |
| `grupo_investigacion` | `id` **INT** | `universidsad` → `universidad.id` **opcional** |
| `semillero` | `id` **INT** | `grupo_investigacion` → `grupo_investigacion.id` **obligatoria** |

### 1.2 Las siete tablas puente (PK compuesta)

| Tabla | Clave primaria compuesta | Columnas FK |
|---|---|---|
| `participa_grupo` | (`docente_cedula`, `grupo_investigacion_id`) | las dos son FK |
| `participa_semillero` | (`docente`, `semillero`) | las dos son FK |
| `grupo_linea` | (`grupo_investigacion`, `linea_investigacion`) | las dos son FK |
| `semillero_linea` | (`semillero`, `linea_investigacion`) | las dos son FK |
| `ac_linea` | (`linea_investigacion`, `area_conocimiento`) | las dos son FK |
| `ods_linea` | (`linea_investigacion`, `ods`) | las dos son FK |
| `aa_linea` | (`area_aplicacion`, `linea_investigacion`) | las dos son FK |

**Dos cosas nuevas aparecen aquí, y ninguna existía en la v1:**

| Elemento | Qué implica en el código |
|---|---|
| **La FK opcional** | El campo viaja como **`int?`** (nullable). Mandar un id inexistente → **409**; mandar `null` → 200 |
| **La clave primaria COMPUESTA** | No hay un `id` que identifique la fila: la identifican sus **dos columnas**. De ahí que el borrado lleve **dos** valores en la URL, y que **no haya PUT ni PATCH** — la fila no tiene campos propios editables |

---

## 2. El mapa de dependencias — y por qué la v1 era primero

```mermaid
flowchart LR
    subgraph V1["v1 — sin FK"]
        P[persona]
        U[universidad]
        L[linea_investigacion]
        AC[area_conocimiento]
        ODS[objetivo_desarrollo]
        AA[area_aplicacion]
    end

    subgraph V2["v2 — con FK"]
        D[docente]
        G[grupo_investigacion]
        S[semillero]
        PG[participa_grupo]
        PS[participa_semillero]
        GL[grupo_linea]
        SL[semillero_linea]
        ACL[ac_linea]
        OL[ods_linea]
        AAL[aa_linea]
    end

    L --> D
    U --> G
    G --> S
    D --> PG
    G --> PG
    D --> PS
    S --> PS
    G --> GL
    L --> GL
    S --> SL
    L --> SL
    AC --> ACL
    L --> ACL
    ODS --> OL
    L --> OL
    AA --> AAL
    L --> AAL

    classDef v1 fill:#e6f0ff,stroke:#3b6ea5
    classDef v2 fill:#fde7c8,stroke:#c07a24
    class P,U,L,AC,ODS,AA v1
    class D,G,S,PG,PS,GL,SL,ACL,OL,AAL v2
   ```
   A la izquierda, lo que no depende de nadie: las seis de la v1. A la derecha, lo que necesita que las otras existan.

Eso es el criterio del reparto, y no es arbitrario: no se puede insertar un semillero antes de que exista su grupo. La v1 construye lo que se puede llenar solo; la v2, lo que necesita a los demás.

## 3. El disparador — el contador de semilleros

El único trigger de la v2. Mantiene actualizado `grupo_investigacion.total_semilleros` sin que la API lo envíe.

### 3.1 La columna que se agrega

```sql
ALTER TABLE grupo_investigacion
ADD total_semilleros INT NOT NULL DEFAULT 0;
```

### 3.2 El disparador

```sql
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

### 3.3 Qué hace, cuándo, y por qué escucha los tres eventos

| Evento | Qué dispara el trigger | Qué hace |
|---|---|---|
| **INSERT** en semillero | Alta de un semillero nuevo | Recalcula el contador del grupo afectado |
| **UPDATE** en semillero | Edición del semillero, o retiro (borrado lógico: `activo = 0`) | Recalcula el contador |
| **DELETE** en semillero | Borrado físico (raro, pero posible) | Recalcula el contador |

Ojo con el UPDATE, que es la trampa: con borrado lógico, retirar un semillero es un `UPDATE ... SET activo = 0`. Un disparador que solo oiga INSERT y DELETE no se entera, y el contador queda mal justo cuando alguien retira algo — que es el caso que nadie prueba.

### 3.4 Tres consecuencias directas para la API

| # | Consecuencia |
|---|---|
| **1** | El cuerpo de crear un `grupo_investigacion` no lleva `total_semilleros`: lo pone el disparador |
| **2** | Tampoco lo lleva el PUT ni el PATCH. Si se enviara, habría dos fuentes de verdad para el mismo número |
| **3** | El `GET /api/grupo_investigacion` sí trae `total_semilleros` — es un dato de lectura, no de escritura |

Por qué en un disparador y no en el servicio: porque así la regla se cumple sin importar quién escriba — la API, un script de carga, alguien con `sqlcmd`. Una regla de integridad en la capa de aplicación solo protege a quien pasa por la aplicación.

---

## 4. Los 80 procedimientos que la v2 usa

5 por cada una de las 16 tablas del módulo (D-v2-2 y D-v2-3).

### 4.1 Nomenclatura estándar

| Sufijo | Operación SQL | Devuelve |
|---|---|---|
| `sp_listar_<tabla>` | `SELECT ... WHERE activo = 1 ORDER BY ...` | Filas |
| `sp_consultar_<tabla>` | `SELECT ... WHERE pk = @pk AND activo = 1` | Una fila |
| `sp_crear_<tabla>` | `INSERT + SELECT` de la fila recién creada | La fila como quedó |
| `sp_actualizar_<tabla>` | `UPDATE ... WHERE pk = @pk AND activo = 1` | La fila actualizada |
| `sp_eliminar_<tabla>` | `UPDATE ... SET activo = 0` (borrado lógico) | 1 fila afectada |

### 4.2 Los 80 SPs, agrupados por grupo de tabla

**Grupo 1 — Las 6 tablas de la v1 (30 SPs):**

| Tabla | Los 5 SPs |
|---|---|
| `area_conocimiento` | `sp_listar_area_conocimiento`, `sp_consultar_area_conocimiento`, `sp_crear_area_conocimiento`, `sp_actualizar_area_conocimiento`, `sp_eliminar_area_conocimiento` |
| `objetivo_desarrollo_sostenible` | `sp_listar_objetivo_desarrollo_sostenible`, `sp_consultar_...`, `sp_crear_...`, `sp_actualizar_...`, `sp_eliminar_...` |
| `area_aplicacion` | `sp_listar_area_aplicacion`, `sp_consultar_area_aplicacion`, `sp_crear_area_aplicacion`, `sp_actualizar_area_aplicacion`, `sp_eliminar_area_aplicacion` |
| `termino_clave` | `sp_listar_termino_clave`, `sp_consultar_termino_clave`, `sp_crear_termino_clave`, `sp_actualizar_termino_clave`, `sp_eliminar_termino_clave` |
| `universidad` | `sp_listar_universidad`, `sp_consultar_universidad`, `sp_crear_universidad`, `sp_actualizar_universidad`, `sp_eliminar_universidad` |
| `linea_investigacion` | `sp_listar_linea_investigacion`, `sp_consultar_linea_investigacion`, `sp_crear_linea_investigacion`, `sp_actualizar_linea_investigacion`, `sp_eliminar_linea_investigacion` |

**Grupo 2 — Las 10 tablas de la v2 (50 SPs):**

| Tabla | Los 5 SPs |
|---|---|
| `docente` | `sp_listar_docente`, `sp_consultar_docente`, `sp_crear_docente`, `sp_actualizar_docente`, `sp_eliminar_docente` |
| `grupo_investigacion` | `sp_listar_grupo`, `sp_consultar_grupo`, `sp_crear_grupo`, `sp_actualizar_grupo`, `sp_eliminar_grupo` |
| `semillero` | `sp_listar_semillero`, `sp_consultar_semillero`, `sp_crear_semillero`, `sp_actualizar_semillero`, `sp_eliminar_semillero` |
| `participa_grupo` | `sp_listar_participa_grupo`, `sp_consultar_...`, `sp_crear_...`, `sp_actualizar_...`, `sp_eliminar_...` |
| `participa_semillero` | (los 5 equivalentes) |
| `grupo_linea` | (los 5 equivalentes) |
| `semillero_linea` | (los 5 equivalentes) |
| `ac_linea` | (los 5 equivalentes) |
| `ods_linea` | (los 5 equivalentes) |
| `aa_linea` | (los 5 equivalentes) |

Nota sobre las puentes: aunque la puente no tenga campos propios editables, igual tiene los 5 SPs por uniformidad. `sp_actualizar_<puente>` actualiza los campos `rol`, `fecha_inicio` o `fecha_fin` cuando la tabla los tiene.

### 4.3 Ejemplo completo — sp_listar_semillero

```sql
CREATE OR ALTER PROCEDURE sp_listar_semillero
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, nombre, fecha_fundacion, grupo_investigacion, activo
    FROM semillero
    WHERE activo = 1
    ORDER BY id;
END;
```

### 4.4 Ejemplo — sp_crear_semillero (devuelve la fila como quedó)

```sql
CREATE OR ALTER PROCEDURE sp_crear_semillero
    @Id INT,
    @Nombre VARCHAR(60),
    @FechaFundacion DATE,
    @GrupoInvestigacion INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO semillero (id, nombre, fecha_fundacion, grupo_investigacion, activo)
    VALUES (@Id, @Nombre, @FechaFundacion, @GrupoInvestigacion, 1);
    
    SELECT id, nombre, fecha_fundacion, grupo_investigacion, activo
    FROM semillero
    WHERE id = @Id;
END;
```

### 4.5 Cómo se llama desde el repositorio (Dapper)

```csharp
public async Task<List<Semillero>> ObtenerTodosAsync(int limite)
{
    await using var conexion = new SqlConnection(_cadenaConexion);
    var filas = await conexion.QueryAsync<Semillero>(
        "EXEC sp_listar_semillero",
        commandType: CommandType.StoredProcedure);
    return filas.Take(limite).ToList();
}

public async Task<Semillero?> ObtenerPorIdAsync(int id)
{
    await using var conexion = new SqlConnection(_cadenaConexion);
    return await conexion.QueryFirstOrDefaultAsync<Semillero>(
        "EXEC sp_consultar_semillero @Id",
        new { Id = id },
        commandType: CommandType.StoredProcedure);
}

public async Task CrearAsync(Semillero entidad)
{
    await using var conexion = new SqlConnection(_cadenaConexion);
    await conexion.QueryFirstOrDefaultAsync<Semillero>(
        "EXEC sp_crear_semillero @Id, @Nombre, @FechaFundacion, @GrupoInvestigacion",
        entidad,
        commandType: CommandType.StoredProcedure);
}
```

Lo que el repositorio NO hace: escribir SELECT, INSERT, UPDATE ni DELETE. Solo `EXEC sp_<tabla>`.

---

## 5. Los datos sembrados

El script `db/investigacion.sql` siembra las 19 tablas, y de ahí salen los valores concretos del `7_quickstart`:

| Tabla | Filas |
|---|---|
| `area_conocimiento` | 218 |
| `objetivo_desarrollo_sostenible` | 17 |
| `area_aplicacion` | 21 |
| `termino_clave` | 0 |
| `universidad` | 6 |
| `linea_investigacion` | 0 |
| `docente` | 0 |
| `grupo_investigacion` | 0 |
| `semillero` | 0 |
| (las 7 puentes) | 0 |

---

## 6. Las restricciones, y cómo se ven desde la API

| Lo que la base de datos impide | Cómo llega al cliente |
|---|---|
| Insertar un semillero con un `grupo_investigacion` que no existe | `409` (el error 547) |
| Insertar un docente con una `linea_investigacion_principal` que no existe | `409` (el error 547) |
| Repetir una pareja en una tabla puente | `409` (los errores 2627 y 2601) |
| Borrar un `grupo_investigacion` que tiene semilleros | `409` — con el nombre de la restricción del motor en el detalle |
| Un `total_semilleros` que no cuadra | No es posible: lo mantiene el disparador |

---

## 7. Lo que la v2 NO toca de la base de datos

| Objeto | Estado en la v2 |
|---|---|
| Las 19 tablas | Intactas. Sin columnas nuevas (excepto `total_semilleros`), sin FKs nuevas, sin restricciones nuevas |
| Los datos sembrados | Intactos |
| Los 6 repositorios de la v1 | Se reescriben para llamar SPs. La arquitectura no cambia (D-v2-12) |
| `usuario`, `rol`, `rol_usuario` | Sin cambios. Su CRUD es de la v3 |

---

## 8. Resumen visual — lo que la v2 agrega a la BD

| Objeto | Antes (v1) | Después (v2) |
|---|---|---|
| Tablas | 19 | 19 (sin cambios) |
| Columnas | — | +1: `grupo_investigacion.total_semilleros` |
| Disparadores | 0 | 1: `trg_contar_semilleros` |
| Procedimientos | 0 | 80 (5 por cada una de las 16 tablas) |
| Datos sembrados | 268 filas | 268 filas (sin cambios) |
