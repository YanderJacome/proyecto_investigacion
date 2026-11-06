# Quickstart — Versión 3: arranque y prueba de humo del control de acceso (Módulo Investigación)

| Elemento | Referencia | 
| ----- | ----- | 
| **Qué se verifica** | Los diez criterios de `2_spec.md §4` | 
| **Los formatos** | `6_contracts.md` | 
| **La API** | `http://localhost:8070` | 
| **La interfaz gráfica** | `http://localhost:8071` | 

## 1. Arranque

```powershell
docker compose down -v
docker compose up -d --build
```

El `down -v` es necesario esta vez, y solo esta vez. La v3 vuelve a sembrar las contraseñas con hash, y el script de la base de datos solo se ejecuta cuando el volumen nace. Sin borrarlo, la base de datos sigue con las contraseñas viejas y nada funciona.

*Nota:* `curl.exe` con la extensión. En PowerShell, `curl` pelado es un alias de `Invoke-WebRequest`, que no entiende `-X` ni `-d`.

## 2. Las contraseñas, que ahora se saben

| Correo | Contraseña | Roles | Entra a | 
| ----- | ----- | ----- | ----- | 
| `admin@correo.com` | `admin123` | Administrador | las 17 rutas | 
| `docente@correo.com` | `docente123` | Docente | inicio, docentes, grupos, semilleros, líneas, puentes | 
| `estudiante@correo.com` | `estudiante123` | Estudiante | inicio, áreas, ODS, áreas aplicación, términos, universidades, líneas | 

Están escritas aquí porque del hash no se puede volver a la clave —eso es lo que lo hace un hash—. Sin saberlas, no hay forma de iniciar sesión, y sin iniciar sesión no se comprueba un solo criterio.

Los tres son los que importan. Con ellos se demuestra el `403`.

### 2bis. Swagger, que ahora pide token

La v3 le cambia el uso a Swagger, y hay que saberlo o parece que algo se rompió: al exigir token, cualquier endpoint que se pruebe sin autorizar responde `401`.

**Los cuatro pasos:**

1. Despliegue `POST /api/sesion` → *Try it out* → en el cuerpo ponga `{ "email": "admin@correo.com", "password": "admin123" }` → *Execute*.
2. En la respuesta, copie el valor de `token` — solo el texto, sin las comillas.
3. Botón *Authorize*, arriba a la derecha → pegue solo el token → *Authorize* → *Close*.
4. Ya puede probar cualquier endpoint: el candado se cierra y Swagger manda la cabecera.

**No escriba la palabra Bearer.** La pone Swagger. Escribirla produce `Bearer Bearer eyJ…`, que es un `401` que cuesta encontrar porque el token está bien.

**Lo que conviene probar ahí mismo:**

| Acción | Qué tiene que pasar | 
| ----- | ----- | 
| **Sin autorizar** (Pruebe `GET /api/docente` antes del paso 3) | `401` | 
| **Autorizado** (El mismo, después) | `200` | 
| **El 403** (Cierre sesión en *Authorize* → *Logout*, entre como `docente@correo.com` / `docente123`, autorice con ese token y pruebe `GET /api/usuario`) | `403`, con la ruta que le faltó | 

## 3. CRITERIO 1 — ninguna contraseña legible en la base de datos

```powershell
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "Aplicacionweb123!" -C -d investigacion_local -Q "SELECT email, password FROM usuario;"
```

Las tres tienen que empezar por `$2a$12$`, y ninguna puede ser una palabra legible. (Si sembraste más usuarios, todos deben tener hash).

```text
admin@correo.com          | $2a$12$PJf6LIuW8uL9q9hK0LsG0ebvUll.eLcJgg6lmTIPVk84p0fwD0T5u
docente@correo.com        | $2a$12$MeuuKTqIN3JeEYGUCMtbueU5k8QVy7mmiB.yVDkT9hUp0FIyyrdZ2...
```

Mire los dos usuarios de prueba: comparten el mismo algoritmo, pero sus hashes no se parecen. Eso es el *salt*, que bcrypt trae incorporado. Sin él, dos hashes iguales delatarían que esas dos personas usan la misma clave.

## 4. CRITERIO 2 — iniciar sesión, y el MISMO error en los dos casos

```powershell
# correctas -> 200 con el token
curl.exe --% -X POST http://localhost:8070/api/sesion -H "Content-Type: application/json" -d "{\"email\":\"admin@correo.com\",\"password\":\"admin123\"}"

# la contrasena mal -> 401
curl.exe --% -i -X POST http://localhost:8070/api/sesion -H "Content-Type: application/json" -d "{\"email\":\"admin@correo.com\",\"password\":\"NOESLACLAVE\"}"

# un correo que NO existe -> 401, CON EL MISMO MENSAJE
curl.exe --% -i -X POST http://localhost:8070/api/sesion -H "Content-Type: application/json" -d "{\"email\":\"nadie@correo.com\",\"password\":\"x\"}"
```

Los dos mensajes tienen que ser IDÉNTICOS:

```json
{"estado":401,"mensaje":"El correo o la contrasena no son correctos."}
{"estado":401,"mensaje":"El correo o la contrasena no son correctos."}
```

## 5. CRITERIOS 3 y 4 — sin token 401, token alterado 401

```powershell
# guarde el token en una variable
$t = (curl.exe -s --% -X POST http://localhost:8070/api/sesion -H "Content-Type: application/json" -d "{\"email\":\"admin@correo.com\",\"password\":\"admin123\"}" | ConvertFrom-Json).token

curl.exe -i http://localhost:8070/api/docente                                      # -> 401 (sin token)
curl.exe -i -H "Authorization: Bearer $t" http://localhost:8070/api/docente        # -> 200
curl.exe -i -H "Authorization: Bearer $($t)X" http://localhost:8070/api/docente    # -> 401 (alterado)
curl.exe -i -H "Authorization: Bearer esto.no.es.un.token" http://localhost:8070/api/docente  # -> 401
curl.exe http://localhost:8070/                                                     # -> 200 (abierto)
```

## 6. CRITERIOS 5 y 9 — el 403, que es el corazón de la versión

```powershell
$ta = (curl.exe -s --% -X POST http://localhost:8070/api/sesion -H "Content-Type: application/json" -d "{\"email\":\"admin@correo.com\",\"password\":\"admin123\"}" | ConvertFrom-Json).token
$td = (curl.exe -s --% -X POST http://localhost:8070/api/sesion -H "Content-Type: application/json" -d "{\"email\":\"docente@correo.com\",\"password\":\"docente123\"}" | ConvertFrom-Json).token
$te = (curl.exe -s --% -X POST http://localhost:8070/api/sesion -H "Content-Type: application/json" -d "{\"email\":\"estudiante@correo.com\",\"password\":\"estudiante123\"}" | ConvertFrom-Json).token

# el docente pidiendo usuarios: TOKEN VALIDO, rol sin permiso
curl.exe -i -H "Authorization: Bearer $td" http://localhost:8070/api/usuario     # -> 403

# y pidiendo grupos, que SI puede
curl.exe -i -H "Authorization: Bearer $td" http://localhost:8070/api/grupo_investigacion     # -> 200

# el estudiante, al CONTRARIO: áreas si, grupos no
curl.exe -i -H "Authorization: Bearer $te" http://localhost:8070/api/area_conocimiento    # -> 200
curl.exe -i -H "Authorization: Bearer $te" http://localhost:8070/api/grupo_investigacion     # -> 403
```

### La matriz completa, que es la salida real:

| Recurso | admin | docente | estudiante | 
| ----- | ----- | ----- | ----- | 
| `/api/area_conocimiento` | 200 | 200 | 200 | 
| `/api/docente` | 200 | 200 | 403 | 
| `/api/grupo_investigacion` | 200 | 200 | 403 | 
| `/api/semillero` | 200 | 200 | 403 | 
| `/api/usuario` | 200 | 403 | 403 | 
| `/api/rol` | 200 | 403 | 403 | 

El 403 dice QUÉ permiso faltó:

```json
{"estado":403,"mensaje":"Su rol no tiene permiso para esta operacion.","ruta":"interfaz.usuarios"}
```

## 7. CRITERIO 6 — el permiso lo resuelve el procedimiento

```powershell
docker compose exec api-investigacion grep -rn "sp_verificar_acceso_ruta" Repositorios/
```

Tiene que aparecer en `RepositorioAccesoSqlServer.cs`, y el JOIN de permisos no puede estar escrito en C# para decidir.

## 8. CRITERIO 7 — el que no se puede simular

Quitarle un permiso a un rol surte efecto SIN volver a identificarse.

```powershell
# 1. el docente pide grupos con su token
curl.exe -i -H "Authorization: Bearer $td" http://localhost:8070/api/grupo_investigacion      # -> 200

# 2. se le quita a su rol (Docente = 2) el permiso de interfaz.grupos (supongamos que es la ruta 7)
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "Aplicacionweb123!" -C -d investigacion_local -Q "DELETE FROM rutarol WHERE ruta_id=7 AND rol_id=2;"

# 3. CON EL MISMO TOKEN, sin volver a entrar
curl.exe -i -H "Authorization: Bearer $td" http://localhost:8070/api/grupo_investigacion      # -> 403

# 4. se le devuelve
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "Aplicacionweb123!" -C -d investigacion_local -Q "INSERT INTO rutarol (ruta_id, rol_id) VALUES (7, 2);"

# 5. con el mismo token otra vez
curl.exe -i -H "Authorization: Bearer $td" http://localhost:8070/api/grupo_investigacion      # -> 200
```

El token no cambió en ningún momento. Si los permisos viajaran dentro, el paso 3 habría respondido 200 hasta que el token venciera.

## 9. CRITERIO 10 — la REGRESIÓN, con token

Todo lo de la v1 y la v2 sigue pasando, agregando la cabecera.

```powershell
# los recursos de la v1 y v2
foreach ($r in "area_conocimiento","objetivo_desarrollo_sostenible","area_aplicacion","termino_clave","universidad","linea_investigacion","docente","grupo_investigacion","semillero") {
    curl.exe -s -o NUL -w "$r %{http_code}`n" -H "Authorization: Bearer $ta" "http://localhost:8070/api/$r"
}

# el ciclo de los 5 verbos de la v1
curl.exe --% -X POST http://localhost:8070/api/area_conocimiento -H "Authorization: Bearer $ta" -H "Content-Type: application/json" -d "{\"id\":\"ZZ99\",\"granArea\":\"Prueba\",\"area\":\"Prueba\",\"disciplina\":\"Prueba\"}"
curl.exe --% -i -X PUT http://localhost:8070/api/area_conocimiento/ZZ99 -H "Authorization: Bearer $ta" -H "Content-Type: application/json" -d "{\"granArea\":\"X\"}"      # -> 422
curl.exe --% -i -X PATCH http://localhost:8070/api/area_conocimiento/ZZ99 -H "Authorization: Bearer $ta" -H "Content-Type: application/json" -d "{\"granArea\":\"X\"}"    # -> 200
curl.exe -X DELETE http://localhost:8070/api/area_conocimiento/ZZ99 -H "Authorization: Bearer $ta"

# el 409 de la v2
curl.exe --% -i -X POST http://localhost:8070/api/semillero -H "Authorization: Bearer $ta" -H "Content-Type: application/json" -d "{\"id\":99,\"nombre\":\"Prueba\",\"fechaFundacion\":\"2024-01-01\",\"grupoInvestigacion\":999}"   # -> 409
```

## 10. CRITERIOS 8 y 9 — en el NAVEGADOR

Abra `http://localhost:8071`.

| # | Qué hacer | Qué tiene que pasar | 
| ----- | ----- | ----- | 
| **8a** | Entrar sin identificarse | El menú tiene una entrada: «Iniciar sesión» | 
| **8b** | Entrar como `admin@correo.com` / `admin123` | El menú muestra todas las interfaces, y arriba sale el correo con la etiqueta «Administrador» | 
| **8c** | Salir y entrar como `docente@correo.com` / `docente123` | El menú muestra Docentes, Grupos, Semilleros, y NO Usuarios, Roles ni Áreas de conocimiento | 
| **8d** | Salir y entrar como `estudiante@correo.com` / `estudiante123` | El menú muestra Áreas, ODS, Universidades, y NO Docentes ni Grupos — al revés que el docente | 
| **9** | Como docente, escribir `/usuarios` en la barra de direcciones | La interfaz se abre y muestra el aviso «Su rol no tiene permiso para esta operacion» y cero filas | 

El criterio 9 es el único que no se puede simular. Los otros nueve se pueden cumplir con una interfaz que esconda botones. Ese no.

```text
el menu no muestra «Usuarios»  ·  pero esto existe:    http://localhost:8071/usuarios     <- escrito a mano
```

| Tiene que pasar | NO puede pasar | 
| ----- | ----- | 
| La interfaz se abre, con su menú | Que no se abra | 
| El aviso dice que no tiene permiso | Que diga «error del servicio» | 
| Cero filas | Que muestre los datos | 

Recargar con F5 cierra la sesión. Es el costo de que el token no baje al navegador: vive en el circuito, y el F5 lo tumba.

## 11. Si algo falla

| Síntoma | Qué pasa | 
| ----- | ----- | 
| Iniciar sesión responde 401 con las contraseñas de la tabla | La base de datos no se re-sembró. `docker compose down -v` y `up -d --build` | 
| Todo responde 401, incluso con token | Falta la palabra `Bearer` y el espacio antes del token | 
| Todo responde 200, incluso sin token | `app.UseAuthentication()` no está, o está después de `UseAuthorization()` | 
| Un token vencido responde 200 durante cinco minutos | Falta `ClockSkew = TimeSpan.Zero` | 
| El 401 llega con el cuerpo vacío | Falta el `OnChallenge` | 
| Un rol sin permiso responde 200 | Falta `[ExigePermiso]` en ese controlador | 
| Todo responde 403, incluso el administrador | El nombre de la ruta del atributo no está en la tabla `ruta`. Se compara con `SELECT nombre FROM ruta;` | 
| El menú no cambia al identificarse | El `@rendermode` está en cada interfaz y no en `App.razor` | 
| La API arranca y muere | La clave `Jwt:Key` falta o tiene menos de 32 caracteres | 
| La sesión se cae al recargar | Es lo esperado. Ver §10 | 
