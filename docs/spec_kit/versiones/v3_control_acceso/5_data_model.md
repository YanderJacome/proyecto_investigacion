# Modelo de datos — Versión 3: el control de acceso

La v3 agrega las tablas del control de acceso (`ruta` y `rutarol`) que no venían en el script original, y modifica la semilla de usuario: sus contraseñas se vuelven a sembrar con hash.

Las tablas del módulo de Investigación (las 16 de la v1 y v2) no se tocan.

## 1. Las cinco tablas, y qué pregunta responde cada una

| Tabla | Qué guarda | ¿Cuándo se creó? | 
| ----- | ----- | ----- | 
| `usuario` | Las personas que entran, con su contraseña con hash | v1 (modificada en v3) | 
| `rol` | Los roles (Administrador, Docente, Estudiante) | v1 | 
| `ruta` | Las interfaces y acciones protegibles | Nueva en v3 | 
| `rol_usuario` | Quién tiene qué rol (puente usuario ↔ rol) | v1 | 
| `rutarol` | Qué rol entra a qué interfaz (puente rol ↔ ruta) | Nueva en v3 | 

```
   USUARIO  ────────►  ROL  ────────►  PERMISO   
   usuario           rol            ruta        
        └ rol_usuario ┘  └ rutarol ──┘


```

Eso es RBAC (Role-Based Access Control): los permisos no se le dan a las personas sino a los roles, y las personas se ponen en roles.

**Por qué no permiso directo a la persona:** porque con cien docentes y dieciséis interfaces hay 1600 decisiones que mantener. Con roles hay tres, y entra alguien nuevo asignándole uno.

## 2. Lo que la v3 cambia en la base de datos

Tres cambios en el script `investigacion.sql`:

1. Se crean las tablas `ruta` y `rutarol` (que faltaban).
2. Se siembran las 17 rutas (la pantalla de inicio + las 16 tablas).
3. Las contraseñas de los usuarios se siembran con hash de bcrypt, no en texto plano.

### Las tablas nuevas (T-SQL)

```sql
-- Catálogo de interfaces protegidas
CREATE TABLE ruta (
    id INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL UNIQUE,
    descripcion VARCHAR(MAX),
    activo BIT DEFAULT 1
);

-- Puente Rol <-> Ruta
CREATE TABLE rutarol (
    ruta_id INT NOT NULL,
    rol_id INT NOT NULL,
    PRIMARY KEY (ruta_id, rol_id),
    FOREIGN KEY (ruta_id) REFERENCES ruta(id),
    FOREIGN KEY (rol_id) REFERENCES rol(id)
);
```

### La columna de la contraseña, que ya estaba lista

En tu tabla `usuario` original, la columna se llama `password VARCHAR(255)`. Ese tamaño es perfecto porque un hash de bcrypt ocupa 60 caracteres, así que hay espacio de sobra.

## 3. verificar_acceso_ruta — el procedimiento que hace la magia

Para que la API no haga el JOIN en C#, crearemos un procedimiento almacenado en SQL Server.

```sql
-- db/investigacion.sql
CREATE PROCEDURE sp_verificar_acceso_ruta
    @Email VARCHAR(150),
    @NombreRuta VARCHAR(100),
    @TieneAcceso BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (
        SELECT 1
        FROM usuario u
        INNER JOIN rol_usuario ru ON u.id = ru.usuario_id
        INNER JOIN rutarol rr ON ru.rol_id = rr.rol_id
        INNER JOIN ruta r ON rr.ruta_id = r.id
        WHERE u.email = @Email 
          AND r.nombre = @NombreRuta 
          AND u.activo = 1 
          AND r.activo = 1
    )
        SET @TieneAcceso = 1;
    ELSE
        SET @TieneAcceso = 0;
END;
GO
```

Tres JOIN que recorren `usuario` → `rol` → `ruta`, y devuelve un `BIT` (1 o 0) indicando si tiene permiso.

| Regla de diseño | Razón | 
| ----- | ----- | 
| **Si la ruta no está en la tabla, NADIE entra** | Y es lo correcto: una ruta que no se declaró no se concedió. Fallar cerrado, no abierto | 
| **La API no repite el JOIN** | El procedimiento ya lo hace. Repetirlo en C# dejaría la regla en dos sitios, y el día que cambie, cambia en uno | 

## 4. Los valores sembrados: los permisos, tal como estarán

### Las 17 rutas (1 inicio + 16 tablas)

```text
interfaz.inicio
interfaz.areas-conocimiento    interfaz.ods                   interfaz.areas-aplicacion
interfaz.terminos-clave        interfaz.universidades         interfaz.lineas-investigacion
interfaz.docentes              interfaz.grupos                interfaz.semilleros
interfaz.participa-grupo       interfaz.grupo-linea           interfaz.participa-semillero
interfaz.semillero-linea       interfaz.ac-linea              interfaz.ods-linea
interfaz.aa-linea
```

### Los tres roles, y a qué entra cada uno

| Rol | Entra a | 
| ----- | ----- | 
| **Administrador** | las 17 | 
| **Docente** | inicio · docentes · grupos · semilleros · líneas · y las 7 tablas puente | 
| **Estudiante** | inicio · áreas · ODS · áreas aplicación · términos · universidades · líneas | 

### Los tres usuarios con los que se prueba

| Correo | Contraseña (en claro) | Rol | Sirve para | 
| ----- | ----- | ----- | ----- | 
| `admin@correo.com` | `admin123` | Administrador | Que todo responda 200 | 
| `docente@correo.com` | `docente123` | Docente | El 403: pedir `/api/usuario` con su token | 
| `estudiante@correo.com` | `estudiante123` | Estudiante | El contraste: entra a productos y no a clientes, al revés que el vendedor | 

*(Nota: El script de la base de datos sembrará estos usuarios con el hash de bcrypt generado a partir de estas contraseñas).*

Con esos tres el criterio 9 es demostrable, y es el que no se puede simular: identificarse como docente y escribir la dirección a mano de `/usuarios`. Tiene que responder `403`.

## 5. La v3 NO agrega tablas de sesión

| Lo que se podría creer que hace falta | Por qué no | 
| ----- | ----- | 
| **Una tabla sesion** | El token no se guarda: está firmado y se valida con la clave. Guardarlo sería tener estado que no hace falta | 
| **Una tabla intentos_fallidos** | Bloquear tras N intentos es un requisito real que el curso no plantea | 
| **Una columna salt en usuario** | bcrypt lo trae dentro del propio hash. Los 29 primeros caracteres de `$2a$12$`… son la variante, el costo y el salt | 
