## Plan técnico — Versión 3: el control de acceso (Módulo Investigación)

| Elemento | Referencia | 
| ----- | ----- | 
| **Qué hay que construir** | `2_spec.md` | 
| **Los formatos exactos** | `6_contracts.md` | 
| **El orden** | `8_tasks.md` | 

---

## 1. Lo único que se agrega a la pila

| Paquete | Propósito | 
| ----- | ----- | 
| `Microsoft.AspNetCore.Authentication.JwtBearer` | Valida el token en cada petición | 

La versión no se adivina: usaremos la `9.0.10`, que es la que corre sobre `net10.0` y es compatible con nuestro entorno.

`BCrypt.Net-Next` ya estaba en nuestro proyecto desde la v1 para encriptar contraseñas, pero ahora lo usaremos de verdad en el flujo de login. Lo que faltaba no era el hash: era la puerta.

---

## 2. Las tres piezas, y por qué son tres

```
   credenciales          token            permiso        
        │                  │                 │   
   AUTENTICA ────────►  SESIÓN  ────────► AUTORIZA   
  ¿quién es?         (lo recuerda)       ¿puede esto?        
        │                  │                 │  
  ServicioSesion      JwtBearer        ExigePermiso   
   + BCrypt           (middleware)   + verificar_acceso_ruta


```

| # | Archivo | Qué resuelve | 
| ----- | ----- | ----- | 
| **1** | `Servicios/ServicioSesion.cs` | Compara el hash y arma el token JWT | 
| **2** | `Program.cs` → `AddJwtBearer` | Valida el token en cada petición. 401 si no sirve | 
| **3** | `Autorizacion/ExigePermisoAttribute.cs` | Pregunta el permiso a la BD. 403 si el rol no puede | 

Sin la 1 las otras dos no tienen a quién validar. Sin la 2, la 3 no sabe quién pregunta. Y sin la 3, el sistema sabe quién entra y le deja hacer todo. El orden no es un gusto: cada una necesita la anterior.

---

## 3. Los archivos nuevos

### 3.1 La sesión

```
Modelos/ConfiguracionJwt.cs       Los valores con los que se firma y se valida (Key, Issuer, Audience)
Modelos/Sesion.cs                 Lo que recibe quien se identifica
Peticiones/SesionCrear.cs         { email, password }  ← EN EL CUERPO
Servicios/IServicioSesion.cs      
Servicios/ServicioSesion.cs       Compara el hash con BCrypt y arma el token
Controllers/SesionController.cs   POST /api/sesion — el único [AllowAnonymous]


```

Dos decisiones de diseño que vale la pena leer dos veces:

| Decisión | Razón | 
| ----- | ----- | 
| **Las credenciales van en el CUERPO** | Una contraseña en la URL queda en el historial del navegador y en los logs de cualquier proxy. El inicio de sesión usa el cuerpo para evitar esto. | 
| **El mismo error para los dos casos** | Correo inexistente y contraseña equivocada responden lo mismo. Decir «ese correo no existe» le confirma a un desconocido cuáles sí existen. | 

### 3.2 El permiso

```
Repositorios/IRepositorioAcceso.cs
Repositorios/RepositorioAccesoSqlServer.cs   Llama al SP verificar_acceso_ruta
Autorizacion/ExigePermisoAttribute.cs        El filtro que responde 403
Controllers/PermisosController.cs            GET /api/permisos/mios, para el menú

```

El atributo, que es la pieza central:

```
[Route("api/docente")]
[Authorize]                        // exige TOKEN      -> 401
[ExigePermiso("interfaz.docentes")] // exige PERMISO    -> 403
public class DocenteController : ControllerBase

```

| Pregunta | Respuesta | 
| ----- | ----- | 
| **Por qué así** | Es un **FILTRO**, no una línea al principio de cada método. Si fuera una línea al principio del método, el día que alguien escriba un endpoint nuevo y se le olvide, ese endpoint queda abierto — y nadie lo nota, porque funciona. | 
| **Se consulta EN CADA PETICIÓN** | Es una consulta a la BD por operación, y es lo que hace que quitarle un permiso a alguien surte efecto sin volver a identificarse. | 
| **El nombre de la ruta sale de la tabla ruta** | `interfaz.docentes`, `interfaz.grupos`… son los valores que la base de datos trae sembrados. No se inventan. | 

### 3.3 La interfaz gráfica (Blazor)

```
Servicios/EstadoSesion.cs                Quién está identificado, en ESTE circuito
Servicios/ServicioSesion.cs              El único que funciona sin token
Modelos/RespuestaSesion.cs               
Components/Pages/Sesion.razor            La interfaz de identificación (Login)
Components/Layout/SesionActual.razor      Quién está dentro, y cómo salir (Logout)
Components/Layout/NavMenu.razor          El menú ARMADO CON LOS PERMISOS

```

Y dieciséis archivos que crecen: cada servicio del front (los 16 de las tablas) suma un método para inyectar el token en la cabecera `Authorization: Bearer ...` antes de cada petición.

---

## 4. Las cuatro decisiones del front, con su razón

### 4.1 El token vive en el SERVIDOR, no en el navegador

`EstadoSesion` es `scoped`, que en Blazor Server significa uno por circuito: cada navegador conectado tiene el suyo.

| Aspecto | Detalle | 
| ----- | ----- | 
| **Qué se gana** | El token nunca baja al navegador. Ningún script de la página lo puede leer (más seguro contra XSS) | 
| **Qué se pierde, y hay que decirlo** | Al recargar con F5 el circuito se cae y la sesión se va (el usuario debe volver a loguearse) | 

Si fuera `singleton` —el error fácil, porque «total, es una sola aplicación»— habría UN token para todos los que entren, y el último que se identificara le cambiaría la sesión a los demás.

### 4.2 El token se manda a mano, no con un `DelegatingHandler`

Lo elegante sería un handler que ponga la cabecera en todas las peticiones automáticamente. Y no se hace, por una razón concreta: en Blazor Server, la cadena de handlers de un `HttpClient` se reutiliza, así que un handler que dependa de un servicio `scoped` puede recibir el scope equivocado — el token de otra sesión de otro usuario.

### 4.3 El modo de renderizado se declara UNA vez, y el prerenderizado se APAGA

```
<Routes @rendermode="@(new InteractiveServerRenderMode(prerender: false))"/>


```

| Pregunta | Respuesta | 
| ----- | ----- | 
| **Por qué en `App.razor` y no en cada interfaz** | Así también es interactivo el layout, y con él el menú. Declarado interfaz por interfaz, el layout se queda estático — y un componente estático corre en el scope de la petición HTTP: el menú nunca vería la sesión. | 
| **Por qué sin prerenderizado (`prerender: false`)** | El prerenderizado ocurre antes de que el circuito exista, con un `EstadoSesion` vacío. La interfaz parpadearía entre «identifíquese» y los datos. | 

### 4.4 El menú no es la protección

El menú se arma consultando los permisos (`GET /api/permisos/mios`). Y eso no protege nada: es HTML que ya está en el navegador de quien pregunta, y la dirección se puede escribir a mano.

Se comprueba así (Criterio 9): identifíquese con un rol sin permiso y escriba la dirección a mano. La interfaz se abre, le pide los datos a la API, y la API responde `403`. Eso es lo que tiene que pasar.

---

## 5. Los cinco tropiezos que esta versión tiene preparados

| # | Qué pasa | Cómo se ve | 
| ----- | ----- | ----- | 
| **1** | El `ClockSkew` por defecto | ASP.NET perdona 5 minutos de reloj desadaptado. Un token vencido responde 200 durante cinco minutos. Se pone en cero en el `AddJwtBearer`. | 
| **2** | El 401 sin cuerpo | ASP.NET responde el 401 con el cuerpo vacío, y la interfaz no tiene nada que mostrarle a la persona. Se arregla con `OnChallenge`. | 
| **3** | `UseAuthentication` después de `UseAuthorization` | Compila, arranca, y deja pasar todo: el segundo no tiene a quién consultar. | 
| **4** | Una ruta que no está en la tabla | `verificar_acceso_ruta` no la encuentra. Tiene que fallar cerrado —nadie entra— y no abierto. | 
| **5** | `EstadoSesion` como `singleton` | Un token para todos. No da ningún error: da la sesión de otro. | 

Los cinco pasan la compilación. Tres de ellos dejan el sistema menos seguro de lo que parece, que es la peor clase de error: funciona, y por eso nadie lo mira.

---

## 6. Lo que este plan deja FUERA, a propósito

| Elemento | Por qué | 
| ----- | ----- | 
| **Refrescar el token** | Con una hora de duración, volver a identificarse alcanza. Un refresh token trae su propio problema —cómo se revoca— y el curso no lo pide. | 
| **Recuperar la contraseña por correo** | Hace falta un servidor de correo. No lo pide el curso. | 
| **Segundo factor (2FA)** | Ídem. | 
| **Revocar un token** | No se puede, y es una propiedad del diseño: un JWT está firmado y ya salió. Lo único que lo apaga es que venza — de ahí que la duración sea corta. | 
| **Permisos por operación (leer sí, borrar no)** | La v3 protege por interfaz, que es lo que los diez criterios piden. | 
