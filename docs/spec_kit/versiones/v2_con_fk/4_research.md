# Investigación y decisiones — Versión 2: las tablas con clave foránea

> **Qué es este documento:** las decisiones que se tomaron y **las
> alternativas que se descartaron, con su razón**. No es relleno: su utilidad
> aparece el día que alguien pregunte «¿y por qué no hicieron…?» — y la
> respuesta esté escrita en vez de olvidada.

---

## D-v2-1 — Enmienda al Artículo 5: la BD crece en la v2

**Contexto.** El Artículo 5 de la constitución dice:

> *"La base de datos se diseña UNA VEZ, en la fase 0... **Desde la v1 en
> adelante, la base de datos VIENE DADA al código**"*

Pero la BD de Investigación original (script `investigacion.ss.sql` que
entregó el curso) **solo traía tablas** — 19 tablas con sus PK y FK, pero
**ningún procedimiento almacenado ni disparador**. En la v1 no se notó
porque todo el SQL se escribía a mano en los repositorios.

La metodología del curso (`VERSION_2.md` §4 y §5) exige para la v2:

- **Todos los verbos de todas las tablas** pasan por procedimientos
  almacenados.
- **Al menos un disparador** funcionando y comprobable.

**Alternativas.**

| Opción | Argumento |
|---|---|
| **(a)** Dejar la BD como está y que el repositorio siga escribiendo SQL directo | No cambia nada la BD. Pero **incumple la metodología** y pierde la lección de la v2 |
| **(b)** Enmendar el Artículo 5 para permitir agregar SPs y triggers en la v2 | Cumple la metodología. Reconoce que la BD original venía incompleta |

**Decisión: (b).** La metodología del curso manda. En vez de fingir que
los SPs y triggers siempre estuvieron, se **enmienda la constitución**
formalmente por el Artículo 11.

**Consecuencias.**

- El Artículo 5 **sube de versión** (de 1.0.0 a 1.1.0).
- La v2 agrega **80 SPs y 1 trigger** al script `db/investigacion.sql`.
- Las **tablas no se tocan**: solo se agregan objetos programables.
- Los **6 repositorios de la v1 se reescriben** para llamar SPs. Los
  contratos HTTP no cambian — la arquitectura sigue igual, solo cambia
  el cuerpo del repositorio.

**Estado:** vigente.

---

## D-v2-2 — Los 5 verbos por procedimiento, no SQL en C#

**Contexto.** Las 16 tablas del módulo necesitan CRUD. ¿Se escribe el SQL
a mano en los repositorios (como en la v1) o se encapsula en SPs?

**Alternativas.**

| Opción | Argumento |
|---|---|
| **(a) SQL directo en el repositorio** | Es lo que ya hace la v1. Más fácil de leer para quien no sabe T-SQL |
| **(b) Procedimientos almacenados** ✅ | La metodología de la v2 lo exige. El SQL vive en la BD, versionado ahí |

**Decisión: (b).** Razones de fondo:

| # | Por qué |
|---|---|
| 1 | **Un solo sitio para el SQL.** Si mañana cambia el nombre de una columna, se cambia en el SP, no en 5 repositorios |
| 2 | **La BD se entrega con sus SPs** — es lo que la metodología pide. Los repositorios solo llaman |
| 3 | **Los parámetros viajan como parámetros**, sin concatenación. Es más seguro por construcción |
| 4 | **El plan de ejecución lo cachea el motor.** SQL Server puede reutilizar el plan de un SP entre llamadas, y eso es más rápido |

**Consecuencias.** Los repositorios se reducen a `EXEC sp_<algo>` con sus
parámetros. Es menos código C#, pero requiere **leer T-SQL** — que el curso
no enseñó formalmente. Se compensa con el `5_data_model.md`, que explica
qué hace cada SP.

**Estado:** vigente.

---

## D-v2-3 — Los SPs devuelven FILAS, no JSON

**Contexto.** El profe, en su ejemplo, hace que sus SPs devuelvan **JSON**
por un parámetro `OUTPUT`. ¿Copiamos ese patrón?

**Alternativas.**

| Opción | Argumento |
|---|---|
| **(a) Devolver JSON** por un `OUTPUT` | Es lo que hace el profe. Un solo valor de salida, todo junto |
| **(b) Devolver filas** con `SELECT` ✅ | Dapper mapea directo a los modelos de C#. Sin serializar/deserializar |

**Decisión: (b).** Razones:

| # | Por qué |
|---|---|
| 1 | **Dapper mapea fila→objeto por nombre.** Un `SELECT * FROM docente` se convierte en `List<Docente>` sin código adicional |
| 2 | **El repositorio no deserializa JSON.** En el modelo del profe hay que leer un `string` y hacer `JsonSerializer.Deserialize<Factura>` — un paso más, y un punto de fallo más |
| 3 | **SQL Server 2016+ tiene `FOR JSON` pero no es la forma natural** de trabajar con Dapper. La forma natural es `Query<T>` |
| 4 | **Los casos con JOIN se resuelven con JOINs en el SP**, no con JSON. `sp_listar_grupo_investigacion` puede traer el nombre de la universidad resuelto con un `LEFT JOIN` |

**Consecuencias.** Los SPs son más simples. Dapper recibe filas y las mapea
directo a los modelos.

**Nota para Investigación:** en tu módulo no hay factura maestro-detalle.
Los SPs devuelven filas simples o hacen JOINs para resolver nombres
(por ejemplo, `sp_listar_grupo_investigacion` puede traer el nombre de la
universidad resuelto).

**Estado:** vigente.

---

## D-v2-4 — El disparador: contador `total_semilleros`

**Contexto.** La metodología (`VERSION_2.md` §5) exige **al menos un
disparador**. Ofrece cinco opciones (A a E). ¿Cuál elegimos?

**Alternativas evaluadas.**

| Opción | Qué resuelve | ¿Aplica a Investigación? |
|---|---|---|
| **A** — Contador en el maestro | `grupo_investigacion.total_semilleros` se mantiene solo | ✅ **Sí, natural** para la relación grupo→semillero |
| **B** — Sello de modificación | `fecha_modificacion` en cada `UPDATE` | ⚠️ Requiere agregar columnas a todas las tablas |
| **C** — Bitácora | Copia a una tabla `bitacora` al retirar | ⚠️ Requiere tabla nueva |
| **D** — Validación cruzada | Fecha del detalle dentro del rango del maestro | ⚠️ Requiere campos de fecha relacionados |
| **E** — Estado derivado | Marcar el maestro como «con producción» al recibir el primer detalle | ⚠️ Requiere columna nueva |

**Decisión: (A).** Razones:

| # | Por qué |
|---|---|
| 1 | **Ya existe la relación maestro-detalle** `grupo_investigacion → semillero`, que es la más clara del módulo |
| 2 | **Resuelve un problema real:** saber cuántos semilleros tiene un grupo sin un `COUNT` en cada consulta |
| 3 | **Solo requiere UNA columna nueva:** `grupo_investigacion.total_semilleros INT NOT NULL DEFAULT 0` |
| 4 | **Se demuestra fácil en la interfaz:** se agrega un semillero y el contador del grupo sube **sin que la API lo envíe** |

**El disparador completo:**

```sql
ALTER TABLE grupo_investigacion
ADD total_semilleros INT NOT NULL DEFAULT 0;
GO

CREATE OR ALTER TRIGGER trg_contar_semilleros
ON semillero
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE g SET g.total_semilleros = (
        SELECT COUNT(*) FROM semillero s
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
Y ojo con esto, que es la trampa: el disparador escucha `INSERT`, `UPDATE` y `DELETE`. Con borrado lógico, retirar un semillero es un `UPDATE` sobre activo, y un disparador que solo oiga `INSERT` y `DELETE` no se entera. El contador queda mal justo cuando alguien retira algo — que es el caso que nadie prueba.

Consecuencias. La API no envía `total_semilleros` en el `POST`/`PUT`/`PATCH` de `grupo_investigacion`. Si lo enviara, habría dos fuentes de verdad y el día que no coincidan gana la que nadie revisó.

Estado: vigente.

## D-v2-5 — La clave foránea inexistente: ¿422 o 409?

Contexto. Al crear un semillero con un `grupo_investigacion` que no existe, ¿qué responde la API?

| Opción | Argumento |
|---|---|
| **422** | «El dato está mal, y el 422 es para datos malos» |
| **409** ✅ | El dato NO está mal: tiene la forma correcta. El id es un número válido. Lo que se rompe es el estado de la base de datos: esa fila no está |

Lo que decide: el 422 se reserva para lo que la petición puede rechazar sin consultar nada — un campo que falta, un número negativo, un tipo equivocado. Saber si el `grupo_investigacion` existe requiere ir a la base de datos, y eso ya es estado.

Y es la razón por la que el 409 aparece en la v2 y no antes: es la primera versión en la que una fila depende de otra. En la v1 no había nada que violar.

Estado: vigente.

## D-v2-6 — La FK opcional sin valor: ¿cadena vacía o null?

Contexto. `docente.linea_investigacion_principal` es opcional. Cuando el usuario no elige línea, ¿qué viaja en el JSON?

| Opción | Argumento |
|---|---|
| **""** (cadena vacía) | Es lo que el `<select>` de HTML manda cuando no se elige nada. Más fácil de dejar pasar |
| **null** ✅ | Es lo que la columna espera. La FK es `nullable`; `""` sería un id que no existe |

Lo que decide:

```text
""     ->  un id de cero caracteres, que NO existe  ->  409
null   ->  "este docente no tiene línea asignada"  ->  200
```

La conversión se hace en la interfaz gráfica, justo antes de enviar.

Consecuencias. La anotación del modelo de petición tiene que ser `int?` (nullable), no `int`. Y en el front, la opción «(ninguna)» del desplegable vale `null` explícitamente, no `""`.

Estado: vigente.

## D-v2-7 — La traducción de los errores del motor

Contexto. SQL Server lanza `SqlException` cuando una FK no existe o una PK se repite. Esa excepción sube por el repositorio y, si no se traduce, se convierte en un 500. Pero el error es del cliente, no del servidor.

Los errores relevantes de SQL Server:

| Error | Significado |
|---|---|
| **547** | `foreign_key_violation` — la FK no existe |
| **2627** | `unique_violation` (PRIMARY KEY) — la pareja ya existe |
| **2601** | `unique_violation` (UNIQUE INDEX) — un valor único repetido |

| Opción | Argumento |
|---|---|
| **(a)** Dejar que suba el `SqlException` | Menos código. Pero la API responde 500 y quien lo lee busca un error que no existe |
| **(b)** Traducirlo en el repositorio a `ConflictoExcepcion` ✅ | El error se convierte en 409, con el mensaje del motor en detalle |

Decisión: (b). La traducción vive en el repositorio (no en el servicio, no en el controlador):

```csharp
try 
{
    await conexion.ExecuteAsync(...);
} 
catch (SqlException ex) when (ex.Number == 547 || ex.Number == 2627 || ex.Number == 2601) 
{
    throw new ConflictoExcepcion(ex.Message);
}
```

El controlador traduce `ConflictoExcepcion` → 409.

Consecuencias. Hay que crear la excepción `ConflictoExcepcion` (nueva en la v2), análoga a `NoEncontradoExcepcion`.

Estado: vigente.

## D-v2-8 — El maestro-detalle embebido en la vista del maestro

Contexto. Tres relaciones maestro-detalle en Investigación:
- `universidad` → `grupo_investigacion`
- `grupo_investigacion` → `semillero`
- `linea_investigacion` → `docente`

¿Cómo se gestionan en el front?

| Opción | Argumento |
|---|---|
| **(a) Pantallas separadas** | Cada entidad tiene su propia pantalla. Para ver los hijos de un padre, se navega a la pantalla del hijo y se filtra |
| **(b) Detalle embebido en la vista del maestro** ✅ | Al abrir el maestro, se ven sus hijos debajo. Agregar un hijo no navega a otra pantalla |

Decisión: (b). Razones:

| # | Por qué |
|---|---|
| **1** | Es lo que pide el profe en `VERSION_2.md §3`: "al abrir un maestro, ver su detalle ahí mismo y poder agregarle renglones sin salir de la pantalla" |
| **2** | Refleja la semántica del dominio. Un semillero no existe sin su grupo; la pantalla debe reflejar eso |
| **3** | Menos clics para el usuario. Agregar 5 semilleros a un grupo no debería ser navegar 5 veces |

Estructura de la pantalla `/grupos`:

| Zona | Contenido |
|---|---|
| **Izquierda** | La lista de grupos (Grupo A, Grupo B, Grupo C…). Al hacer clic en uno, se selecciona |
| **Derecha — ficha** | Los datos del grupo seleccionado: nombre, universidad (desplegable), `total_semilleros` (solo lectura, lo pone el disparador) |
| **Derecha — detalle** | La lista de semilleros del grupo seleccionado: Semillero 1, Semillero 2, Semillero 3… |
| **Derecha — acción** | El botón `[+ Agregar semillero]`, que abre un mini-formulario en la misma pantalla |

Al hacer clic en `[+ Agregar semillero]`, aparece un mini-formulario en la misma pantalla. El usuario llena y guarda, y el hijo queda asociado al grupo sin navegar.

Consecuencias.
- Las pantallas `Universidades.razor` y `LineasInvestigacion.razor` de la v1 se modifican para agregar el detalle embebido.
- Las pantallas `Grupos.razor` y `Semilleros.razor` nacen con esa estructura.

Estado: vigente.

## D-v2-9 — El maestro-detalle en el front: un campo vista, no rutas separadas

Contexto. La pantalla de un maestro-detalle tiene tres vistas posibles: listar, ver el detalle, agregar un hijo. ¿Cómo se organizan?

| Opción | Argumento |
|---|---|
| **(a) Una ruta por vista** — `/grupos`, `/grupos/{id}`, `/grupos/{id}/nuevo-hijo` | Cada vista se puede enlazar y marcar, y el botón atrás funciona |
| **(b) Un campo vista que cambia** ✅ | La pantalla se lee de arriba abajo sin saber nada de enrutado |

Decisión: (b). La misma que el profe, por las mismas razones:

| # | Por qué |
|---|---|
| **1** | Es el mecanismo que usa el tutorial de Blazor del curso. Un ejemplo que usa algo que el tutorial no explica deja de servir como ejemplo |
| **2** | No obliga a entender `OnParametersSetAsync` ni el reuso de componentes entre rutas — conceptos que el curso no enseñó todavía |
| **3** | El tema de la v2 es que el maestro y el detalle viajen juntos, no el enrutado |

```razor
@page "/grupos"

@if (vista == "listar")     { … la tabla … }
@if (vista == "detalle")    { … maestro + detalle + agregar … }

@code {
    private string vista = "listar";
}
```

Lo que se pierde, y se acepta a sabiendas:

| Consecuencia | Descripción |
|---|---|
| `/grupos/3` no existe | Un grupo no se puede enlazar ni marcar |
| El botón «atrás» | No vuelve a la lista: saca de la pantalla |
| `F5` | Vuelve a la lista y pierde lo que se estuviera viendo |

Estado: vigente.

## D-v2-10 — El nombre del archivo .razor NO puede ser el nombre de un modelo

Contexto. En Blazor, el nombre del archivo `.razor` es el nombre de una clase C#. Un archivo `Docente.razor` genera una clase `Docente` que choca con el modelo `Docente` de `Modelos/`.

| Opción | Argumento |
|---|---|
| **(a) Nombrar el archivo como el modelo** — `Docente.razor` | Es intuitivo. Pero no compila por el choque de clases |
| **(b) Nombrar el archivo en plural o con otro nombre** ✅ | `Docentes.razor`. No choca con ningún modelo |

Decisión: (b). Los nombres de las pantallas son los que una persona usaría, no los de la tabla:

| Tabla | Modelo | Pantalla .razor |
|---|---|---|
| `docente` | `Docente` | `Docentes.razor` |
| `grupo_investigacion` | `GrupoInvestigacion` | `Grupos.razor` |
| `semillero` | `Semillero` | `Semilleros.razor` |
| `participa_grupo` | `ParticipaGrupo` | `ParticipacionesEnGrupos.razor` |
| `ac_linea` | `AcLinea` | `LineasPorArea.razor` |

Consecuencias. El menú del front también usa los nombres «de persona», no los «de tabla». `RolesPorUsuario` en lugar de `RolUsuario`.

Estado: vigente.

## D-v2-11 — Los desplegables con Task.WhenAll, no en fila

Contexto. Cada pantalla con FK tiene que cargar los desplegables al abrirse. Algunas pantallas tienen 2 o 3 desplegables. ¿Se cargan uno tras otro o todos a la vez?

| Opción | Argumento |
|---|---|
| **(a) En fila**: `await` uno tras otro | Más simple de escribir. Pero cada petición suma tiempo |
| **(b) En paralelo**: `Task.WhenAll` ✅ | Todos los desplegables se piden a la vez |

Lo que decide, y apareció midiendo: con la API apagada, cada petición espera sus 10 segundos de timeout. Una pantalla con 3 desplegables en fila son 30 segundos en blanco antes de mostrar el aviso. Con `Task.WhenAll` son 10.

Y esos 30 segundos no se ven leyendo: se ven cronometrando el criterio 18 —«apague la API y la interfaz sigue en pie»—. La interfaz sí queda en pie y sí muestra el aviso: lo hace medio minuto después, que para quien la usa es lo mismo que estar roto.

Implementación:

```csharp
protected override async Task OnInitializedAsync() 
{
    var tareaLineas = ServicioLineas.ListarAsync();
    var tareaCategorias = ServicioCategorias.ListarAsync();
    
    await Task.WhenAll(tareaLineas, tareaCategorias);
    
    lineas = tareaLineas.Result.Datos ?? new();
    categorias = tareaCategorias.Result.Datos ?? new();
}
```

Consecuencias. Los servicios del front devuelven `Task<Resultado<T>>` y hay que capturar cada resultado después del `WhenAll`.

Estado: vigente.

## D-v2-12 — Migrar los 6 recursos de la v1 a SPs

Contexto. La metodología (`VERSION_2.md §4`) exige que todos los verbos de todas las tablas pasen por procedimientos almacenados. Eso incluye las 6 tablas de la v1 (`area_conocimiento`, `objetivo_desarrollo_sostenible`, `area_aplicacion`, `termino_clave`, `universidad`, `linea_investigacion`).

| Opción | Argumento |
|---|---|
| **(a) Dejar los 6 recursos de la v1 con SQL directo** | No toca código que ya funcionaba. Menos trabajo. Pero incumple la metodología |
| **(b) Migrar los 6 recursos de la v1 a SPs** ✅ | Cumple la metodología al 100%. Uniformidad: todo el módulo pasa por SP |

Decisión: (b). Razones:

| # | Por qué |
|---|---|
| **1** | El profe lo confirmó: todas las tablas, no solo las nuevas |
| **2** | La v2 es la versión de los SPs — si dejamos 6 recursos fuera, la lección queda a medias |
| **3** | La arquitectura no cambia. El repositorio es la única capa que sabe de SQL: se reescribe su cuerpo, las interfaces siguen igual |
| **4** | Los contratos HTTP no cambian. Los SPs devuelven las mismas filas. La regresión de la v1 pasa sin tocar los controladores ni los servicios |

Lo que se pierde. Toca código que ya estaba funcionando. Pero es reescritura mecánica, y la regresión lo comprueba.

Consecuencias.
- Los 6 repositorios de la v1 se reescriben.
- La v2 pasa de 50 SPs a 80 SPs.
- Los criterios de la v1 se vuelven a correr.

Estado: vigente.

## D-v2-13 — Lo que NO se investigó, y por qué

| Elemento | Argumento / Razón |
|---|---|
| **Un ORM** | La constitución lo prohíbe: la idea es ver el SQL. No es una decisión de esta versión |
| **Paginación de verdad** (offset, cursores) | El `?limite` alcanza para los volúmenes del curso. Agregarla ahora sería anticipación |
| **Bloqueo optimista** (ETag, versión de fila) | Dos personas editando la misma fila es un problema real que el curso no plantea |
| **Un segundo motor** | Es la v5, y su valor depende de que la interfaz del repositorio ya esté probada — que es lo que esta versión hace |
| **JWT y autenticación** | La v3. Meterlo ahora sería anticipación |
