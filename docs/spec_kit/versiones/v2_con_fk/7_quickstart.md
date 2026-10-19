# Quickstart — Versión 2: arranque, regresión y prueba de humo
> | | |
> |---|---|
> | **Qué se verifica** | Los **18** criterios de [2_spec.md](2_spec.md) §5 |
> | **Los formatos** | [6_contracts.md](6_contracts.md) |
> | **La API** | `http://localhost:8070` · Swagger en `/swagger` |
> | **La interfaz gráfica** | `http://localhost:8071` |
---
## 1. Arranque — un solo comando
```powershell
docker compose up -d --build
```
Levanta **tres** contenedores: SQL Server (que se siembra solo la primera  
vez), la API y la interfaz gráfica.

```powershell
docker compose ps
```
> **Espere a que la API compile.** La primera vez `dotnet watch` tarda cerca de  
> un minuto, y mientras tanto el puerto no responde. Se ve con  
> `docker compose logs -f api-investigacion`.

> **`curl.exe` con la extensión, y no es un capricho.** En PowerShell, `curl`  
> pelado es un alias de `Invoke-WebRequest`, que **no entiende**  `-X` ni `-d`.  
> `curl.exe` es el curl de verdad, y Windows ya lo trae.

> **Y ojo con las comillas:** en PowerShell, los backslashes de estilo Linux  
> (`\"`) no funcionan. Usa el **stop-parsing symbol `--%`** antes de los  
> argumentos, así:
> 
> powershell
> 
> curl.exe --% -X POST http://localhost:8070/api/docente -H "Content-Type: application/json" -d "{\"cedula\":123,...}"

----------

## 2. La REGRESIÓN primero — la v1 no se rompió

**Antes de probar nada nuevo.** Si la v2 rompió la v1, eso es lo que hay que  
saber, y hay que saberlo antes de celebrar lo nuevo. **Y aquí es doblemente  
importante**, porque los 6 repositorios de la v1 se reescribieron para llamar  
SPs — la regresión es la prueba de que la migración no rompió nada.

```powershell
# El diagnostico: lo UNICO que cambia es la version
curl.exe http://localhost:8070/
# → {"mensaje":"API Investigación — catálogos del módulo","version":"v2", ...}
```
Y la prueba de humo completa de la v1  
([7_quickstart de la v1](https://../v1_catalogos/7_quickstart.md) §2): los 6 recursos  
sin clave foránea, con sus cinco verbos. **Tiene que pasar sin un solo  
cambio** —criterio **1**—.



# Los 6 recursos de la v1: listar cada uno
```
curl.exe http://localhost:8070/api/area_conocimiento?limite=3
curl.exe http://localhost:8070/api/objetivo_desarrollo_sostenible?limite=3
curl.exe http://localhost:8070/api/area_aplicacion?limite=3
curl.exe http://localhost:8070/api/termino_clave
curl.exe http://localhost:8070/api/universidad
curl.exe http://localhost:8070/api/linea_investigacion
# Y el contraste didactico de la v1 sigue vivo:
curl.exe --% -i -X PUT http://localhost:8070/api/area_conocimiento/1A01 -H "Content-Type: application/json" -d "{\"granArea\":\"X\",\"disciplina\":\"Y\"}"
# → 422 (falta `area`)
curl.exe --% -i -X PATCH http://localhost:8070/api/area_conocimiento/1A01 -H "Content-Type: application/json" -d "{\"granArea\":\"X\",\"disciplina\":\"Y\"}"
# → 200
```
> **Si algún recurso de la v1 falla aquí, se para y se arregla.** No se  
> sigue con la v2 hasta que la regresión esté en verde.

----------

## 3. La prueba de humo de la v2 — la API

> **Ojo con el orden:** los recursos de la v2 nacen vacíos en la BD. Cada  
> prueba **crea sus propios datos** y, si es necesario, los retira al final.  
> **No se puede asumir** que existe el grupo id 1 o el docente 1017245.

### 3.1 Criterio 2 — `docente`, los 5 verbos + la pareja didáctica

```powershell
# Listar (vacio)
curl.exe http://localhost:8070/api/docente
# → 204 (sin cuerpo), porque la tabla esta vacia
# Crear un docente SIN linea asignada (FK opcional en null)
curl.exe --% -X POST http://localhost:8070/api/docente -H "Content-Type: application/json" -d "{\"cedula\":1017245,\"nombres\":\"Ana\",\"apellidos\":\"Torres\",\"genero\":\"F\",\"cargo\":\"Profesor\",\"fecha_nacimiento\":\"1980-05-12\",\"correo\":\"ana@uni.edu\",\"telefono\":\"3001111111\",\"url_cvlac\":\"https://cvlac.co/ana\",\"fecha_actualizacion\":\"2024-01-01\",\"escalafon\":\"Titular\",\"perfil\":\"Investigadora\",\"conv_minciencia\":\"SI\",\"nacionalidaad\":\"Colombiana\",\"linea_investigacion_principal\":null}"
# → 200
# Crear otro con linea asignada (necesitamos primero una linea)
curl.exe --% -X POST http://localhost:8070/api/linea_investigacion -H "Content-Type: application/json" -d "{\"id\":10,\"nombre\":\"IA\",\"descripcion\":\"Inteligencia artificial\"}"
# → 200
curl.exe --% -X POST http://localhost:8070/api/docente -H "Content-Type: application/json" -d "{\"cedula\":1017246,\"nombres\":\"Carlos\",\"apellidos\":\"Perez\",\"genero\":\"M\",\"cargo\":\"Profesor\",\"fecha_nacimiento\":\"1975-03-20\",\"correo\":\"carlos@uni.edu\",\"telefono\":\"3002222222\",\"url_cvlac\":\"https://cvlac.co/carlos\",\"fecha_actualizacion\":\"2024-01-01\",\"escalafon\":\"Asociado\",\"perfil\":\"Investigador\",\"conv_minciencia\":\"SI\",\"nacionalidaad\":\"Colombiana\",\"linea_investigacion_principal\":10}"
# → 200
# La pareja didactica: el MISMO cuerpo, dos verbos
curl.exe --% -i -X PUT http://localhost:8070/api/docente/1017245 -H "Content-Type: application/json" -d "{\"nombres\":\"Ana Maria\"}"
# → 422 (faltan todos los demas campos obligatorios)
curl.exe --% -i -X PATCH http://localhost:8070/api/docente/1017245 -H "Content-Type: application/json" -d "{\"nombres\":\"Ana Maria\"}"
# → 200 (PATCH solo modifica lo enviado)
```
### 3.2 Criterio 3 — el 409 de la FK opcional

```powershell
# Crear un docente con una linea que NO existe
curl.exe --% -i -X POST http://localhost:8070/api/docente -H "Content-Type: application/json" -d "{\"cedula\":9999,\"nombres\":\"X\",\"apellidos\":\"Y\",\"genero\":\"M\",\"cargo\":\"Z\",\"fecha_nacimiento\":\"1980-01-01\",\"correo\":\"x@x.co\",\"telefono\":\"1\",\"url_cvlac\":\"x\",\"fecha_actualizacion\":\"2024-01-01\",\"escalafon\":\"X\",\"perfil\":\"X\",\"conv_minciencia\":\"SI\",\"nacionalidaad\":\"Colombiana\",\"linea_investigacion_principal\":9999}"
# → 409 {estado:409, mensaje:"...", detalle:"...FK_docente_linea..."}
# Y el nulo que SI vale: crear un docente sin linea
curl.exe --% -X POST http://localhost:8070/api/docente -H "Content-Type: application/json" -d "{\"cedula\":9998,\"nombres\":\"Sin\",\"apellidos\":\"Linea\",\"genero\":\"M\",\"cargo\":\"X\",\"fecha_nacimiento\":\"1980-01-01\",\"correo\":\"sl@x.co\",\"telefono\":\"2\",\"url_cvlac\":\"x\",\"fecha_actualizacion\":\"2024-01-01\",\"escalafon\":\"X\",\"perfil\":\"X\",\"conv_minciencia\":\"SI\",\"nacionalidaad\":\"Colombiana\",\"linea_investigacion_principal\":null}"
# → 200
```
### 3.3 Criterio 4 — `grupo_investigacion` y `semillero`, los 5 verbos

```powershell
# Crear un grupo SIN universidad (FK opcional)
curl.exe --% -X POST http://localhost:8070/api/grupo_investigacion -H "Content-Type: application/json" -d "{\"id\":1,\"nombre\":\"Sistemas Inteligentes\",\"url_gruplac\":\"https://grup lac.co/1\",\"categoria\":\"A1\",\"convocatoria\":\"2024\",\"fecha_fundacion\":\"2010-01-01\",\"universidsad\":null,\"interno\":1,\"ambito\":\"Nacional\"}"
# → 200
# Crear un semillero EN ese grupo
curl.exe --% -X POST http://localhost:8070/api/semillero -H "Content-Type: application/json" -d "{\"id\":1,\"nombre\":\"Semillero IA\",\"fecha_fundacion\":\"2024-03-15\",\"grupo_investigacion\":1}"
# → 200
# Crear otro semillero en el mismo grupo
curl.exe --% -X POST http://localhost:8070/api/semillero -H "Content-Type: application/json" -d "{\"id\":2,\"nombre\":\"Semillero ML\",\"fecha_fundacion\":\"2024-04-01\",\"grupo_investigacion\":1}"
# → 200
# 409: borrar el grupo con semilleros activos
curl.exe --% -i -X DELETE http://localhost:8070/api/grupo_investigacion/1
# → 409 {estado:409, detalle:"...FK_semillero_grupo..."}
```
### 3.4 Criterio 5 — el 409 de la pareja repetida

```powershell
# Crear una pareja en participa_grupo
curl.exe --% -X POST http://localhost:8070/api/participa_grupo -H "Content-Type: application/json" -d "{\"docente_cedula\":1017245,\"grupo_investigacion_id\":1,\"rol\":\"investigador\",\"fecha_inicio\":\"2024-01-15\"}"
# → 200
# Repetir la MISMA pareja
curl.exe --% -i -X POST http://localhost:8070/api/participa_grupo -H "Content-Type: application/json" -d "{\"docente_cedula\":1017245,\"grupo_investigacion_id\":1,\"rol\":\"investigador\",\"fecha_inicio\":\"2024-01-15\"}"
# → 409
```
### 3.5 Criterio 6 — el disparador `total_semilleros`

```powershell
# 1) Anotar el contador ANTES
curl.exe http://localhost:8070/api/grupo_investigacion/1
# → {..., "total_semilleros": 2}   (los dos que creamos en 3.3)
# 2) Agregar un tercer semillero
curl.exe --% -X POST http://localhost:8070/api/semillero -H "Content-Type: application/json" -d "{\"id\":3,\"nombre\":\"Semillero NLP\",\"fecha_fundacion\":\"2024-05-01\",\"grupo_investigacion\":1}"
# → 200
# 3) El contador subio solo
curl.exe http://localhost:8070/api/grupo_investigacion/1
# → {..., "total_semilleros": 3}
# 4) Retirar (borrado logico) un semillero
curl.exe -X DELETE http://localhost:8070/api/semillero/2
# → 200
# 5) El contador bajo solo — sin que la API lo haya enviado
curl.exe http://localhost:8070/api/grupo_investigacion/1
# → {..., "total_semilleros": 2}
```
> **Lo que hay que comprobar en el criterio 6:** que `total_semilleros` suba  
> y baje **sin que ningún cuerpo de petición lo haya llevado**. La API no  
> calculó nada. Lo hizo el disparador.

> **La prueba del UPDATE:** el paso 4 es un `UPDATE ... SET activo = 0`. Si el  
> disparador no escuchara el `UPDATE`, el contador no bajaría y este criterio  
> fallaría — que es exactamente lo que queremos detectar.

### 3.6 Criterio 7 — las puentes, listar por los dos lados

```powershell
# Listar todas las parejas
curl.exe http://localhost:8070/api/participa_grupo
# → 200 con la pareja que creamos
# Listar por el lado del docente
curl.exe http://localhost:8070/api/participa_grupo/docente/1017245
# → 200 con los grupos en los que participa
# Listar por el lado del grupo
curl.exe http://localhost:8070/api/participa_grupo/grupo/1
# → 200 con los docentes del grupo
# Quitar la pareja con LAS DOS claves
curl.exe -X DELETE http://localhost:8070/api/participa_grupo/1017245/1
# → 200
# Y una puente que NO tiene campos propios (grupo_linea)
curl.exe --% -X POST http://localhost:8070/api/grupo_linea -H "Content-Type: application/json" -d "{\"grupo_investigacion\":1,\"linea_investigacion\":10}"
# → 200
curl.exe -X DELETE http://localhost:8070/api/grupo_linea/1/10
# → 200
```
### 3.7 Criterio 8 — ningún SQL de tablas en los repositorios

**Este no se ejecuta con `curl`** — es una revisión de código:

```powershell
# En la carpeta de los repositorios:
cd api_investigacion\Repositorios
# Buscar SQL directo de tablas en los 16 repositorios
Select-String -Path *.cs -Pattern "SELECT |INSERT INTO |UPDATE .* SET |DELETE FROM " | Where-Object { $_.Line -notmatch "sp_" -and $_.Line -notmatch "EXEC" }
```
# No debe devolver NADA. Si devuelve algo, hay SQL directo fuera de un SP.

> **Los 16 repositorios solo pueden contener `EXEC sp_<tabla>`.** Ningún  
> `SELECT`, `INSERT`, `UPDATE` ni `DELETE` escrito a mano — ni siquiera en  
> los 6 de la v1 que se reescribieron.

### 3.8 Criterio 9 — la FK obligatoria rechaza `null`

```powershell
# Intentar crear un semillero SIN grupo_investigacion
curl.exe --% -i -X POST http://localhost:8070/api/semillero -H "Content-Type: application/json" -d "{\"id\":99,\"nombre\":\"Sin grupo\",\"fecha_fundacion\":\"2024-01-01\"}"
# → 422 (falta el campo, lo atrapa la peticion)
# Y ya con el campo, pero un id que no existe
curl.exe --% -i -X POST http://localhost:8070/api/semillero -H "Content-Type: application/json" -d "{\"id\":99,\"nombre\":\"Sin grupo\",\"fecha_fundacion\":\"2024-01-01\",\"grupo_investigacion\":99999}"
# → 409 (la fila no existe)

**La diferencia, y es la lección del criterio:**  **422** es que **falta el  
campo**; **409** es que el campo llegó pero **la fila no existe**.
```
### 3.9 Criterio 10 — la prueba de capas, SIN SQL Server

```powershell
docker compose exec api-investigacion dotnet run --project pruebas
```
# → todas las verificaciones pasan, con repositorios FALSOS en memoria

> **Este es el criterio que verifica la arquitectura.** Si exige SQL Server  
> para pasar, el servicio se enteró del motor por algún lado y el Artículo 3  
> está roto.

## 4. Las interfaces gráficas — criterios 11 a 18

La API sola no cierra la versión. Estos ocho se comprueban en el navegador, en `http://localhost:8071`.

| # | Qué hacer | Qué tiene que pasar |
|---|---|---|
| **11** | Abrir `/docentes` | El desplegable de línea está lleno, con nombres. Si está vacío, la interfaz no pidió el catálogo |
| **12** | Crear un docente y mirar lo que viaja en el POST | Se ve «IA» en el desplegable y en el JSON va el id 10 |
| **13** | En `/grupos`, abrir un grupo: agregar 3 semilleros, retirar 1 | Llegan 2. Y el `total_semilleros` de la ficha del grupo cambia solo |
| **14** | Mirar el JSON que sale al agregar un semillero | No lleva `total_semilleros`. Lo pone el disparador |
| **15** | Abrir `/lineas-investigacion`, seleccionar una línea | Muestra sus docentes en la misma vista, sin navegar |
| **16** | Abrir `/universidades`, seleccionar una universidad | Muestra sus grupos en la misma vista |
| **17** | En `/participa-grupo`: crear una pareja con dos desplegables | Un solo envío, con la cédula del docente y el id del grupo |
| **18** | Apagar la API y recargar cualquier interfaz | Sigue en pie: su aviso, el menú intacto, cero filas |

El criterio 13, que es el único que no se puede aparentar:

1. Abra `/grupos`: la lista a la izquierda, la ficha del grupo a la derecha
2. Seleccione un grupo
3. Debajo de la ficha aparece la lista de semilleros
4. Pulse «+ Agregar semillero» tres veces, uno por uno → los tres aparecen en la lista de semilleros
5. Retire el segundo → quedan dos
6. Mire la ficha del grupo: `total_semilleros` dice 2

Tienen que ser DOS semilleros. Y el contador de la ficha tiene que actualizarse sin que nadie lo haya enviado.

El criterio 18, que es el otro:

```powershell
docker compose stop api-investigacion
```

Recargue `/docentes`, `/grupos`, `/semilleros` y `/participa-grupo`.

| Tiene que pasar | NO puede pasar |
|---|---|
| Un aviso que la persona entienda | La página de error del navegador |
| El menú sigue ahí, y se puede navegar | Una excepción en pantalla |
| Cero filas | Una tabla con filas viejas, como si nada |
| El aviso aparece en ≤ 10 segundos | El aviso tarda 30 s o más (los desplegables se cargaron en fila) |

```powershell
docker compose start api-investigacion
```

Recargue: las filas vuelven, sin reiniciar nada.

---

## 5. Si algo falla

| Síntoma | Qué pasa |
|---|---|
| `curl.exe` no conecta al 8070 | La primera compilación de `dotnet watch` no terminó. Espere ~1 min · `docker compose logs api-investigacion` |
| La API responde 500 en todo | La base de datos no se sembró, o la cadena no apunta a `sqlserver:1433`. Reset: `docker compose down -v` y `up -d` |
| Una interfaz sale vacía sin ningún error | El front deserializó el sobre a `List<T>`. La API devuelve `{tabla, limite, total, datos[]}`: hay que entrar a `datos` |
| Una columna sale en blanco, con HTTP 200 | Dapper mapea por nombre. Falta un alias en el SELECT del SP: `SELECT ruta AS RutaTexto` |
| Un desplegable opcional da 409 | Está mandando `""` en vez de `null`. La cadena vacía es un id que no existe |
| El `total_semilleros` no sube | El disparador no existe, o no escucha el UPDATE. Ver D-v2-4 |
| Los 6 recursos de la v1 fallan después de la migración | Algún `sp_listar_<tabla>` devuelve columnas con un nombre distinto al del modelo. Revisar el `SELECT` |
| 404 en `/api/participa_grupo` | La ruta lleva guion bajo porque el nombre de la tabla lo tiene. Se lee el `[Route]` del controlador |
| Guardo un `.cs` y no pasa nada | Espere la recompilación; si no, `docker compose restart api-investigacion` |
| Una interfaz tarda 30 o 50 segundos en mostrar el aviso | Está cargando los desplegables en fila: cada uno espera sus 10 s de timeout. Van con `Task.WhenAll`, a la vez |
| El trigger no actualiza el contador al retirar | El trigger no está escuchando el UPDATE. Con borrado lógico, retirar es un UPDATE |
| Reset total de la base de datos | `docker compose down -v` y `docker compose up -d` — el script se vuelve a ejecutar |

Los cuatro del medio fallan **EN SILENCIO**, y es lo que los hace caros: no hay excepción ni error en el log, hay un dato equivocado. Por eso el cierre de la versión se hace mirando la interfaz, no solo leyendo respuestas.

---

## 6. Verificar la migración de la v1 a SPs

Este paso no es un criterio de aceptación, pero conviene hacerlo al menos una vez. La v1 se reescribió para llamar SPs — hay que comprobar que realmente quedó así.

```powershell
# Buscar SQL directo en los 6 repositorios de la v1
cd api_investigacion\Repositorios
Select-String -Path "RepositorioAreaConocimientoSqlServer.cs",
                    "RepositorioObjetivoDesarrolloSqlServer.cs",
                    "RepositorioAreaAplicacionSqlServer.cs",
                    "RepositorioTerminoClaveSqlServer.cs",
                    "RepositorioUniversidadSqlServer.cs",
                    "RepositorioLineaInvestigacionSqlServer.cs" `
              -Pattern "SELECT |INSERT INTO |UPDATE .* SET |DELETE FROM "
```

No debe devolver nada. Cada repositorio de la v1 debe tener solo `EXEC sp_<algo>`.

```powershell
# Y verificar que los 80 SPs existen en la base de datos
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd `
  -S localhost -U sa -P "Aplicacionweb123!" -C -d investigacion_local `
  -Q "SELECT COUNT(*) FROM sys.procedures WHERE name LIKE 'sp_%'"
```

Debe devolver 80.

```powershell
# Y verificar que el disparador existe
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd `
  -S localhost -U sa -P "Aplicacionweb123!" -C -d investigacion_local `
  -Q "SELECT name FROM sys.triggers WHERE name = 'trg_contar_semilleros'"
```

Debe devolver 1 fila: `trg_contar_semilleros`.
