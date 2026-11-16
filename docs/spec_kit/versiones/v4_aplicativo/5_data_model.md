# Modelo de datos — Versión 4: el aplicativo completo (Módulo Investigación)

Versión 4 del desarrollo incremental (mapa de versiones).
Rige la constitución: `../../1_constitution.md`.
Acumulativa: contiene TODO lo de v1 a v3 — los 70 endpoints existentes no se tocan y sus contratos siguen vigentes tal cual. La v4 suma 10.

| Documento de esta versión | Contenido | 
| ----- | ----- | 
| `2_spec.md` | QUÉ agrega la v4 y sus criterios de aceptación | 
| `3_plan.md` | CÓMO: la capa de consultas y el tablero | 
| `4_research.md` | Decisiones y alternativas | 
| `5_data_model.md` (este) | La MISMA base: cero tablas nuevas | 
| `6_contracts.md` | Los 10 endpoints de `/api/consultas` | 
| `7_quickstart.md` | Arranque y el smoke test de las diez | 
| `8_tasks.md` | Orden de construcción por fases verificables | 
| `9_checklist.md` | Lo que tiene que estar antes de cerrar | 
| `GUIA_IA4.md` | Construirla con IA, sobre su proyecto v3 | 

La v4 no agrega ni una tabla, ni una columna, ni un índice. Agrega preguntas sobre lo que ya hay. Este documento existe para decir eso y para mostrar qué parte del modelo toca cada una.

## 1. Lo que ya existía, y basta

Las 16 tablas del módulo de Investigación (v1 y v2) y las 3 tablas del control de acceso (v3), con sus claves foráneas y sus llaves primarias compuestas. El cruce de las diez consultas es posible porque esas claves están: sin `docente_cedula` en `participa_grupo` no hay forma de saber qué docente está en qué grupo.

Es el pago de la v2. Allá las claves foráneas se veían como una molestia —desplegables, `409` cuando no existe el padre—. Aquí se cobran.

Y es el pago de la v3. Sin las tablas `rol_usuario` y `rutarol`, la consulta de "alcance de usuarios" sería imposible.

## 2. Qué toca cada consulta

| # | Tablas | La columna que hace el cruce posible | 
| ----- | ----- | ----- | 
| **1** | `docente` → `participa_grupo` → `grupo_investigacion` | `participa_grupo.docente_cedula` · `participa_grupo.grupo_investigacion_id` | 
| **2** | `grupo_investigacion` → `semillero` | `semillero.grupo_investigacion` | 
| **3** | `docente` → `linea_investigacion` | `docente.linea_investigacion_principal` | 
| **4** | `semillero` → `semillero_linea` → `linea_investigacion` | `semillero_linea.semillero` · `semillero_linea.linea_investigacion` | 
| **5** | `area_conocimiento` → `ac_linea` → `linea_investigacion` | `ac_linea.area_conocimiento` · `ac_linea.linea_investigacion` | 
| **6** | `objetivo_desarrollo_sostenible` → `ods_linea` → `linea_investigacion` | `ods_linea.ods` · `ods_linea.linea_investigacion` | 
| **7** | `linea_investigacion` ⟕ `docente` | El `LEFT JOIN`: lo que no está (líneas sin docentes) | 
| **8** | `grupo_investigacion` ⟕ `semillero` | El `LEFT JOIN`: lo que no está (grupos sin semilleros) | 
| **9** | `usuario` → `rol_usuario` → `rol` → `rutarol` → `ruta` | La cadena completa del control de acceso (5 tablas) | 
| **10** | `universidad` → `grupo_investigacion` | `grupo_investigacion.universidsad` | 

La consulta #9 recorre la cadena del control de acceso de punta a punta. Es la misma que `sp_verificar_acceso_ruta` camina en cada petición de la v3 — ahora se ve entera, de un solo golpe.

## 3. Lo que el dialecto cambia en estas diez

| Operación / Aspecto | SQL Server (este proyecto) | El otro motor (v5) | 
| ----- | ----- | ----- | 
| **Concatenar texto agrupado** | `STRING_AGG(…)`, sin `DISTINCT`: T-SQL no lo acepta | `STRING_AGG(DISTINCT …)` sí funciona | 
| **El tipo de `COUNT()`** | `int` — un promedio decimal/int trunca en silencio | `bigint` — el modelo con `int` revienta, ruidosamente | 

Las dos están resueltas en el SQL, con `STRING_AGG` sin `DISTINCT` y con `CAST(… AS INT)`, para que los dos motores devuelvan exactamente la misma forma. Es lo que permite que la v5 no toque ni un modelo.
