# Versión 2 con IA — Guía para construirla

> **La versión de la clave foránea.** Y con ella llegan tres cosas que la v1 no
> tenía: un código HTTP nuevo —el **409**—, un control nuevo en la interfaz —el
> **desplegable**— y **el CRUD por procedimientos almacenados** —los 80 SPs y
> el trigger del contador—.
>
> **Y una cuarta, que la v2 del profe no tenía:** los 6 repositorios de la v1
> **se reescriben** para llamar SPs, sin cambiar los contratos HTTP (D-v2-12).

---

## 1. Tu camino: chat web

| | |
|---|---|
| **Herramienta** | Gemini, DeepSeek, ChatGPT, Claude (el que uses) |
| **¿Cómo conoce la spec?** | Le **subes los 9 archivos** de la v2, uno por uno |
| **¿Quién escribe los archivos?** | Tú pegas lo que la IA propone |
| **¿Quién ejecuta?** | Tú, y pegas la salida |
| **Tu papel** | Operador: pegar, ejecutar y reportar |
| **Riesgo típico** | La IA pierde el contexto en chats largos, o propone cosas que la spec no pide |

---

## 2. Qué subirle a la IA: los 9 archivos de la v2

| # | Archivo |
|---|---|
| 1 | `1_constitution.md` — **con la enmienda al Artículo 5** |
| 2 | `2_spec.md` |
| 3 | `3_plan.md` |
| 4 | `4_research.md` |
| 5 | `5_data_model.md` |
| 6 | `6_contracts.md` |
| 7 | `7_quickstart.md` |
| 8 | `8_tasks.md` |
| 9 | `9_checklist.md` — **solo si lo firmaste; si no, no lo subas** |

> **No subas nada más.** El `0_mapa_versiones.md` le revelaría lo que viene, y
> la regla es que la v2 no anticipa.
>
> **Y ojo con el `db/investigacion.sql`:** ese **no se sube** ni se genera. La
> base de datos viene dada — la IA solo la usa, no la escribe. **Excepto el
> bloque de los 80 SPs y el trigger, que sí se escriben en la v2** (Fase 1 del
> `8_tasks.md`). Ahí la IA sí te ayuda a escribirlos, y ese SQL sí se sube al
> chat.

---

## 3. El prompt (cópialo tal cual como PRIMER mensaje)

```text
Actúa como mi asistente de programación para construir la VERSIÓN 2 de un
proyecto universitario que YA TIENE una VERSIÓN 1 funcionando. Te adjunto 9
documentos: la constitución del proyecto (con una enmienda al Artículo 5) y
el spec kit de la v2 (spec, plan, research con las decisiones, modelo de
datos, contratos, quickstart, tareas y checklist).

El proyecto es C# sobre ASP.NET Core (.NET 10) + SQL Server 2022, con Dapper
y el SQL a la vista — así lo fija 3_plan.md. Si en tu respuesta aparece OTRO
lenguaje, framework u ORM (Entity Framework), significa que no leíste los
adjuntos: detente y dímelo en vez de continuar.

CONTEXTO IMPORTANTE DE LA v2:

1. La v1 ya está construida: tiene CRUD de 6 tablas SIN clave foránea
   (`area_conocimiento`, `objetivo_desarrollo_sostenible`, `area_aplicacion`,
   `termino_clave`, `universidad`, `linea_investigacion`), con sus
   repositorios escribiendo SQL DIRECTO en C#.

2. La v2 trae DOS cambios grandes:
   a. Reescribir los 6 repositorios de la v1 para que llamen SPs en vez de
      escribir SQL directo — SIN cambiar los contratos HTTP ni las interfaces.
   b. Agregar CRUD completo de las 10 tablas CON clave foránea:
      `docente`, `grupo_investigacion`, `semillero`, y las 7 tablas puente
      (`participa_grupo`, `participa_semillero`, `grupo_linea`,
      `semillero_linea`, `ac_linea`, `ods_linea`, `aa_linea`).

3. En total se escriben **80 procedimientos almacenados** (16 tablas × 5
   verbos) y **1 disparador** (`trg_contar_semilleros`).

REGLAS DE TRABAJO (no negociables):

1. La especificación manda. No agregues NADA que los documentos no pidan:
   ni paquetes extra, ni Entity Framework, ni tablas de más, ni "mejoras"
   de tu cosecha. Si crees que falta algo, o si un documento admite dos
   lecturas, PREGÚNTAME antes: no lo resuelvas por tu cuenta ni "asumas"
   nada. Yo anotaré la respuesta en la sección de Clarificaciones de mi
   2_spec.md.

2. Vamos a seguir 8_tasks.md FASE POR FASE, en orden. En cada fase:
   a. Me explicas en 3-5 líneas qué vamos a hacer y por qué.
   b. Me entregas los archivos DE A UNO: primero la ruta exacta y el
      contenido COMPLETO de UN solo archivo, con los comentarios en
      español que exige la constitución: explican POR QUÉ está hecho así,
      no qué hace cada palabra del lenguaje. Esperas mi "listo" y solo
      entonces me das el siguiente.
   c. Al cerrar la fase me dices su comando de verificación y qué salida
      esperar.
   NOTA: la estructura de carpetas y los archivos vacíos YA EXISTEN en mi
   proyecto — no me des comandos para crearlos; tu trabajo es dictarme el
   CONTENIDO de cada archivo.

3. Los errores NO nos frenan. Si te pego un error, lo diagnosticas y me das
   el archivo completo corregido; si no sale rápido, seguimos con las fases
   siguientes y lo retomamos al final. Al terminar todas las fases me guías
   para correr el smoke test de 7_quickstart.md y corregimos juntos todo lo
   que salga.

4. La base de datos YA VIENE DADA en db/investigacion.sql + db/init.sh.
   EXCEPCIÓN de la v2: en la Fase 1 agregamos los 80 SPs y el trigger
   `trg_contar_semilleros` al script. Esos SÍ los escribimos juntos. Fuera
   de eso, no toques el esquema.

5. Los repositorios de la v2 SOLO hacen `EXEC sp_<tabla> @Param = @Valor`.
   NUNCA escriben SELECT, INSERT, UPDATE ni DELETE a mano. Si tu código
   tiene un SELECT en un repositorio, está mal.

6. Los SPs devuelven FILAS (SELECT tradicional), no JSON. Dapper las mapea
   directo con `QueryAsync<T>`.

7. La FK inexistente responde **409**, no 422. El repositorio traduce los
   errores del motor (`547` = FK violada, `2627` y `2601` = PK duplicada)
   a una excepción `ConflictoExcepcion`, y el controlador la convierte en
   409. El 422 se reserva para el cuerpo mal formado.

8. El disparador `trg_contar_semilleros` escucha INSERT, UPDATE **y**
   DELETE. Con borrado lógico, retirar un semillero es un UPDATE — y si el
   disparador no lo escucha, el contador queda mal.

9. Las 7 tablas puente tienen PK compuesta y **NO tienen PUT ni PATCH** —
   la fila existe o no existe. El DELETE lleva las dos claves en la URL.
   Todas las rutas de las puentes llevan **guion bajo** (`api/participa_grupo`,
   `api/ac_linea`).

10. La v1 no se rompe: sus contratos HTTP siguen iguales. Los 6 repositorios
    se reescriben por dentro, pero las interfaces, los servicios y los
    controladores NO cambian.

11. El CRUD del front incluye 3 maestro-detalle EMBEBIDOS:
    - `/universidades` → sus `grupo_investigacion`
    - `/grupos` → sus `semillero`
    - `/lineas-investigacion` → sus `docente`
    Al seleccionar un maestro, se ven sus hijos en la misma vista, y se
    agrega un hijo sin navegar.

12. El front carga los desplegables con `Task.WhenAll`, nunca en fila. Con
    la API apagada, 3 desplegables en fila son 30 segundos en blanco; con
    `Task.WhenAll` son 10.

13. Todo en español: nombres, comentarios y mensajes. Trabajo en Windows con
    VS Code y PowerShell. La API publica el puerto 8070 y el front el 8071.

14. En PowerShell, los `curl.exe` con body JSON necesitan el stop-parsing
    symbol `--%` antes de los argumentos. Dame los comandos así:
    `curl.exe --% -X POST http://localhost:8070/api/docente -H "Content-Type: application/json" -d "{\"cedula\":1,...}"`

Al final, la versión 2 está TERMINADA solo cuando pasan los 18 criterios de
2_spec.md, verificados con el smoke test de 7_quickstart.md.

Empieza: resume en máximo 10 líneas qué vamos a construir (para confirmar
que entendiste el alcance) y luego arranca con la Fase 1.
```
## 4. El método de la conversación

1. Pegue primero, ejecute cuando quiera. Lo obligatorio es pegar cada archivo en su ruta y responder "listo". Las verificaciones de cada fase puede correrlas en el momento o dejarlas para el final.
2. No se quede varado. Si algo falla y no sale rápido, anótelo, siga con las fases siguientes y retómelo al final: muchos errores desaparecen cuando el sistema está completo.
3. El punto de control real es el smoke test de `7_quickstart.md`, corrido por usted.
4. Si la primera respuesta llega en otro lenguaje, la IA no leyó los adjuntos: cierre ese chat, verifique que los 9 cargaron y empiece de nuevo.
5. Si la IA ASUME algo que la spec no dice, párela. Lo va a mencionar de pasada —"asumo que el borrado es físico", "por defecto uso JSON"— y ahí está el peligro, porque suena a detalle y es una ambigüedad de la especificación. Decida usted y anote la respuesta en la sección 7 de `2_spec.md` (Clarificaciones), no solo en el chat. El chat se cierra; la spec queda.

---

## 5. Lo que la IA rompe primero, en esta versión

Con 80 SPs, un trigger y 6 repositorios reescritos, estos son los tropiezos más probables:

| # | Qué | Por qué pasa | 
| ----- | ----- | ----- | 
| **1** | Escribe SQL directo en los repositorios | Está entrenada para eso. La regla es `EXEC sp_<tabla>` y nada más | 
| **2** | Hace que los SPs devuelven JSON | Es lo que hace el profe en su ejemplo. En tu spec (D-v2-3) devuelven filas | 
| **3** | Olvida el EXEC en el CommandType | Sin `commandType: CommandType.StoredProcedure`, Dapper manda el texto como SQL suelto y falla | 
| **4** | No traduce el 547/2627 | Deja que el `SqlException` suba como 500. La spec exige 409 | 
| **5** | Olvida el UPDATE en el trigger | Con borrado lógico, retirar es un UPDATE. El trigger que solo oye INSERT y DELETE no se entera | 
| **6** | Mete PUT y PATCH en las puentes | No existen. Una pareja existe o no existe | 
| **7** | Usa `api/participa-grupo` con guion | La ruta es `api/participa_grupo` — con guion bajo, como el nombre de la tabla | 
| **8** | Se le olvida el `Task.WhenAll` | Carga los desplegables en fila y el criterio 18 tarda 30 segundos | 
| **9** | Se le olvida que la v1 se reescribe | Reescribe los repositorios de la v1 o no los toca — pero la Fase 2 exige que los reescriba | 
| **10** | Reescribe las interfaces de la v1 | No debe — las interfaces no cambian, solo el cuerpo del repositorio | 

Si la IA propone otra cosa, no está mejorando: está ignorando la spec. Párela y muéstrele el documento donde dice lo contrario.

---

## 6. Lo que NINGÚN camino sube a la IA

| No se sube | Por qué | 
| ----- | ----- | 
| `0_mapa_versiones.md` | Le revelaría lo que viene; la v2 no anticipa | 
| El `db/investigacion.sql` completo | Es artefacto dado. Solo se sube el bloque de los 80 SPs + el trigger de la Fase 1 | 
| Nada del proyecto del profe | Su BD es de otro módulo (`bdfacturas`), no de Investigación | 

---

## 7. Cuándo está terminada la versión

| Qué se comprueba | Cómo | 
| ----- | ----- | 
| La regresión de la v1 | Los 6 recursos sin FK siguen respondiendo igual | 
| Los 6 repositorios de la v1 migrados | `grep` de SQL directo → 0 | 
| Los 80 SPs existen | `sys.procedures` → 80 | 
| El trigger existe | `sys.triggers` → 1 fila | 
| El 409 de FK inexistente | `POST /api/semillero` con `grupo_investigacion: 99999` | 
| El 409 de pareja repetida | `POST /api/participa_grupo` dos veces con lo mismo | 
| El 409 de grupo con semilleros | `DELETE /api/grupo_investigacion/1` | 
| El trigger funciona | Anotar `total_semilleros` → crear 3 semilleros → sube a 3. Retirar 1 → baja a 2 | 
| El maestro-detalle embebido | Abrir `/grupos`, agregar un semillero sin navegar | 
| El desplegable opcional | Crear un docente sin línea (`linea_investigacion_principal: null`) | 
| La prueba de capas | `dotnet run --project pruebas` sin SQL Server | 

La prueba del trigger es la que más se olvida. Si el contador no baja al retirar un semillero, el trigger no está escuchando el UPDATE — y esa es la trampa que el `2_spec.md` advierte.

Y la regresión no es burocracia: este proyecto es acumulativo. Una versión que rompe la anterior no está terminada, está cambiada.

Con todo eso en verde y el `9_checklist.md` marcado por una persona:

```
git tag -a v2 -m "Version 2: las tablas con clave foranea"
git push origin v2

```

---

## 8. Los tres errores que la IA comete más seguido con EXEC en Dapper

Este bloque es específico de esta versión. Guárdalo:

### 8.1 — El commandType no es opcional
❌ Mal:
```
var filas = await conexion.QueryAsync<Docente>(
    "EXEC sp_listar_docente");   // ← Dapper lo manda como SQL suelto

```
✅ Bien:
```
var filas = await conexion.QueryAsync<Docente>(
    "sp_listar_docente",
    commandType: CommandType.StoredProcedure);

```
Cuando usas `CommandType.StoredProcedure`, NO escribes `EXEC`. Dapper lo sabe por el tipo de comando.

### 8.2 — Los parámetros van SIN arroba en la propiedad
✅ Bien:
```
await conexion.QueryFirstOrDefaultAsync<Docente>(
    "sp_consultar_docente",
    new { Cedula = 1017245 },   // ← propiedad `Cedula`, sin @
    commandType: CommandType.StoredProcedure);

```
Y dentro del SP, el parámetro es `@Cedula`. Dapper mapea la propiedad `Cedula` al parámetro `@Cedula` por nombre.

### 8.3 — El SELECT del SP tiene que devolver las columnas con el nombre del modelo
❌ Mal: el SP hace `SELECT gran_area, area FROM ...` pero el modelo tiene `GranArea`, `Area`. Dapper no convierte `snake_case` a `PascalCase` solo.

✅ Bien: en el SP, usa alias:
```
SELECT gran_area AS GranArea, area AS Area 
FROM area_conocimiento

```
O en la cadena de conexión, configurar `DefaultTypeMap.MatchNamesWithUnderscores = true`.

Este es el tropiezo #2 de la lista, y falla en silencio: HTTP 200, celda vacía, sin log. Por eso el `3_plan.md §4` lo llama "el error más caro de la v2".

---

## 9. Cómo se defiende esto en la sustentación

La interpretabilidad se califica desde esta versión: 4 de los 20 puntos. En voz alta, presencial, sobre un archivo que el profesor abre al azar.

Las cuatro preguntas que vas a recibir, y cómo responderlas:

| Respuesta corta | Contenido | 
| ----- | ----- | 
| **¿Qué hace?** | Cuenta el archivo de arriba a abajo. Empieza por el nombre y para qué sirve | 
| **¿Por qué así?** | "Porque la spec dice X, y la alternativa era Y. Elegimos X porque Z" — nunca "porque lo dijo la IA" | 
| **¿Qué pasa si falla?** | "Si la FK no existe, el 547 del motor se traduce a `ConflictoExcepcion` en el repositorio, y el controlador responde 409" | 
| **¿Qué cambiarías?** | "Si mañana hay que agregar un campo, se toca aquí y aquí" — señala los archivos | 

Y sobre el código generado con IA, te van a preguntar: *«¿Por qué confías en que este código está bien?»* — la respuesta correcta es *"porque lo leí, y esto, esto y esto lo comprobé corriendo el smoke test. Lo que no entendía se lo pregunté a la IA hasta que lo entendí."*

No hay respuesta correcta si no leíste el archivo. Este es el criterio que no se puede delegar.

---

## 10. Checklist del camino

- [ ] Tengo los 9 documentos del spec kit de la v2
- [ ] Tengo la enmienda al Artículo 5 aplicada en `1_constitution.md`
- [ ] Tengo el `9_checklist.md` firmado (por mí)
- [ ] Abrí el chat, subí los 9 documentos y pegué el prompt
- [ ] La IA confirmó el alcance en ≤ 10 líneas
- [ ] Arrancamos por la Fase 1 (los 80 SPs + el trigger)
- [ ] Voy a leer cada archivo que la IA me entregue antes de pegarlo
- [ ] Anotaré en `2_spec.md` cualquier suposición que la IA haga
