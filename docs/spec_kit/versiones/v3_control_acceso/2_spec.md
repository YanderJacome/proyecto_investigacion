## Especificación — Versión 3: el control de acceso (Módulo Investigación)

| | |
|---|---|
| **Lo anterior** | v1 las seis sin FK · v2 las diez con FK — las 16 tablas ya están |
| **Lo que rige** | `1_constitution.md` |

---

## 1. Propósito de la v3

Ponerle la puerta a lo que ya existe.

Con la v2 cerrada, las 16 tablas del módulo de Investigación son operables por la API y tienen su interfaz gráfica. Cualquiera que llegue a la dirección puede hacer cualquier cosa. Eso es lo que la v3 arregla.

Lo que la v3 NO hace es CRUD. `usuario`, `rol` y `rol_usuario` ya existen en la base de datos (y los últimos se operan en v2). Administrar los usuarios y hacer que los permisos valgan son dos cosas distintas.

La v3 no agrega una tabla de catálogo nueva. Agrega el momento en que el sistema pregunta «¿y usted quién es?» y «¿puede hacer esto?».

Las tres cosas que llegan, y en este orden:

| # | Qué | Por qué en ese orden |
|---|---|---|
| **1** | La contraseña deja de viajar en claro: se guarda con un hash y se verifica contra el hash | Sin esto, lo demás es decoración: da igual quién entre si la clave está a la vista |
| **2** | La sesión: quien se identifica recibe un token (JWT) que acompaña cada petición | Es lo que permite que la segunda petición sepa quién hizo la primera |
| **3** | El permiso: cada operación comprueba si el rol de ese usuario puede entrar a esa interfaz | Es lo que protege las 16 pantallas de tu frontend |

---
**Visualizacion:**
```mermaid
flowchart TD
    U([Usuario]) -->|"1. Login (email, clave)"| A["API /api/sesion"]
    A -->|"2. Devuelve Token"| U
    U -->|"3. GET /api/docente (con Token)"| M{"Middleware JWT"}
    
    M -->|"Sin Token o Inválido"| E1["401 Unauthorized<br/>(No sé quién eres)"]
    M -->|"Token Válido"| P{"Valida Permiso<br/>(verificar_acceso_ruta)"}
    
    P -->|"Rol sin permiso"| E2["403 Forbidden<br/>(Sé quién eres, pero no puedes)"]
    P -->|"Rol con permiso"| S["200 OK<br/>(Acceso a los datos)"]
    
    classDef error fill:#f8d7da,stroke:#dc3545
    classDef exito fill:#d4edda,stroke:#28a745
    classDef proceso fill:#e6f0ff,stroke:#3b6ea5
    class E1,E2 error
    class S exito
    class A,M,P proceso
```
## 2. Alcance

Qué define la v3: no se agregan recursos de Investigación. Se le pone autenticación y autorización a los que ya están. Para ello, se agregarán las tablas de control de acceso (`ruta` y `rutarol`) que no venían en el script original.

**Incluye:**
- Hash de la contraseña al crear y al cambiar un usuario, y verificación al identificarse. La columna `password` deja de guardar texto plano.
- Un endpoint de identificación (`POST /api/sesion`) que devuelve el token si las credenciales son correctas, y el mismo error —sin decir cuál de los dos campos falló— si no lo son.
- El token en cada petición, y el rechazo de las que no lo traigan con `401`.
- La comprobación de permiso (`403`) mediante un procedimiento almacenado `verificar_acceso_ruta`, que cruzará `usuario` → `rol_usuario` → `rutarol`.
- La interfaz gráfica de identificación en Blazor, y el menú que solo muestra lo que ese rol puede abrir.

**No incluye (y es deliberado):**
- El CRUD de las tablas de Investigación: todos están desde la v1 y la v2.
- Recuperación de contraseña, correo de confirmación, segundo factor: no los pide el curso.
- Refrescar el token: si el token vence (1 hora), la persona debe volver a entrar.

---

## 3. Requisitos funcionales

### RF1 — La contraseña no se guarda en claro

| Momento / Acción | Regla |
|---|---|
| **Al crear un usuario** | La contraseña se guarda con hash (bcrypt). La columna nunca vuelve a tener texto legible |
| **Al identificarse** | Se compara el hash, no la cadena |
| **Al editar** | Si el campo llega vacío, la contraseña no se cambia. Vacío significa «déjela como está», no «bórrela» |
| **Qué nunca sale** | El hash tampoco se devuelve en el JSON. Un `GET /api/usuario` no trae la columna `password` |

La semilla de la base de datos actual tiene contraseñas en claro o nulas. Cerrar la v3 implica volver a sembrarlas con hash — y eso se hace en el script `investigacion.sql`, no a mano.

### RF2 — Identificarse devuelve un token

| Condición | Resultado |
|---|---|
| **Qué recibe** | El correo (`email`) y la contraseña |
| **Si son correctos** | Un token JWT con el correo y los roles de ese usuario |
| **Si no** | El mismo mensaje y un `401`, sin decir si falló el correo o la contraseña. Decir «ese correo no existe» le confirma a un desconocido qué correos sí existen |

### RF3 — Sin token no se entra
Toda operación de la API (los 5 verbos de las 16 tablas, más los CRUD de usuario y rol) exige el token, menos dos: el diagnóstico (`/`) y el propio endpoint de identificación (`/api/sesion`) — que no puede exigir lo que todavía no tiene.

| Caso | Respuesta |
|---|---|
| **Sin token** | `401` |
| **Token vencido o alterado** | `401` |
| **Token válido pero el rol no puede** | `403` |

El `401` y el `403` no son lo mismo, y confundirlos es el error clásico: `401` es «no sé quién es usted»; `403` es «sé quién es, y no puede».

### RF4 — El permiso lo decide la base de datos
La comprobación usará el procedimiento `verificar_acceso_ruta`, que cruzará `usuario` → `rol_usuario` → `rutarol`.

Dos cosas que se van a querer hacer y no se deben:

| Qué no hacer | Por qué no |
|---|---|
| **Armar el JOIN de permisos en C#** | El procedimiento ya lo hace. Repetirlo deja la regla en dos sitios, y el día que cambie, cambia en uno |
| **Guardar los permisos en el token** | Entonces quitarle un permiso a alguien no surte efecto hasta que el token venza. El permiso se consulta cuando se usa |

***VISUALIZACION:***
```mermaid
erDiagram
    USUARIO ||--o{ ROL_USUARIO : tiene
    ROL ||--o{ ROL_USUARIO : asignado
    ROL ||--o{ RUTAROL : accede
    RUTA ||--o{ RUTAROL : permite
    
    USUARIO {
        int id
        string email
        string password_hash
    }
    ROL {
        int id
        string nombre
    }
    RUTA {
        int id
        string nombre_ruta
    }
   ```
   
### RF5 — El menú solo muestra lo que ese rol puede abrir
La interfaz gráfica de Blazor preguntará por los permisos del usuario (`GET /api/permisos/mios`) y armará el menú del `NavMenu.razor` con eso.

Y esto es lo importante: esconder una entrada del menú **no protege nada**. Quien escriba la dirección a mano (ej. `/usuarios`) entra igual, si el controlador de la API no comprueba. El menú es comodidad; la protección está en la API.

Se comprueba así: identifíquese con un rol que no tenga permiso de interfaz.usuarios, y escriba la dirección a mano. Tiene que mostrar un aviso de "Sin permiso" y responder `403`, no mostrar los datos.

---

## 4. Criterios de aceptación

| # | Criterio de aceptación |
|---|---|
| **1** | La columna `password` en la tabla `usuario` no tiene texto legible en ninguna fila (todo es hash `$2a$12$`) |
| **2** | Identificarse con credenciales correctas devuelve un token; con incorrectas, el mismo mensaje en los dos casos (`401`) |
| **3** | Una operación sin token (ej. `GET /api/docente`) responde `401` |
| **4** | Un token alterado (cambiarle una letra) responde `401` |
| **5** | Un usuario con rol sin permiso responde `403` — y la diferencia con el `401` se puede explicar |
| **6** | El permiso lo resuelve `verificar_acceso_ruta`: no hay un JOIN de permisos escrito en C# para decidir el acceso |
| **7** | Quitarle un permiso a un rol surte efecto sin volver a identificarse — porque el permiso no está en el token |
| **8** | El menú de la interfaz gráfica de Blazor cambia según el rol (ej. Administrador ve todo, Invitado ve poco) |
| **9** | Escribir la dirección a mano, sin permiso, responde `403` — el menú escondido no era la protección |
| **10** | Regresión: los criterios de la v1 y la v2 siguen pasando, enviando el token |

El criterio 9 es el que no se puede simular. Los otros ocho se pueden cumplir con una interfaz gráfica que esconde botones. Ese no.

---

## 5. Definición de TERMINADA

1. Los diez criterios en verde, verificados con el smoke test de `7_quickstart.md`.
2. La regresión de la v1 y la v2 pasa.
3. `9_checklist.md` firmado antes de la primera línea de código.
4. Commit y tag `v3` en `main`.
