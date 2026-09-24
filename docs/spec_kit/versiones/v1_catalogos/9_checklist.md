# Lista de chequeo de requisitos — Versión 1: Catálogos del módulo Investigación

> **La compuerta 3** del método. Esta lista revisa **la ESPECIFICACIÓN, no
> el código**: se pasa cuando los documentos 2 a 8 están escritos y ANTES
> de programar la primera línea.

## Cómo se usa

- **Las casillas las marca una persona.** Una IA puede ayudar a evaluar,
  pero no puede auto-aprobarse: quien firma responde por la versión.
- Se marca `[x]` solo cuando el criterio se cumple **hoy, en el
  documento** — no "cuando lo arregle".
- **Con una sola casilla en rojo no se escribe código.**
- En equipo: cada quien revisa con la lista la parte que escribió otro.

---

## A. Claridad

- [x] Ningún requisito usa palabras sin definir (*rápido, amigable,
      correcto, adecuado*).
- [x] No queda ningún `[NECESITA ACLARACIÓN: …]` sin resolver en la
      sección 6 de [2_spec.md](2_spec.md).
- [x] Cada RF explica UNA cosa.
- [x] Los RF no mencionan Dapper, SQL Server ni nombres de clase: el QUÉ
      está separado del CÓMO.
- [x] Las **10 clarificaciones (C1 a C10)** están respondidas y con su razón.

## B. Medible

- [x] Los **11 criterios** dicen un valor concreto para las 6 tablas:
      218, 17, 21, 0, 6, 0 filas; y los códigos 200, 204, 400, 404, 422,
      500.
- [x] Cada criterio tiene su comando en [7_quickstart.md](7_quickstart.md),
      **con el mismo número**.
- [x] Los errores están dichos por su número, no como "responde con error".
- [x] El contraste `PUT` 422 vs `PATCH` 200 está escrito como criterio.
- [x] El borrado lógico es **verificable en cada tabla**: el criterio 5
      comprueba que el total vuelve al valor inicial y que la fila sigue
      con `activo = 0`.

## C. Completitud

- [x] Los 7 RF cubren los 5 verbos, el listado con límite y el
      diagnóstico **para las 6 tablas**.
- [x] [2_spec.md](2_spec.md) tiene su **NO incluye** explícito, y ahí están
      las FK, el JWT y la reactivación.
- [x] Cada uno de los **42 endpoints** (7 por tabla) de
      [6_contracts.md](6_contracts.md) documenta sus desenlaces de
      **ERROR**, no solo el feliz.
- [x] [5_data_model.md](5_data_model.md) trae los datos exactos de los que
      dependen los comandos: las **6 tablas** con sus columnas, tipos y
      semillas.
- [x] Cada decisión de [4_research.md](4_research.md) tiene su alternativa
      descartada (**D-v1-1 a D-v1-11**, once decisiones).
- [x] **`linea_investigacion` tiene su decisión propia** (D-v1-11) por ser
      IDENTITY: el POST no envía el `id`.
- [x] **`termino_clave` está marcada** como PK de texto, no numérica
      (C1).

## D. Coherencia

- [x] Todo RF aparece en los contratos **para las 6 tablas**.
- [x] Todo contrato tiene una tarea que lo construye en
      [8_tasks.md](8_tasks.md).
- [x] Los ejemplos de los contratos usan datos que existen (`1A01` sí,
      `9Z99` no; `PR009` no aplica aquí).
- [x] [3_plan.md](3_plan.md) no nombra ningún archivo que ninguna tarea
      construya, ni al revés (los **6 modelos, 18 peticiones, 6
      repositorios, 6 servicios, 6 controladores** aparecen en las dos).
- [x] El **Chequeo de constitución** de `3_plan.md` recorre los **11**
      artículos, sin saltarse ninguno.
- [x] El `7_quickstart.md` dice **dónde están las credenciales**, como
      promete el Artículo 7.
- [x] Los tipos de `5_data_model.md` coinciden con los del script
      `db/investigacion.sql`: `area_conocimiento.id` VARCHAR(6),
      `termino_clave.termino` VARCHAR(30), `linea_investigacion.id` INT
      IDENTITY, `disciplina` y `area_aplicacion.nombre` VARCHAR(150),
      `activo BIT NOT NULL DEFAULT 1` en las 16 tablas.
      **Esta casilla se cierra en la Fase 0**, cuando el script esté
      montado y verificado. ✅ **Verificado en Fase 0.**

## E. Alcance

- [x] Ningún documento pide que el **código** de la v1 nombre otra tabla
      de las 19. (Explicarlas en una decisión sí vale: C1 menciona
      `ac_linea` porque el cambio de tipo de `area_conocimiento.id` la
      arrastra.)
- [x] Las **6 tablas** de la v1 son exactamente: `area_conocimiento`,
      `objetivo_desarrollo_sostenible`, `area_aplicacion`,
      `termino_clave`, `universidad` y `linea_investigacion`.
- [x] Ningún documento anticipa la v2, la v3 o la v4 (Artículo 1).
- [x] Los paquetes que nombra `3_plan.md` son los tres que permite el
      Artículo 2: `Microsoft.Data.SqlClient`, `Dapper` y
      `Swashbuckle.AspNetCore`.
- [x] **NO aparece "Entity Framework" en ningún documento.**
- [x] Ningún documento escribe la contraseña (Artículo 7).

---

## F. La pantalla — la mitad que no es la API

- [x] La spec tiene un requisito **de la pantalla** (RF8), no solo de los
      endpoints.
- [x] Están las **6 pantallas** con sus 6 rutas propias:
      `/areas-de-conocimiento`, `/ods`, `/areas-aplicacion`,
      `/terminos-clave`, `/universidades`, `/lineas-investigacion`.
- [x] Está dicho que **una versión no está cerrada si la API responde y la
      pantalla no**.
- [x] Hay un criterio que comprueba que cada pantalla muestra **lo que dio
      la API**, no datos inventados ni de otra parte.
- [x] Hay un criterio que se comprueba **apagando la API**: la pantalla
      sigue en pie, con su aviso y **sin un solo dato** —y se prueba en
      las 6 pantallas. ✅ **Verificado con `py pruebas_humo\humo_front.py`.**
- [x] Está escrito que la pantalla **no le habla al usuario en jerga**, y
      cómo se comprueba —**sobre el texto visible**, no sobre el HTML—.
- [x] Está escrito que el front **no comparte código** con la API, aunque
      los dos estén en C#, y qué pasaría si lo compartiera (D-v1-9).
- [x] Está declarado **lo que la prueba automática NO puede hacer** con
      Blazor Server, y qué queda para el recorrido a mano.
- [x] El front tiene **un servicio por recurso** (`ServicioAreaConocimiento`,
      `ServicioObjetivoDesarrollo`, etc.), no uno genérico con el nombre
      de la tabla como parámetro.
- [x] Hay **una guía (`GUIA_IA1.md`)** que advierte de las tres tentaciones
      (compartir clases, servir la pantalla desde la API, meter Bootstrap
      por CDN).

---

## G. Herramientas de trabajo con IA

- [x] `GUIA_IA1.md` existe en el spec kit.
- [x] El prompt del **Camino A** (chat web) está adaptado a las **6 tablas**
      y a **Dapper**.
- [x] El prompt del **Camino B** (IDE agéntico) está adaptado.
- [x] La lista de archivos vacíos incluye los **6 modelos, 18 peticiones,
      6 repositorios, 6 servicios, 6 controladores** de la API.
- [x] La lista incluye los **6 servicios y 6 pantallas** del front.
- [x] La lista incluye `docker-compose.yml`, `.gitignore`, `.gitattributes`
      y `pruebas_humo/humo_front.py`.
- [x] En "lo que la IA rompe primero" están las advertencias específicas:
      EF Core, `DELETE FROM`, concatenar SQL, confundir PKs, escribir un
      `DbContext`.

---

## H. Git y flujo de trabajo

- [x] El repositorio en GitHub existe (nombre sugerido:
      `investigacion-v1-catalogos`). ✅ **https://github.com/YanderJacome/proyecto_investigacion**
- [ ] La rama `main` está protegida (o el equipo acordó no hacer push
      directo). ⚠️ **No está protegida en GitHub, pero se acordó trabajar por ramas y PRs desde la Fase 1.**
- [x] El `.gitignore` excluye `bin/`, `obj/`, `.vscode/`, `*.session.sql`.
- [x] El `.gitattributes` fuerza `*.sh` con `eol=lf`.
- [x] Se acordó el flujo: una rama por fase (`feature/fase-N-...`), merge
      a `main` al terminar. ✅ **8 PRs mergeados (Fase 1 a Fase 8).**
- [x] Se acordó el tag `v1` al cerrar la Fase 9.

---

## Resultado

| | |
|---|---|
| **Revisada por** | Yander Samir Jácome Barbosa |
| **Fecha** | 2026-09-23 |
| **Casillas en rojo** | 0 |
| **Veredicto** | ☑ En verde: puede empezar el código · ⬜ En rojo: vuelve a la spec |