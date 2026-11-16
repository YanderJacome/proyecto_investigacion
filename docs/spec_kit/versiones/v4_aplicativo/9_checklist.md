# Lista de verificación — Versión 4: el aplicativo completo (Módulo Investigación)

Versión 4 del desarrollo incremental (mapa de versiones).
Rige la constitución: `../../1_constitution.md`.
Acumulativa: contiene TODO lo de v1 a v3 — los 70 endpoints existentes no se tocan y sus contratos siguen vigentes tal cual. La v4 suma 10.

| Documento de esta versión | Contenido | 
| ----- | ----- | 
| `2_spec.md` | QUÉ agrega la v4 y sus criterios de aceptación | 
| `3_plan.md` | CÓMO: la capa de consultas y el tablero | 
| `4_research.md` | Decisiones y alternativas | 
| `5_data_model.md` | La MISMA base: cero tablas nuevas | 
| `6_contracts.md` | Los 10 endpoints de `/api/consultas` | 
| `7_quickstart.md` | Arranque y el smoke test de las diez | 
| `8_tasks.md` | Orden de construcción por fases verificables | 
| `9_checklist.md` (este) | Lo que tiene que estar antes de cerrar | 
| `GUIA_IA4.md` | Construirla con IA, sobre su proyecto v3 | 

## El código

* [x] Diez `record` en `Modelos/Consultas.cs`, con nombres que dicen qué traen (`DocentesPorGrupo`, `SemillerosPorGrupo`, etc.).
* [x] Diez firmas en `IRepositorioConsultas`.
* [x] Cada consulta cruza 4 tablas o más, y la consulta 9 cruza cinco.
* [x] Las consultas 7 y 8 usan `LEFT JOIN` — preguntan por ausencias (líneas sin docentes y grupos sin semilleros).
* [x] `CAST(… AS INT)` en todas las columnas de conteo.
* [x] Cada columna del `SELECT` tiene alias que coincide con la propiedad del `record` (en PascalCase).
* [x] El servicio existe aunque no valide nada, y está escrito por qué.
* [x] El controlador lleva `[Authorize]` y `[ExigePermiso("interfaz.inicio")]`.
* [x] El registro en `Program.cs` está (instanciación directa con la cadena de conexión, sin fábrica).

## La interfaz gráfica

* [x] Las diez se piden a la vez con `Task.WhenAll`, no una tras otra.
* [x] Si una falla, las otras nueve se dibujan, y el aviso dice cuál falló.
* [x] Cero filas se muestra con palabras, no como una tabla vacía.
* [x] Las barras son CSS (`width: %`): sin librería y sin CDN.
* [x] La entrada del tablero está de primera en el menú, con su permiso.

## Lo medido, no lo supuesto

* [x] Las diez responden `200` con token. (¿se corrió?)
* [x] Sin token: `401`. Con un rol sin `interfaz.inicio`: `403`.
* [x] Quitar el permiso en la base de datos sin volver a identificarse cambia el `200` por `403`.
* [x] Crear un semillero mueve el tablero: la consulta 2 se llena y el total sube.
* [x] La regresión de v1, v2 y v3 pasa completa.

## Los documentos

* [x] Está escrito por qué el cruce no se hace en el navegador (las tres razones: trae todo, suma mal con paginación, N+1).
* [x] Está escrito por qué son diez endpoints con nombre y no uno con parámetro.
* [x] Está escrito el tropiezo del tipo de `COUNT()`, y por qué se resuelve con `CAST` y no cambiando los modelos.
* [x] Está escrito por qué cero filas es `200` y no `404`.
* [x] Está escrito por qué los gráficos van sin librería y sin CDN.
* [x] Lo pendiente está declarado como pendiente —marca, páginas corporativas, PWA, publicación— y no descrito como si existiera.

> La última casilla es la que sostiene a las demás. Un *spec kit* que describe lo que no existe le enseña a quien lo lee que los documentos no se pueden creer — y a partir de ahí deja de leerlos todos.

## Firma

| Campo | Detalle |
|---|---|
| **Quién** | Yander Samir Jácome Barbosa, Luis Miguel Arango Garcia |
| **Fecha** | 2026-11-15 |
| **Casillas sin marcar, y por qué** | Ninguna — todas están en verde antes de escribir la primera línea de código |
