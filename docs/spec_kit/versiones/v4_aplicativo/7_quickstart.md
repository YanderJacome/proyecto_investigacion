# Arranque y verificación — Versión 4: el aplicativo completo (Módulo Investigación)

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
| `7_quickstart.md` (este) | Arranque y el smoke test de las diez | 
| `8_tasks.md` | Orden de construcción por fases verificables | 
| `9_checklist.md` | Lo que tiene que estar antes de cerrar | 
| `GUIA_IA4.md` | Construirla con IA, sobre su proyecto v3 | 

## 1. Levantar

```powershell
docker compose up -d --build
```

La primera vez tarda unos minutos. Al terminar quedan tres contenedores: la base de datos, la API y la interfaz gráfica.

*Nota:* La API tarda en responder aunque el contenedor diga `Up`. `dotnet watch` compila al encender, y hasta que termine el puerto no contesta. Un `curl` apurado devuelve «connection refused» y parece una falla.

---

## CRITERIO 1 — La Regresión (V1, V2 y V3 siguen intactas)

Es la primera prueba que debes hacer. Demuestra que la v4 no rompió nada de lo anterior.

```powershell
$s = Invoke-RestMethod -Uri "http://localhost:8070/api/sesion" -Method Post `
     -ContentType "application/json" `
     -Body '{"email":"admin@correo.com","password":"admin123"}'
$t = $s.token

# V1: Catálogos básicos
Invoke-RestMethod -Uri "http://localhost:8070/api/area_conocimiento?limite=3" -Headers @{Authorization="Bearer $t"}

# V2: Docentes y el trigger
Invoke-RestMethod -Uri "http://localhost:8070/api/docente" -Headers @{Authorization="Bearer $t"}
Invoke-RestMethod -Uri "http://localhost:8070/api/grupo_investigacion" -Headers @{Authorization="Bearer $t"}

# V3: Usuarios
Invoke-RestMethod -Uri "http://localhost:8070/api/usuario" -Headers @{Authorization="Bearer $t"}
```

*Qué debe pasar:* Todas responden `200 OK`.

---

## CRITERIO 2 — Las 10 consultas responden 200

Usa el token que guardaste en `$t` para pedir las diez consultas nuevas.

```powershell
$r = Invoke-RestMethod -Uri "http://localhost:8070/api/consultas/docentes-por-grupo" -Headers @{Authorization="Bearer $t"}
Write-Host "docentes-por-grupo         $($r.total) filas"

$r = Invoke-RestMethod -Uri "http://localhost:8070/api/consultas/semilleros-por-grupo" -Headers @{Authorization="Bearer $t"}
Write-Host "semilleros-por-grupo       $($r.total) filas"

$r = Invoke-RestMethod -Uri "http://localhost:8070/api/consultas/lineas-de-docentes" -Headers @{Authorization="Bearer $t"}
Write-Host "lineas-de-docentes         $($r.total) filas"

$r = Invoke-RestMethod -Uri "http://localhost:8070/api/consultas/semilleros-por-linea" -Headers @{Authorization="Bearer $t"}
Write-Host "semilleros-por-linea       $($r.total) filas"

$r = Invoke-RestMethod -Uri "http://localhost:8070/api/consultas/areas-por-linea" -Headers @{Authorization="Bearer $t"}
Write-Host "areas-por-linea            $($r.total) filas"

$r = Invoke-RestMethod -Uri "http://localhost:8070/api/consultas/ods-por-linea" -Headers @{Authorization="Bearer $t"}
Write-Host "ods-por-linea              $($r.total) filas"

$r = Invoke-RestMethod -Uri "http://localhost:8070/api/consultas/lineas-sin-docentes" -Headers @{Authorization="Bearer $t"}
Write-Host "lineas-sin-docentes        $($r.total) filas"

$r = Invoke-RestMethod -Uri "http://localhost:8070/api/consultas/grupos-sin-semilleros" -Headers @{Authorization="Bearer $t"}
Write-Host "grupos-sin-semilleros      $($r.total) filas"

$r = Invoke-RestMethod -Uri "http://localhost:8070/api/consultas/alcance-de-usuarios" -Headers @{Authorization="Bearer $t"}
Write-Host "alcance-de-usuarios        $($r.total) filas"

$r = Invoke-RestMethod -Uri "http://localhost:8070/api/consultas/universidades-con-grupos" -Headers @{Authorization="Bearer $t"}
Write-Host "universidades-con-grupos   $($r.total) filas"
```

*Qué debe pasar:* Las diez deben devolver un JSON con total y datos. Dos de ellas (7 y 8) pueden devolver 0 filas, y eso también es pasar (significa que no hay líneas sin docentes ni grupos sin semilleros).

---

## CRITERIO 3 — Cada consulta cruza 4 tablas o más

No se prueba con código, sino leyendo el SQL. Abre `RepositorioConsultasSqlServer.cs` y cuenta los `JOIN` de cada consulta. Las consultas 7 y 8 deben tener `LEFT JOIN`.

---

## CRITERIO 4 — Token y permiso (401 y 403)

Primero, verifica que sin token no te deja entrar:

```powershell
Invoke-WebRequest -Uri "http://localhost:8070/api/consultas/docentes-por-grupo" -SkipHttpErrorCheck | Select-Object StatusCode
# Debe dar 401
```

Luego, el `403` (el profesor lo pide quitando el permiso al rol sin volver a loguearse):

```powershell
# 1. Logueate como docente y guarda el token
$sd = Invoke-RestMethod -Uri "http://localhost:8070/api/sesion" -Method Post -ContentType "application/json" -Body '{"email":"docente@correo.com","password":"docente123"}'
$td = $sd.token

# 2. Quita el permiso de 'interfaz.inicio' al rol Docente (rol_id = 2, ruta_id = 1)
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "Aplicacionweb123!" -C -d investigacion_local -Q "DELETE FROM rutarol WHERE ruta_id = 1 AND rol_id = 2;"

# 3. Intenta usar el mismo token
Invoke-WebRequest -Uri "http://localhost:8070/api/consultas/docentes-por-grupo" -Headers @{Authorization="Bearer $td"} -SkipHttpErrorCheck | Select-Object StatusCode
# Debe dar 403

# 4. Devuelve el permiso para no dejar la base rota
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "Aplicacionweb123!" -C -d investigacion_local -Q "INSERT INTO rutarol (ruta_id, rol_id) VALUES (1, 2);"
```

---

## CRITERIO 5 — El tablero muestra las diez

Abre `http://localhost:8071/tablero` en el navegador.

*Qué debe pasar:* Deben aparecer las 10 secciones, cada una con su gráfico de barras (CSS puro). No deben salir todas al mismo tiempo (gracias al `Task.WhenAll`).

---

## CRITERIO 6 — Si una falla, las otras nueve se dibujan

En el tablero abierto, presiona `F12` (consola del navegador). Simula un error apagando la API o modificando el código de una consulta para que dé error.

*Qué debe pasar:* El tablero debe mostrar un aviso rojo diciendo "La consulta X falló", pero las otras 9 deben seguir visibles en pantalla.

---

## CRITERIO 7 — Cero filas es una respuesta, no un error

En el tablero, busca la tarjeta de "Líneas sin docentes". Si devuelve 0 filas, el tablero no debe mostrar un error `404` ni un cuadro rojo. Debe decir algo como "0 filas — todas las líneas tienen docentes".

---

## CRITERIO 8 — El tablero reacciona al sistema

Este es el criterio estrella.

1. Ve al tablero y anota cuántos semilleros tiene el "GIIA - Grupo de IA".
2. Ve a la pantalla de `/semilleros` y crea un semillero nuevo en ese grupo.
3. Vuelve al tablero y recarga.
4. *Qué debe pasar:* La tarjeta de "Semilleros por grupo" ahora debe mostrar el nuevo semillero y el total debe haber subido.
