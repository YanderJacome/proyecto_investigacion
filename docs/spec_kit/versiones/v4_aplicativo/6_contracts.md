# Contratos — Versión 4: el aplicativo completo (Módulo Investigación)

Versión 4 del desarrollo incremental (mapa de versiones).
Rige la constitución: `../../1_constitution.md`.
Acumulativa: contiene TODO lo de v1 a v3 — los 70 endpoints existentes no se tocan y sus contratos siguen vigentes tal cual. La v4 suma 10.

| Documento de esta versión | Contenido | 
| ----- | ----- | 
| `2_spec.md` | QUÉ agrega la v4 y sus criterios de aceptación | 
| `3_plan.md` | CÓMO: la capa de consultas y el tablero | 
| `4_research.md` | Decisiones y alternativas | 
| `5_data_model.md` | La MISMA base: cero tablas nuevas | 
| `6_contracts.md` (este) | Los 10 endpoints de `/api/consultas` | 
| `7_quickstart.md` | Arranque y el smoke test de las diez | 
| `8_tasks.md` | Orden de construcción por fases verificables | 
| `9_checklist.md` | Lo que tiene que estar antes de cerrar | 
| `GUIA_IA4.md` | Construirla con IA, sobre su proyecto v3 | 

Los 70 endpoints de v1, v2 y v3 siguen vigentes sin un cambio. La v4 agrega diez, todos de lectura.

## El sobre de una consulta NO es el del CRUD

| Tipo de endpoint | Estructura del sobre | 
| ----- | ----- | 
| **CRUD (v1–v3)** | `{ "tabla": "...", "limite": 10, "total": 50, "datos": [ ... ] }` | 
| **Consultas (v4)** | `{ "consulta": "...", "total": 3, "datos": [ ... ] }` | 

No tiene `tabla` ni `limite`, y es a propósito: una consulta no sale de una tabla —sale de cuatro o más— y responde sobre todo lo que hay. Leer la clave equivocada devuelve una lista vacía SIN ningún error. Es el mismo tropiezo del sobre del CRUD, y sigue siendo silencioso.

## Lo que las diez tienen en común

| Característica | Detalle | 
| ----- | ----- | 
| **Método** | `GET`, siempre. Son preguntas. | 
| **Token** | Obligatorio. Sin él: `401`. | 
| **Permiso** | `interfaz.inicio`. Sin él: `403`. | 
| **Parámetros** | Ninguno. Responden sobre todo lo que hay. | 
| **200 con `[]`** | Cuando no hay filas. No es un `404`: la pregunta se pudo responder, y la respuesta es «ninguno». | 
| **500** | Solo si el motor falla. Y el cuerpo lleva detalle. | 

Cero filas es `200`, no `404`. El `404` diría «esa consulta no existe», y eso es otra cosa: la consulta 7 vacía significa que todas las líneas tienen docentes asignados.

---

## Detalle de los 10 endpoints

### 1. `GET /api/consultas/docentes-por-grupo`
* **Qué hace:** Qué docentes están en qué grupo de investigación y qué rol desempeñan.
* **Cruza:** `docente` · `participa_grupo` · `grupo_investigacion`

```json
{
  "consulta": "docentes_por_grupo",
  "total": 3,
  "datos": [
    {"grupo": "GIIA - Grupo de IA", "docente": "Ana Gómez", "rol": "Líder"}
  ]
}
```

### 2. `GET /api/consultas/semilleros-por-grupo`
* **Qué hace:** Cuántos semilleros tiene cada grupo de investigación y cuáles son sus nombres.
* **Cruza:** `grupo_investigacion` · `semillero`

```json
{
  "consulta": "semilleros_por_grupo",
  "total": 2,
  "datos": [
    {"grupo": "GIIA - Grupo de IA", "semillero": "Semillero de IA", "fechaFundacion": "2023-01-01"}
  ]
}
```

### 3. `GET /api/consultas/lineas-de-docentes`
* **Qué hace:** La línea de investigación principal asignada a cada docente.
* **Cruza:** `docente` · `linea_investigacion`

```json
{
  "consulta": "lineas_de_docentes",
  "total": 2,
  "datos": [
    {"docente": "Ana Gómez", "linea": "Inteligencia Artificial"}
  ]
}
```

### 4. `GET /api/consultas/semilleros-por-linea`
* **Qué hace:** Qué semilleros investigan en qué líneas de investigación.
* **Cruza:** `semillero` · `semillero_linea` · `linea_investigacion`

```json
{
  "consulta": "semilleros_por_linea",
  "total": 2,
  "datos": [
    {"linea": "Inteligencia Artificial", "semillero": "Semillero de IA"}
  ]
}
```

### 5. `GET /api/consultas/areas-por-linea`
* **Qué hace:** Qué áreas de conocimiento cubre cada línea de investigación.
* **Cruza:** `area_conocimiento` · `ac_linea` · `linea_investigacion`

```json
{
  "consulta": "areas_por_linea",
  "total": 3,
  "datos": [
    {"linea": "Inteligencia Artificial", "area": "Ciencias de la Computación", "granArea": "Ciencias Naturales"}
  ]
}
```

### 6. `GET /api/consultas/ods-por-linea`
* **Qué hace:** Qué Objetivos de Desarrollo Sostenible aborda cada línea de investigación.
* **Cruza:** `objetivo_desarrollo_sostenible` · `ods_linea` · `linea_investigacion`

```json
{
  "consulta": "ods_por_linea",
  "total": 2,
  "datos": [
    {"linea": "Inteligencia Artificial", "ods": "Industria, Innovación e Infraestructura"}
  ]
}
```

### 7. `GET /api/consultas/lineas-sin-docentes`
* **Qué hace:** Las líneas de investigación que están creadas en el sistema, pero que no tienen ningún docente asignado. Cero filas es una respuesta, no un error: significa que todas las líneas están siendo investigadas.
* **Cruza:** `linea_investigacion` ⟕ `docente` (con `LEFT JOIN`)

```json
{
  "consulta": "lineas_sin_docentes",
  "total": 1,
  "datos": [
    {"id": 4, "linea": "Nanotecnología", "descripcion": "Línea creada recientemente"}
  ]
}
```

### 8. `GET /api/consultas/grupos-sin-semilleros`
* **Qué hace:** Los grupos de investigación que no tienen ningún semillero adscrito. Cero filas es una respuesta (todos los grupos tienen al menos un semillero).
* **Cruza:** `grupo_investigacion` ⟕ `semillero` (con `LEFT JOIN`)

```json
{
  "consulta": "grupos_sin_semilleros",
  "total": 1,
  "datos": [
    {"id": 3, "grupo": "Grupo de Robótica", "ambito": "Institucional"}
  ]
}
```

### 9. `GET /api/consultas/alcance-de-usuarios`
* **Qué hace:** Hasta dónde llega cada usuario: cuántos roles tiene y a cuántas interfaces alcanza. Es la cadena del control de acceso de la v3, recorrida completa.
* **Cruza:** `usuario` · `rol_usuario` · `rol` · `rutarol` · `ruta` (CINCO tablas)

```json
{
  "consulta": "alcance_de_usuarios",
  "total": 3,
  "datos": [
    {"email": "admin@correo.com", "roles": 1, "interfaces": 19, "susRoles": "Administrador"}
  ]
}
```

### 10. `GET /api/consultas/universidades-con-grupos`
* **Qué hace:** Cuántos grupos de investigación tiene adscritos cada universidad.
* **Cruza:** `universidad` · `grupo_investigacion`

```json
{
  "consulta": "universidades_con_grupos",
  "total": 2,
  "datos": [
    {"universidad": "Universidad de San Buenaventura - Bogotá", "totalGrupos": 2}
  ]
}
```
