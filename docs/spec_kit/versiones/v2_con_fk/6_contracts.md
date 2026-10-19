# Contratos HTTP — Versión 2: los recursos con clave foránea

> | | |
> |---|---|
> | **La ruta** | [0_mapa_versiones.md](../0_mapa_versiones.md) |
> | **Lo anterior** | [v1](../v1_catalogos/6_contracts.md) — **sigue vigente sin un solo cambio** |
> | **La API** | `http://localhost:8070` · Swagger en `/swagger` |
> | **La interfaz gráfica** | `http://localhost:8071` |

**Aquí está solo lo NUEVO.** Las convenciones son las mismas de la v1 y no se
repiten: el sobre en los listados, los errores como
`{estado, mensaje, detalle}`, el 422 con `errores:[…]`.

> **La v2 INCLUYE la v1.** Los 6 recursos sin clave foránea siguen
> respondiendo igual, y sus criterios se vuelven a correr — eso es la
> regresión. **Lo único que cambia por dentro es el repositorio:** pasa de
> SQL directo a llamar SPs, pero el contrato HTTP es idéntico.

---

## Lo que esta versión agrega al contrato, y no estaba en la v1

| Elemento | Por qué aparece ahora |
|---|---|
| **El 409 por clave foránea** | En la v1 ninguna tabla tenía FK, así que no había forma de violarla. Ahora sí: mandar un `grupo_investigacion` que no existe es un **conflicto con el estado** de la base de datos, no un error de forma |
| **Recursos con PK compuesta** | Las 7 tablas puente (`participa_grupo`, `participa_semillero`, `grupo_linea`, `semillero_linea`, `ac_linea`, `ods_linea`, `aa_linea`). Su borrado lleva **dos** valores en la URL |
| **Un campo calculado por la base de datos** | `grupo_investigacion.total_semilleros` — lo mantiene el trigger, y **no se envía** en el POST/PUT/PATCH |

---

## A. `api/docente` — CRUD con UNA clave foránea opcional (6 endpoints)

Mismos verbos y mismos códigos que los de la v1. Lo nuevo es la FK.
```
GET /api/docente[?limite=N] → 200 {tabla:"docente", limite, total, datos:[…]}  
· 204 vacía · 400 si limite <= 0  
GET /api/docente/{cedula} → 200 {"cedula":1017245,"nombres":"Ana",…,  
"linea_investigacion_principal":3}  
· 404 si no existe  
POST /api/docente body {cedula, nombres, apellidos, genero, cargo, …,  
linea_investigacion_principal?}  
→ 200 {estado, mensaje} · 422 · 409 si la FK no existe  
PUT /api/docente/{cedula} body TODOS los campos del cuerpo — obligatorios  
→ 200 · 422 si falta cualquiera · 404  
PATCH /api/docente/{cedula} body parcial  
→ 200 · 400 si el body va vacío · 404  
DELETE /api/docente/{cedula} → 200 · 404
```

| Campo | Regla |
|---|---|
| **`cedula`** | **PK, se envía en el POST.** No es IDENTITY |
| **`cat_minciencia`** | **Opcional y nullable.** Se manda `null` cuando no aplica |
| **`linea_investigacion_principal`** | **FK opcional** → `linea_investigacion.id`. Se manda `null` si el docente no está asignado a ninguna línea |
| **Los demás campos** | Obligatorios (nombres, apellidos, correo, escalafón, perfil, etc.) |

**La pareja didáctica, en docente:** `{"nombres":"Pedro"}` → **422** en PUT
(faltan los demás campos obligatorios) y **200** en PATCH. El mismo cuerpo,
dos respuestas.

**Y el 409 de la FK:**
POST /api/docente body {"cedula":9999, …, "linea_investigacion_principal": 999}  
→ 409 {estado:409, mensaje:"…", detalle:"…violates foreign key constraint  
"FK_docente_linea"…"}


> El id 999 no existe. **No es un 422** — el cuerpo tiene la forma correcta.
> Es un **409** — la fila referenciada no está.

---

## B. `api/grupo_investigacion` — CRUD con UNA FK opcional + un campo calculado (6 endpoints)

> El id 999 no existe. **No es un 422** — el cuerpo tiene la forma correcta.
> Es un **409** — la fila referenciada no está.

---

## B. `api/grupo_investigacion` — CRUD con UNA FK opcional + un campo calculado (6 endpoints)
```
GET /api/grupo_investigacion[?limite=N] → 200 {tabla:"grupo_investigacion",  
limite, total, datos:[…]}  
GET /api/grupo_investigacion/{id} → 200 {"id":1,"nombre":"Sistemas",…,  
"universidsad":2,  
"total_semilleros":3}  
POST /api/grupo_investigacion body {id, nombre, url_gruplac, categoria,  
convocatoria, fecha_fundacion,  
universidsad?, interno, ambito}  
→ 200 · 422 · 409 si la FK no existe  
PUT /api/grupo_investigacion/{id} body TODOS los campos del cuerpo  
PATCH /api/grupo_investigacion/{id} body parcial  
DELETE /api/grupo_investigacion/{id} → 200 · 404 · 409 si tiene semilleros activos
```

| Campo | Regla |
|---|---|
| **`id`** | **PK, se envía en el POST.** No es IDENTITY |
| **`universidsad`** | **FK opcional** → `universidad.id`. Se manda `null` si el grupo no está adscrito a una universidad |
| **`total_semilleros`** | **Lo mantiene el trigger.** **NO se envía** en POST/PUT/PATCH. Aparece en los GET — es un dato de lectura |

**La lección de integridad referencial, y conviene provocarla a propósito:**
DELETE /api/grupo_investigacion/1 ← el grupo 1 tiene semilleros  
→ 409 {estado:409, mensaje:"…", detalle:"…violates foreign key constraint  
"FK_semillero_grupo"…"}

La base de datos **protege sus relaciones**, y el mensaje del motor viaja
completo en `detalle`. Esto en la v1 era imposible de provocar.

**Y el campo que la API NO puede escribir:** si el POST intenta enviar
`"total_semilleros":99`, el campo **se ignora** — el controlador no lo lee
de la petición. El valor real lo pone el trigger.

---

## C. `api/semillero` — CRUD con UNA FK OBLIGATORIA (6 endpoints)
```
GET /api/semillero[?limite=N] → 200 {tabla:"semillero", limite, total, datos:[…]}  
GET /api/semillero/{id} → 200 {"id":1,"nombre":"Semillero A",  
"fecha_fundacion":"2024-03-15",  
"grupo_investigacion":1}  
POST /api/semillero body {id, nombre, fecha_fundacion, grupo_investigacion}  
→ 200 · 422 si falta un campo · 409 si el grupo no existe  
PUT /api/semillero/{id} body TODOS los campos del cuerpo  
PATCH /api/semillero/{id} body parcial  
DELETE /api/semillero/{id} → 200 · 404
```



| Campo | Regla |
|---|---|
| **`id`** | **PK, se envía en el POST.** No es IDENTITY |
| **`nombre`** | Obligatorio |
| **`fecha_fundacion`** | Obligatoria |
| **`grupo_investigacion`** | **FK obligatoria** → `grupo_investigacion.id`. **No puede ser `null`** |
**El 409 de la FK obligatoria:**
```
POST /api/semillero body {"id":1, "nombre":"X", "fecha_fundacion":"2024-01-01",  
"grupo_investigacion": 999}  
→ 409 — el grupo 999 no existe
```


**Y el 422 de la FK obligatoria faltante:**

POST /api/semillero body {"id":1, "nombre":"X", "fecha_fundacion":"2024-01-01"}  
→ 422 — "El campo grupo_investigacion es obligatorio."



La diferencia: **422** es que **falta el campo**; **409** es que el campo llegó
pero **la fila no existe**.
---
## D. Las 7 tablas puente — PK compuesta (5 endpoints cada una)
Cada puente tiene los mismos 5 endpoints, adaptados a sus dos columnas:
| Endpoint | Qué hace |
|---|---|
| `GET /api/{puente}[?limite=N]` | Lista todas las parejas |
| `GET /api/{puente}/{lado1}/{valor1}` | Lista las parejas de ese lado |
| `GET /api/{puente}/{lado2}/{valor2}` | Lista las parejas del otro lado |
| `POST /api/{puente}` | Agrega una pareja |
| `DELETE /api/{puente}/{valor1}/{valor2}` | Quita la pareja con sus DOS claves |
**Las 7 rutas, y su primera columna:**
| Tabla | Ruta | Sus dos lados |
|---|---|---|
| `participa_grupo` | `api/participa_grupo` | `/docente/{cedula}` · `/grupo/{id}` |
| `participa_semillero` | `api/participa_semillero` | `/docente/{cedula}` · `/semillero/{id}` |
| `grupo_linea` | `api/grupo_linea` | `/grupo/{id}` · `/linea/{id}` |
| `semillero_linea` | `api/semillero_linea` | `/semillero/{id}` · `/linea/{id}` |
| `ac_linea` | `api/ac_linea` | `/linea/{id}` · `/area/{id}` |
| `ods_linea` | `api/ods_linea` | `/linea/{id}` · `/ods/{id}` |
| `aa_linea` | `api/aa_linea` | `/area_aplicacion/{id}` · `/linea/{id}` |
> **Todas las rutas llevan guion bajo**, porque los nombres de tabla en
> Investigación lo llevan (`participa_grupo`, `ac_linea`…). Es la convención
> SQL trasladada a la URL, y hay que respetarla porque asumir otra da **404**.
> Se lee el `[Route]` del controlador.
### Ejemplo completo — `api/participa_grupo`
```
GET /api/participa_grupo  
→ 200 {tabla:"participa_grupo", limite, total, datos:[  
{"docente_cedula":1017245,"grupo_investigacion_id":1,  
"rol":"investigador","fecha_inicio":"2024-01-15","fecha_fin":null},  
…]}

GET /api/participa_grupo/docente/1017245  
→ 200 los grupos en los que participa ESE docente

GET /api/participa_grupo/grupo/1  
→ 200 los docentes que participan en ESE grupo

POST /api/participa_grupo  
body {"docente_cedula":1017245,"grupo_investigacion_id":1,  
"rol":"investigador","fecha_inicio":"2024-01-15"}  
→ 200 {estado, mensaje}  
· 409 si la pareja ya existe, o si el docente o el grupo no existen

DELETE /api/participa_grupo/1017245/1  
→ 200 · 404
```


**Lo que una puente necesita y nada más:**
| Operación | Comportamiento |
|---|---|
| **Listar por los DOS lados** | Por `docente` y por `grupo`. Una puente se consulta por sus dos extremos |
| **Agregar una pareja** | Repetirla → **409**: la PK son las dos columnas juntas |
| **Quitarla con las DOS claves** | Con una sola no se sabe cuál pareja quitar |
| **Sin PUT ni PATCH** | La fila tiene `rol` y fechas, pero para cambiarlos se quita la pareja y se vuelve a crear |
> **Excepción:** las puentes `grupo_linea`, `semillero_linea`, `ac_linea`,
> `ods_linea` y `aa_linea` **no tienen campos propios** (solo las dos claves).
> Las puentes `participa_grupo` y `participa_semillero` sí tienen `rol`,
> `fecha_inicio`, `fecha_fin`.
---
## E. Diagnóstico — cambia UNA clave

GET / → 200 {"mensaje":"API Investigación — catálogos del módulo",  
"version":"v2",  
"contratos":"docs/spec_kit/versiones/v2_con_fk/6_contracts.md"}


**Lo único que cambia respecto a la v1 es `"version"`.** El resto del
diagnóstico es idéntico.

---

## F. La traducción de errores, acumulada

| Situación | Excepción interna | HTTP |
|---|---|---|
| El cuerpo no cumple las anotaciones de su petición | (la responde el framework) | **422** + `errores[]` |
| Regla de negocio (`limite <= 0`, PATCH vacío) | `ArgumentException` | **400** |
| No existe | `NoEncontradoExcepcion` | **404** |
| Clave foránea inexistente | `ConflictoExcepcion` | **409** |
| Pareja repetida en una puente | `ConflictoExcepcion` | **409** |
| Borrar un grupo con semilleros activos | `ConflictoExcepcion` | **409** |
| Base caída, lo imprevisto | `SqlException` y demás | **500** + el mensaje del motor en `detalle` |

> **El 409 es el código nuevo de la v2**, y aparece por una razón de fondo: es
> la primera versión en la que una fila **depende de otra**. En la v1 no había
> nada que violar.

---

## G. La regresión — los contratos de la v1 no cambian

Los **6 recursos de la v1** (`area_conocimiento`, `objetivo_desarrollo_sostenible`,
`area_aplicacion`, `termino_clave`, `universidad`, `linea_investigacion`)
siguen respondiendo **exactamente igual**.

| Aspecto | ¿Cambia en la v2? |
|---|---|
| Rutas | ❌ No |
| Verbos | ❌ No |
| Cuerpos de petición | ❌ No |
| Códigos de respuesta | ❌ No |
| Formatos de respuesta | ❌ No |
| **Por dentro** | ✅ El repositorio pasa de SQL directo a `EXEC sp_<tabla>`. **El comportamiento externo es idéntico** |

> **La regresión de la v1 se corre completa** al cerrar la v2: los mismos
> comandos, los mismos criterios, todos en verde. Es la prueba de que migrar
> a SPs no rompió nada.

---

## H. Estabilidad

Estos contratos **se congelan** al cerrar la v2 (commit + tag `v2`).

| | |
|---|---|
| **La v3** | Les agrega la exigencia del token: las mismas rutas, los mismos cuerpos, y **401** si no llega. No cambia una sola forma |
| **La v5** | Cambia el **motor** por configuración. Si estos endpoints respondieran distinto contra SQL Server que contra otro motor, **esa versión está mal** — es su criterio de éxito |
