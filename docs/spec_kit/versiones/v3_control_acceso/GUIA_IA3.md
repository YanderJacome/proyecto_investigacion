# Versión 3 con IA — Guía de trabajo (Módulo Investigación)

> **La versión de la puerta.** Es la más corta en archivos y la más larga en consecuencias: **no agrega recursos nuevos**, pero le pone un candado a los endpoints de las 16 tablas que ya existían.

---

## 1. El orden de trabajo (No lo cambies)

A diferencia de las versiones anteriores, esta versión tiene un orden **estricto** de dependencias. No puedes programar el menú si no hay login, y no puedes probar el 403 si no hay token.

```
1. LA CONTRASEÑA 
      ↓ 
2. LA SESIÓN 
      ↓ 
3. EL PERMISO 
      ↓ 
4. LA INTERFAZ

(Hash bcrypt) → (Login + JWT) → (403 + verificar) → (Menú por rol)
```

---

## 2. Las dos preguntas clave (Para tu sustentación)

El profesor te va a preguntar esto, y confundirlas es el error clásico:

| Código HTTP | La pregunta | Quién la responde |
|---|---|---|
| **401 Unauthorized** | *«¿Quién es usted?»* | `[Authorize]` (valida el Token) |
| **403 Forbidden** | *«Y usted, ¿puede?»* | `[ExigePermiso]` (consulta la BD) |

> **Un 401 se arregla volviendo a entrar** (el token falló o falta).  
> **Un 403 no** — por más veces que entres, tu rol no tiene el permiso en la base de datos.

---

## 3. La decisión de diseño más importante: Los permisos NO van en el Token

Si guardas los permisos dentro del JWT, el servidor no consulta la base de datos en cada petición. **Eso es un error grave en este proyecto.** Si el administrador le quita el permiso a un usuario, ese usuario seguiría entrando hasta que su token expire (1 hora). 

**Nuestra regla:** El token solo lleva el correo y el rol. El permiso se consulta **en cada petición** llamando al SP `sp_verificar_acceso_ruta`.

---

## 4. Lo que la IA suele romper en esta versión

Cuando uses la IA, vigila estos 5 errores silenciosos:

1. **Querer meter los permisos en el token**: No lo permitas. El token solo lleva el correo y los roles.
2. **Usar `singleton` en `EstadoSesion` (Front)**: Debe ser `scoped`. Si es `singleton`, todos los usuarios comparten la misma sesión.
3. **Olvidar el `ClockSkew`**: ASP.NET por defecto le da 5 minutos de gracia a un token vencido. Debes poner `ClockSkew = TimeSpan.Zero`.
4. **Olvidar el `OnChallenge`**: El 401 por defecto sale sin cuerpo. Debes personalizarlo para que devuelva el JSON con `{ estado: 401, mensaje: "..." }`.
5. **Poner el `@rendermode` en cada página**: En Blazor Server, debe ir en `App.razor` para que el layout reaccione a la sesión.

---

## 5. El Prompt para la IA (Cópialo como primer mensaje)

```text
Actúa como un Arquitecto de Software Senior y mi asistente de programación para construir la VERSIÓN 3 de un proyecto universitario. Te adjunto los 9 documentos del spec kit (del 1_constitution al 9_checklist). Léelos todos antes de responder.

CONTEXTO DEL PROYECTO:
- Stack: C# sobre ASP.NET Core (.NET 10) + SQL Server 2022, usando Dapper (SQL a la vista, SIN Entity Framework). El frontend es Blazor Server.
- Lo que ya tenemos (v1 y v2): El CRUD completo de 16 tablas del módulo de Investigación (6 sin FK, 3 con FK simple, 7 tablas puente) y sus respectivas pantallas. Todo funciona perfectamente con SQL parametrizado y Procedimientos Almacenados (SPs).
- Lo que haremos en la v3: Ponerle la "puerta" al sistema. No agregaremos tablas de catálogo nuevas, pero SÍ agregaremos las tablas `ruta` y `rutarol`, encriptaremos las contraseñas con BCrypt y exigiremos un token JWT en todos los endpoints.

ESTAMOS TRABAJANDO EN PAREJA:
- Yo me encargaré de la parte de Backend y Base de Datos (Fases 1 a 6 del 8_tasks.md).
- Mi compañero se encargará del Frontend en Blazor (Fases 7 a 9 del 8_tasks.md).
- Vamos a empezar por mi parte (el Backend). Cuando terminemos, le pasaré el chat a mi compañero para que hagas el frontend con él. Así que deja los contratos de la API y el código muy bien explicados y documentados.


REGLAS ESTRICTAS (No negociables, si algo viola esto, detente y avísame):
1. Cero Entity Framework. Usamos Dapper y SQL a mano.
2. Las credenciales de login (email y password) van en el CUERPO de la petición HTTP, NUNCA en la URL.
3. El token JWT solo lleva el email y los roles. ¡NUNCA metas los permisos dentro del token! El permiso se consulta a la base de datos en cada petición usando el SP `sp_verificar_acceso_ruta`.
4. Diferencia claramente el 401 y el 403:
   - 401 Unauthorized: No hay token, es inválido o venció. Se atrapa con `[Authorize]`.
   - 403 Forbidden: El token es válido, pero el rol no tiene el permiso. Se atrapa con nuestro atributo `[ExigePermiso("interfaz.x")]`.
5. El login debe devolver el MISMO mensaje de error si el correo no existe o si la contraseña está mal (para no dar pistas a atacantes).
6. Configura `ClockSkew = TimeSpan.Zero` en el JWT para que los tokens vencidos fallen de inmediato.

CÓMO VAMOS A TRABAJAR:
Vamos a seguir el documento `8_tasks.md` FASE POR FASE, en orden. Para cada fase:
a. Explícame en 3 o 4 líneas qué vamos a hacer y por qué es importante.
b. Entrégame los archivos DE A UNO: primero la ruta exacta y el contenido COMPLETO de UN solo archivo. 
c. Pon comentarios en español que expliquen POR QUÉ está hecho así (la interpretabilidad es clave para mi nota).
d. Espera mi "listo" antes de darme el siguiente archivo.
e. Al terminar la fase, dame el comando de verificación (curl o SQL) para comprobar que funciona.

NOTA: La estructura de carpetas ya existe. Tú solo dime qué va dentro de cada archivo.

Empieza: resume en 5 líneas qué haremos en la v3 (para confirmar que entendiste) y luego arranca con la Fase 1 (El script de base de datos con las tablas ruta, rutarol y los hashes de BCrypt).
```

---

## 6. El checklist final

Cuando termines de programar con la IA, verifica:

- [x] `SELECT password FROM usuario` en SQL Server devuelve hashes `$2a$12$`.
- [x ] `POST /api/sesion` con correo falso da el MISMO error que con clave falsa.
- [x] Sin token, `GET /api/docente` da `401`.
- [x ] Si entras como docente y pides `/api/usuario`, da `403`.
- [x] Si le quitas el permiso al rol docente en la BD, el mismo token da `403` sin reiniciar sesión.
- [x] El menú de Blazor cambia si entras como admin, docente o estudiante.
- [x] Si escribes `/usuarios` a mano (sin permiso), Blazor muestra el aviso y no los datos.
- [x ] La regresión: las 16 tablas de la v1/v2 siguen funcionando, pero ahora piden token.

```powershell
git tag -a v3 -m "Version 3: el control de acceso"
git push origin v3
```
