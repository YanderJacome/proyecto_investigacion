# Especificación — Versión 2: las tablas CON clave foránea

| | |
|---|---|
| **La ruta** | [0_mapa_versiones.md](../0_mapa_versiones.md) |
| **Lo anterior** | [v1](../v1_catalogos/2_spec.md) — las 6 tablas **sin** clave foránea |
| **Lo que rige** | [1_constitution.md](../../1_constitution.md) |

**La v2 INCLUYE la v1.** Los 6 recursos de la v1 no se rompen — sus contratos siguen vigentes y sus criterios **se vuelven a correr** — eso es la regresión. **Lo único que cambia por dentro es el repositorio:** pasa de SQL directo a llamar SPs.

| Documento | Contenido |
|---|---|
| **2_spec.md** (este) | QUÉ agrega la v2 y sus criterios de aceptación |
| [3_plan.md](3_plan.md) | CÓMO: los archivos nuevos y el diseño |
| [4_research.md](4_research.md) | Las decisiones y sus alternativas |
| [5_data_model.md](5_data_model.md) | Las 16 tablas, los 80 SPs y el disparador |
| [6_contracts.md](6_contracts.md) | Los endpoints nuevos, con formatos exactos |
| [7_quickstart.md](7_quickstart.md) | Arranque, regresión y prueba de humo |
| [8_tasks.md](8_tasks.md) | El orden de construcción, por fases verificables |

---

## 1. Propósito de la v2

**Cerrar el modelo.** Con la v1 están las 6 tablas que no dependen de nadie; con la v2 llegan las **10 que sí dependen**, y entonces están las **16** del módulo de Investigación.

Y con ellas llegan **tres cosas que la v1 no podía enseñar**, porque sin claves foráneas no existen:

| | Qué aparece | Por qué la v1 no lo tenía |
|---|---|---|
| **1** | **La dependencia entre filas.** Un semillero no existe sin su grupo, y el motor lo hace cumplir | Ninguna de las 6 tablas de la v1 tenía FK: no había nada que violar |
| **2** | **La lógica que vive en la base de datos.** Los 5 verbos de las 16 tablas pasan por **procedimientos almacenados**, y un **disparador** mantiene el contador de semilleros por grupo | La v1 era SQL plano escrito en el repositorio |
| **3** | **El desplegable en vez del campo de texto.** La FK se **elige** de una lista traída de la API | Sin FK no había nada que elegir |


```mermaid
flowchart TB
    subgraph V1["Lo que ya existía (v1)"]
        C1["CONTROLADOR<br/>6 controladores"]
        S1["SERVICIO<br/>6 servicios"]
        R1["REPOSITORIO<br/>6 repositorios<br/>(se reescriben)"]
    end

    subgraph V2["Lo que agrega la v2"]
        C2["+ 10 controladores"]
        S2["+ 10 servicios"]
        R2["+ 10 repositorios<br/>(vía EXEC a SPs)"]
    end

    BD[("BASE DE DATOS<br/>19 tablas · 80 SPs · 1 disparador")]

    C1 --> S1 --> R1 --> BD
    C2 --> S2 --> R2 --> BD

    classDef viejo fill:#e6f0ff,stroke:#3b6ea5
    classDef nuevo fill:#fde7c8,stroke:#c07a24
    classDef bd fill:#e6ffe6,stroke:#3ba53b
    class C1,S1,R1 viejo
    class C2,S2,R2 nuevo
    class BD bd
```

---



## 2. Alcance

> **Qué define la v2:**  **las tablas que SÍ tienen clave foránea.** Son diez:  
> `docente`, `grupo_investigacion`, `semillero`, y las 7 tablas puente  
> (`participa_grupo`, `participa_semillero`, `grupo_linea`, `semillero_linea`,  
> `ac_linea`, `ods_linea`, `aa_linea`).
> 
> **Y la v2 también reescribe los repositorios de las 6 tablas de la v1**  
> (`area_conocimiento`, `objetivo_desarrollo_sostenible`, `area_aplicacion`,  
> `termino_clave`, `universidad`, `linea_investigacion`) para que **también**  
> usen SPs. La metodología del curso lo exige para **todas las tablas**.

**Incluye:**

-   **CRUD de `docente`**, con `linea_investigacion_principal` como FK opcional.
    
-   **CRUD de `grupo_investigacion`**, con `universidsad` como FK opcional.
    
-   **CRUD de `semillero`**, con `grupo_investigacion` como FK obligatoria.
    
-   **CRUD de las 7 tablas puente**, con lo que una puente necesita y nada más: listar por los dos lados, agregar una pareja y quitarla **con sus dos claves**.
    
-   **Los 5 verbos de las 16 tablas del módulo pasan por procedimientos almacenados.** Ningún SQL de tablas escrito a mano en el repositorio.
    
-   **Los 6 repositorios de la v1 se reescriben** para llamar SPs. Los contratos HTTP no cambian.
    
-   **Un disparador** que mantiene `grupo_investigacion.total_semilleros` actualizado sin que la API lo envíe.
    
-   **Un código HTTP nuevo: el 409.** FK inexistente, pareja repetida.
    
-   **Las interfaces gráficas de todo lo anterior**, con los desplegables cargados de la API y los **3 formularios maestro-detalle embebidos**.
    
-   El diagnóstico `/` pasa a reportar `"version": "v2"`.
    

**No incluye, y es deliberado:**

| Tema / Módulo | Estado |
|---|---|
| Token, sesión, 401 y 403 | La v3 |
| Consultas multitabla, tablero, marca, publicación | La v4 |
| Editar o borrar usuario, rol y `rol_usuario` | La v3 |

---

## 3. Requisitos funcionales

### RF1 — CRUD de docente, con una FK opcional
Los 5 endpoints del molde sobre `/api/docente`, con PK entera (`cedula`).

| Campo | Regla |
|---|---|
| `cedula` | PK, se envía en el POST. No es IDENTITY |
| `nombres`, `apellidos`, `genero`, `cargo`, `correo`, `telefono` | Obligatorios |
| `fecha_nacimiento`, `fecha_actualizacion` | Obligatorias |
| `url_cvlac`, `escalafon`, `perfil`, `conv_minciencia`, `nacionalidad` | Obligatorios |
| `cat_minciencia` | Opcional (nullable) |
| `linea_investigacion_principal` | FK opcional → `linea_investigacion.id`. Un docente puede no estar asignado todavía a una línea |

El 409 aparece aquí: mandar una `linea_investigacion_principal` que no existe → `409`.

### RF2 — CRUD de grupo_investigacion, con una FK opcional
Idéntico al molde, con PK `id` INT.

| Campo | Regla |
|---|---|
| `id` | PK, se envía en el POST. No es IDENTITY |
| `nombre`, `fecha_fundacion`, `interno`, `ambito` | Obligatorios |
| `url_gruplac`, `categoria`, `convocatoria` | Opcionales |
| `universidad` | FK opcional → `universidad.id` |
| `total_semilleros` | Lo mantiene el disparador. No se envía en POST/PUT/PATCH |

### RF3 — CRUD de semillero, con una FK OBLIGATORIA

| Campo | Regla |
|---|---|
| `id` | PK, se envía en el POST |
| `nombre`, `fecha_fundacion` | Obligatorios |
| `grupo_investigacion` | FK obligatoria → `grupo_investigacion.id` |

La prueba de integridad referencial: borrar un `grupo_investigacion` que ya tiene semilleros → `409` con el nombre de la restricción del motor en detalle.

### RF4 — Las 7 tablas puente, con lo que una puente necesita
`participa_grupo`, `participa_semillero`, `grupo_linea`, `semillero_linea`, `ac_linea`, `ods_linea`, `aa_linea`.
Todas tienen clave primaria compuesta y campos propios mínimos (algunas tienen rol, fecha_inicio, fecha_fin).

| Operación | Comportamiento |
|---|---|
| Listar por los DOS lados | `/docente/{cedula}` y `/grupo/{id}`, por ejemplo |
| Agregar una pareja | Repetirla → `409`: la PK son las dos columnas juntas |
| Quitarla con las DOS claves | Con una sola no se sabe cuál pareja quitar |
| Sin PUT ni PATCH | La fila no tiene campos propios editables |

### RF5 — Los 5 verbos por procedimiento almacenado
Las 16 tablas del módulo (6 de la v1 + 10 de la v2) tienen 5 SPs cada una:

| SP | Operación SQL |
|---|---|
| `sp_listar_<tabla>` | `SELECT ... WHERE activo = 1 ORDER BY ...` |
| `sp_consultar_<tabla>` | `SELECT ... WHERE pk = @pk AND activo = 1` |
| `sp_crear_<tabla>` | `INSERT + SELECT` de la fila recién creada |
| `sp_actualizar_<tabla>` | `UPDATE ... WHERE pk = @pk AND activo = 1` |
| `sp_eliminar_<tabla>` | `UPDATE ... SET activo = 0` (borrado lógico) |

Los SPs devuelven filas (`SELECT` tradicional). Dapper las mapea directo.
Total: 80 SPs.

Y los 6 repositorios de la v1 se reescriben para llamar SPs. Es una reescritura mecánica: el repositorio es la única capa que sabe de SQL, y las interfaces no cambian. Los contratos HTTP tampoco.

### RF6 — El disparador total_semilleros
`grupo_investigacion.total_semilleros` se actualiza solo cada vez que se inserta, actualiza o elimina un semillero.
El disparador escucha `INSERT`, `UPDATE` y `DELETE` (importante: con borrado lógico, retirar un semillero es un `UPDATE`, y un disparador que solo oiga `INSERT` y `DELETE` no se entera).

```sql
CREATE TRIGGER trg_contar_semilleros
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


### RF7 — Los contratos de la v1 no cambian

Los contratos de los 6 recursos de la v1 siguen cumpliéndose al pie de la  
letra. **Lo único que cambia es `"version": "v2"`** en el diagnóstico. Por  
dentro, los repositorios pasan de SQL directo a llamar SPs, pero el  
comportamiento externo es idéntico.

### RF8 — La FK es un DESPLEGABLE, no un campo de texto

Una interfaz gráfica por recurso, y en cada una la FK se **elige** de una  
lista que la interfaz **pide a la API al abrirse**.

| Acción | Comportamiento |
|---|---|
| Qué hace | Al cargar, pide el catálogo del recurso referenciado y llena el desplegable |
| Qué NO hace | Pedirle a la persona que escriba la cédula o el id |
| Qué se revisa | Que muestre el nombre y mande el id/cédula |
| El campo opcional | Lleva una opción «(ninguna)», y lo que viaja es `null` — no cadena vacía |

### RF9 — El maestro-detalle embebido (3 casos)
**Tres pantallas de maestro muestran su detalle en la misma vista**, con la opción de agregar hijos sin salir:

| Maestro | Detalle | Ruta |
|---|---|---|
| `universidad` (v1) | `grupo_investigacion` (v2) | `/universidades` |
| `grupo_investigacion` (v2) | `semillero` (v2) | `/grupos` |
| `linea_investigacion` (v1) | `docente` (v2) | `/lineas-investigacion` |

**Cómo funciona (misma vista):**

| Parte | Qué lleva |
|---|---|
| **El maestro** | La ficha del maestro arriba (con sus campos) |
| **El detalle** | Una tabla debajo con los hijos activos |
| **El agregar** | Un botón «+ Agregar hijo» que abre un formulario en la misma pantalla |
| **El guardar** | **UN solo envío** cuando se agrega el hijo (el maestro ya existe) |

**Reglas de la vista:**
1. Al seleccionar un maestro de la lista, se ven sus hijos.
2. Agregar un hijo no navega a otra pantalla.
3. El hijo siempre lleva la FK del maestro (se rellena automáticamente).

---


## 4. Requisitos no funcionales

-   **RNF1 — Los de la v1 siguen todos:** capas estrictas, sin ORM, SQL parametrizado, `async`, errores uniformes.
    
-   **RNF2 — La lógica de conteo NO se duplica en C#.** El total de semilleros lo mantiene el disparador. Si un número sale mal, el error está en la base de datos.
    
-   **RNF3 — Los errores de la base de datos también son contrato.** El repositorio traduce los errores del motor (547 = FK violada, 2627 = PK duplicada) a `ConflictoExcepcion` → **409**.
    
-   **RNF4 — Sin anticipación.** Ni fábricas, ni motores nuevos, ni token.

---

## 5. Criterios de aceptación

### La API

| # | Criterio |
|---|---|
| **1** | **Regresión:** `docker compose up -d --build` —un comando— y la prueba de humo de la v1 pasa completa, con lo único cambiado siendo `"version":"v2"` |
| **2** | `docente`, los 5 verbos, y la pareja didáctica: el mismo cuerpo da `422` en PUT y `200` en PATCH |
| **3** | El 409 de la FK: crear un semillero con un `grupo_investigacion` inexistente → `409` |
| **4** | `grupo_investigacion` y `semillero`, los 5 verbos; borrar un grupo con semilleros → `409` con el nombre de la restricción |
| **5** | El 409 de la pareja repetida: agregar la misma pareja dos veces en `participa_grupo` → `409` |
| **6** | El disparador trabaja: anotar `total_semilleros` de un grupo → agregar 3 semilleros → el contador sube a 3. Retirar uno → baja a 2. La API no envió el total |
| **7** | Las puentes: listar por los dos lados · agregar pareja → `200` · repetirla → `409` · quitarla con las dos claves → `200` |
| **8** | Los SPs: `grep -c "SELECT\|INSERT\|UPDATE\|DELETE" Repositorio*.cs` → 0 en los 16 recursos (todos usan `EXEC sp_<algo>`) |
| **9** | La FK opcional acepta `null`: crear un docente sin línea → `200`; crear un semillero sin grupo → `422` (FK obligatoria) |
| **10** | Prueba de capas: `dotnet run --project pruebas` ejercita los servicios con repositorios falsos sin SQL Server |

### Las interfaces gráficas — la versión no está cerrada sin estos

| # | Qué hacer | Qué tiene que pasar |
|---|---|---|
| **11** | Abrir `/docentes` | El desplegable de línea está lleno. Si está vacío, la interfaz no pidió el catálogo |
| **12** | Mirar lo que viaja al crear un docente | Se ve «Ciencias Naturales» y en el JSON va el id |
| **13** | En `/grupos`, abrir un grupo: **agregar 3 semilleros, retirar 1** | **Llegan 2**. Si llegan 3, la operación no es atómica |
| **14** | Mirar el JSON que sale al agregar un semillero | No lleva `total_semilleros` |
| **15** | Abrir `/lineas-investigacion`, seleccionar una línea | Muestra sus docentes en la misma vista |
| **16** | En `/participa-grupo`: crear una pareja con dos desplegables | Un solo envío, con la cédula y el id del grupo |
| **17** | Repetir la misma pareja | `409` con mensaje en castellano |
| **18** | Apagar la API y recargar cualquier interfaz | Sigue en pie, con su aviso, el menú intacto y cero filas. No una página de error del navegador |


> **El 13 y el 18 son los que no se pueden simular.** Los otros se pueden  
> aparentar con una interfaz bien dibujada. Esos dos, no.

## 6. Definición de TERMINADA

1.  Los **18** criterios en verde, verificados con [7_quickstart.md](https://7_quickstart.md/).
    
2.  La **regresión** de la v1 pasa.
    
3.  [9_checklist.md](https://9_checklist.md/) firmado **antes** de la primera línea de código.
    
4.  Commit y **tag `v2`** en `main`.
    

## 7. Clarificaciones

> **Qué es esta sección:** el registro de las ambigüedades detectadas **antes**  
> de planear, con la respuesta que se acordó **y su razón**. Es la compuerta 1  
> del método: mientras quede un `[NECESITA ACLARACIÓN: …]` arriba, esta versión  
> no pasa a la planeación.

| # | La pregunta | La respuesta, con su razón | Dónde quedó |
|---|---|---|---|
| **C1** | La FK inexistente, ¿422 o 409? | `409`. El dato tiene la forma correcta y lo que se rompe es el estado de la base de datos. El 422 se reserva para el cuerpo mal formado | RF1 · RF2 · RF3 |
| **C2** | La FK opcional sin valor, ¿cadena vacía o null? | `null`. La columna es nullable; `""` sería un id que no existe, y daría `409` | RF1 · RF8 |
| **C3** | ¿Los 6 recursos de la v1 también se migran a SPs? | Sí. En la v2 las 16 tablas pasan por SP. Los 6 repositorios de la v1 se reescriben para llamar SPs. Los contratos HTTP no cambian | §2 Alcance · RF5 |
| **C4** | ¿El disparador escucha el UPDATE? | Sí, obligatorio. Con borrado lógico, retirar un hijo es un `UPDATE` | RF6 |
| **C5** | ¿Cuántos SPs son en total? | 80 (16 tablas × 5 verbos) | RF5 |
| **C6** | ¿Los SPs devuelven JSON o filas? | Filas. Es más simple, Dapper las mapea directo | RF5 |
| **C7** | ¿Los maestro-detalle están en pantalla aparte? | No. Embebidos en la vista del maestro | RF9 |
| **C8** | ¿`total_semilleros` se envía en el POST? | No. Lo pone el disparador | RF6 · RF9 |
| **C9** | ¿El CREATE TRIGGER modifica la BD (contradice Art. 5)? | Sí, y se enmienda el Artículo 5. La metodología del curso lo exige | Enmienda en `1_constitution.md` |
| **C10** | ¿Los SPs también modifican la BD? | Sí, y también está en la enmienda. La lógica de datos vive en la BD, no en C# | Enmienda en `1_constitution.md` |