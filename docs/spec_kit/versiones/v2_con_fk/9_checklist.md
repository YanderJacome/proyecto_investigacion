
# Lista de chequeo — Versión 2: antes de la primera línea de código

> **Cuándo se firma esto:** **antes** de escribir código, no después. Es la
> compuerta 3 del método: si una casilla no se puede marcar, la versión no
> arranca — y lo que falta se arregla en los documentos, que es barato.

---

## A. La especificación está completa

- [x] **No queda ningún `[NECESITA ACLARACIÓN: …]`** en [2_spec.md](2_spec.md).
- [x] Los **nueve** requisitos funcionales dicen **qué** tiene que pasar, no
      cómo programarlo.
- [x] Los **18** criterios de aceptación son **verificables**: cada uno dice
      qué hacer y qué tiene que pasar.
- [x] Las **clarificaciones** (§7) tienen su **razón**, no solo la decisión.
- [x] Las **10 clarificaciones (C1 a C10)** están respondidas con su razón.

## B. El alcance está cerrado

- [x] La versión son **las diez tablas con clave foránea**:
      `docente`, `grupo_investigacion`, `semillero` + las 7 puentes
      (`participa_grupo`, `participa_semillero`, `grupo_linea`,
      `semillero_linea`, `ac_linea`, `ods_linea`, `aa_linea`).
- [x] Está escrito que `area_conocimiento`,
      `objetivo_desarrollo_sostenible`, `area_aplicacion`, `termino_clave`,
      `universidad` y `linea_investigacion` **son de la v1** — su CRUD no se
      reescribe, pero **sí se migra su repositorio a SPs** (D-v2-12).
- [x] Está escrito que **la v2 reescribe los 6 repositorios de la v1** para
      llamar SPs, sin cambiar los contratos HTTP.
- [x] Está escrito que **editar o borrar `usuario`, `rol` y `rol_usuario`**
      es de la **v3**, no de esta versión.

## C. El contrato es exacto

- [x] [6_contracts.md](6_contracts.md) nombra **las diez rutas nuevas**, con
      su forma exacta:
      `api/docente`, `api/grupo_investigacion`, `api/semillero`,
      `api/participa_grupo`, `api/participa_semillero`, `api/grupo_linea`,
      `api/semillero_linea`, `api/ac_linea`, `api/ods_linea`, `api/aa_linea`.
- [x] Está dicho que **todas las rutas llevan guion bajo**, porque los
      nombres de tabla lo llevan (`participa_grupo`, `ac_linea`, …).
- [x] Está dicho que las puentes **no tienen PUT ni PATCH** — la fila existe
      o no existe.
- [x] Está dicho que el **DELETE de una puente lleva DOS valores** en la URL.
- [x] Está dicho qué **NO se envía** al crear un `grupo_investigacion`:
      `total_semilleros` (lo pone el disparador).
- [x] El **409** aparece con sus tres causas: clave foránea inexistente,
      pareja repetida, grupo con semilleros activos al borrar.

## D. El plan no anticipa

- [x] [3_plan.md](3_plan.md) no mete **ningún paquete nuevo**.
- [x] No hay **fábrica**, ni segundo motor: eso es la **v5**.
- [x] No hay **token** ni middleware de autenticación: eso es la **v3**.
- [x] Las **capas** siguen estrictas: el servicio **no** devuelve códigos
      HTTP.
- [x] Los **80 SPs** están todos en el plan (§3.3), no solo los de la v2.
- [x] La **subsección §3.7** (migrar los 6 repos de la v1 a SPs) está
      escrita.

## E. Las tareas son verificables

- [x] Las **9** fases de [8_tasks.md](8_tasks.md) tienen cada una **su**
      verificación escrita.
- [x] Cada fase es **un commit**.
- [x] La **Fase 1** (los 80 SPs + el trigger) va **antes** de las rebanadas.
- [x] La **Fase 2** (migrar los 6 repos de la v1) incluye **la regresión de
      la v1** como verificación.
- [x] Las fases del **front** están en la lista. Una versión sin interfaz
      gráfica no está cerrada.

## F. El entorno está listo

- [x] `docker compose up -d --build` levanta la v1 **y la prueba de humo de
      la v1 pasa**.
- [x] Los **puertos** del proyecto no chocan con nada —se revisó el
      registro—.
- [x] La base de datos trae **las 19 tablas** (16 del módulo + 3 de
      usuarios), y se comprueba que existen — no se supone.
- [x] La base de datos trae **los 80 SPs** y **el trigger** — se comprueba
      con `sys.procedures` y `sys.triggers`.

## G. La migración de la v1 está considerada

- [x] Está escrito en [4_research.md](4_research.md) que los 6 repositorios
      de la v1 **se reescriben** (D-v2-12).
- [x] Está dicho que **los contratos HTTP de la v1 no cambian** — solo el
      cuerpo del repositorio.
- [x] La **regresión de la v1** se corre antes de cerrar la v2.
- [x] Se verificó que en los 6 repositorios de la v1 **no queda SQL directo**
      (solo `EXEC sp_<tabla>`).

## H. La enmienda a la constitución

- [x] El **Artículo 5** se enmienda formalmente (D-v2-1) — la BD crece en la
      v2 con SPs y el trigger.
- [x] La constitución **sube de versión** (de 1.0.0 a 1.1.0).
- [x] La enmienda está firmada en `1_constitution.md` con su fecha.

---


## Firma

| | |
|---|---|
| **Quién** | Yander Samir Jácome Barbosa |
| **Fecha** | 2026-10-15 |
| **Casillas sin marcar, y por qué** | Ninguna — las 28 casillas están en verde antes de escribir la primera línea de código |
