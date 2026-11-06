# Lista de chequeo — Versión 3: antes de la primera línea de código (Módulo Investigación)

> Se firma **antes** de escribir código. Si una casilla no se puede marcar, la
> versión no arranca — y lo que falta se arregla en los documentos, que es
> barato.

---

## A. La especificación está completa

- [x] No queda ningún `[NECESITA ACLARACIÓN: …]` en [2_spec.md](2_spec.md).
- [x] Los **diez** criterios de aceptación son **verificables**: cada uno dice
      qué hacer y qué tiene que pasar.
- [x] Está escrito **cuál de los diez no se puede simular** (el criterio 9), y por qué.

## B. Los conceptos están entendidos — no solo leídos

- [x] Se puede explicar la diferencia entre **401 y 403** sin mirar.
- [x] Se puede explicar por qué **SHA-256 no sirve** para contraseñas, y la
      razón es que es **demasiado rápido**.
- [x] Se puede explicar qué es el ***salt*** y qué problema resuelve.
- [x] Se puede explicar que un JWT está **firmado y NO cifrado**, y qué
      significa eso para lo que se le mete adentro.
- [x] Se puede explicar por qué **los permisos no van en el token**.
- [x] Se puede explicar por qué **esconder una entrada del menú no protege
      nada**.

> **Esta versión es la única del curso en la que entender mal un concepto produce
> un sistema que parece funcionar.**

## C. El alcance está cerrado

- [x] Está escrito que la v3 **crea las tablas `ruta` y `rutarol`** (porque faltaban) 
      y **modifica la semilla** de `usuario` para encriptar las contraseñas.
- [x] Está escrito que el **CRUD** de `usuario`, `rol` y `rol_usuario` **ya está** (v1 y v2), 
      y que lo que llega es **la puerta**.
- [x] Está escrito que **un token no se puede revocar** — y que de ahí sale que
      la duración sea corta.
- [x] Está escrito qué queda fuera: refrescar el token, recuperar la
      contraseña, segundo factor, permisos por operación.

## D. El contrato es exacto

- [x] [6_contracts.md](6_contracts.md) nombra `POST /api/sesion` con su cuerpo.
- [x] Está dicho que el **401 responde lo MISMO** para el correo inexistente y
      la contraseña equivocada, **y por qué**.
- [x] Están nombrados **los dos** endpoints abiertos (`GET /` y `POST /api/sesion`), 
      y solo dos.
- [x] Está la **matriz de los tres roles** (admin, docente, estudiante) contra los recursos.
- [x] Está el **cuerpo** del 401 y el del 403.

## E. El plan no anticipa, y nombra los tropiezos

- [x] El único paquete nuevo es **`Microsoft.AspNetCore.Authentication.JwtBearer`** 
      (versión 9.0.10).
- [x] Están escritos los **cinco** tropiezos de [3_plan.md](3_plan.md) §5, y
      los tres que dejan el sistema **menos seguro de lo que parece**.
- [x] Está escrito por qué **no** se usa un `DelegatingHandler`.
- [x] Está escrito por qué el `@rendermode` va en `App.razor`.

## F. Las tareas son verificables

- [x] Las **once** fases de [8_tasks.md](8_tasks.md) tienen su verificación.
- [x] El orden **contraseña → sesión → permiso → interfaz** está justificado.
- [x] Cada fase es **un commit**.
- [x] La fase del **criterio 9 en el navegador** está en la lista.

## G. El entorno está listo

- [x] La v2 **arranca y su prueba de humo pasa**.
- [x] Se sabe que esta versión necesita **`docker compose down -v`** una vez, y
      por qué: el script de la base de datos solo corre cuando el volumen nace.
- [x] `sp_verificar_acceso_ruta` **se va a crear** en el script.
- [x] Las **17 rutas** (1 inicio + 16 tablas) y los **3 roles** están sembrados.

---

## Firma

| | |
|---|---|
| **Quién** | Yander Samir Jácome Barbosa, Luis Miguel Arango Garcia |
| **Fecha** | 2026-11-05 |
| **Casillas sin marcar, y por qué** | Ninguna — todas están en verde antes de escribir la primera línea de código |

> **Si queda una casilla sin marcar, se escribe aquí por qué.** Una lista con
> huecos sin explicar es peor que no tenerla.
