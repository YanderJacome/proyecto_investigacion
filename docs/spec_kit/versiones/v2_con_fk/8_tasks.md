# Tareas — Versión 2: las tablas con clave foránea, por fases

> | | |
> |---|---|
> | **Qué** | [2_spec.md](2_spec.md) |
> | **Cómo** | [3_plan.md](3_plan.md) · [6_contracts.md](6_contracts.md) |
> | **La verificación final** | [7_quickstart.md](7_quickstart.md) |

**Cada fase termina con algo que se puede VERIFICAR**, y la verificación está
escrita. Una fase que no se puede comprobar no es una fase: es una esperanza.

> **Y cada fase es un COMMIT.** No se acumulan tres fases para un commit
> grande: si algo se rompe, el commit chico dice dónde.

---

## Fase 0 — El punto de partida, verificado

| | |
|---|---|
| **Qué** | Que la v1 esté **funcionando**, no que exista |
| **Verificación** | `docker compose up -d --build` y la prueba de humo de la v1 pasa completa |

> **No se empieza la v2 sin esto.** Construir encima de una v1 que no arranca
> es garantizar que no se sabrá qué rompió qué.

---

## Fase 1 — Los 80 SPs y el trigger en el script de la BD

| | |
|---|---|
| **Archivos** | `db/sp_*.sql` (16 archivos, 5 SPs cada uno) · `db/trg_contar_semilleros.sql` · `db/investigacion.sql` (se le agrega el `ALTER TABLE grupo_investigacion ADD total_semilleros` y el `CREATE TRIGGER`) |
| **Lo que importa** | Los 80 SPs con la nomenclatura `sp_listar_<tabla>` … `sp_eliminar_<tabla>`. Los SPs **devuelven filas**, no JSON. El trigger escucha `INSERT`, `UPDATE` y `DELETE` |
| **Verificación** | `docker compose down -v && docker compose up -d` recrea la BD. Los 80 SPs y el trigger existen: |

```powershell
# Contar los SPs — debe dar 80
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd `
  -S localhost -U sa -P "Aplicacionweb123!" -C -d investigacion_local `
  -Q "SELECT COUNT(*) FROM sys.procedures WHERE name LIKE 'sp_%'"

# Ver el trigger — debe dar 1 fila
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd `
  -S localhost -U sa -P "Aplicacionweb123!" -C -d investigacion_local `
  -Q "SELECT name FROM sys.triggers WHERE name = 'trg_contar_semilleros'"
  ```
  ## Fase 2 — Migrar los 6 repositorios de la v1 a SPs

| Elemento | Detalle | 
| ----- | ----- | 
| **Archivos** | `RepositorioAreaConocimientoSqlServer.cs` · `RepositorioObjetivoDesarrolloSqlServer.cs` · `RepositorioAreaAplicacionSqlServer.cs` · `RepositorioTerminoClaveSqlServer.cs` · `RepositorioUniversidadSqlServer.cs` · `RepositorioLineaInvestigacionSqlServer.cs` | 
| **Lo que importa** | Cada repositorio se reescribe para llamar `EXEC sp_<tabla>` en vez de escribir SQL directo. Las interfaces no cambian. Los contratos HTTP no cambian | 
| **Verificación** | grep de SQL directo en los 6 archivos → 0. Y la regresión de la v1 pasa completa | 

```
# No debe haber SQL directo en los 6 repositorios de la v1
cd api_investigacion\Repositorios
Select-String -Path "RepositorioAreaConocimientoSqlServer.cs",
                    "RepositorioObjetivoDesarrolloSqlServer.cs",
                    "RepositorioAreaAplicacionSqlServer.cs",
                    "RepositorioTerminoClaveSqlServer.cs",
                    "RepositorioUniversidadSqlServer.cs",
                    "RepositorioLineaInvestigacionSqlServer.cs" `
              -Pattern "SELECT |INSERT INTO |UPDATE .* SET |DELETE FROM "
# → sin resultados

# Y la regresion de la v1 completa
curl.exe http://localhost:8070/api/area_conocimiento?limite=3
curl.exe http://localhost:8070/api/objetivo_desarrollo_sostenible?limite=3
# … los 6 recursos, y el contraste PUT 422 / PATCH 200

```

Esta fase es la lección de la v2 sobre la v1. Los contratos no cambian, pero por dentro el repositorio ya no escribe SQL: llama a un SP. Si la regresión pasa, la migración está bien.

## Fase 3 — docente: la rebanada completa

| Elemento | Detalle | 
| ----- | ----- | 
| **Archivos** | `Modelos/Docente.cs` · `Peticiones/DocenteCrear.cs` · `DocenteReemplazo.cs` · `DocenteActualizar.cs` · `IRepositorioDocente.cs` · `RepositorioDocenteSqlServer.cs` · `IServicioDocente.cs` · `ServicioDocente.cs` · `Controllers/DocenteController.cs` | 
| **Lo que importa** | El repositorio solo hace `EXEC sp_<tabla>`. La traducción de el error 547 a `ConflictoExcepcion` → `409`. `LineaInvestigacionPrincipal` es `int?` en las tres peticiones | 
| **Verificación** | `GET /api/docente` responde con el sobre · crear con una línea inexistente → `409` · crear sin línea (null) → `200` · el mismo cuerpo da `422` en PUT y `200` en PATCH | 

```
# Listar (vacio)
curl.exe http://localhost:8070/api/docente

# Crear sin linea (FK opcional en null)
curl.exe --% -X POST http://localhost:8070/api/docente -H "Content-Type: application/json" -d "{\"cedula\":1017245,...\",\"linea_investigacion_principal\":null}"
# → 200

# La pareja didactica
curl.exe --% -i -X PUT http://localhost:8070/api/docente/1017245 -H "Content-Type: application/json" -d "{\"nombres\":\"Ana Maria\"}"
# → 422
curl.exe --% -i -X PATCH http://localhost:8070/api/docente/1017245 -H "Content-Type: application/json" -d "{\"nombres\":\"Ana Maria\"}"
# → 200

# El 409 de la FK
curl.exe --% -i -X POST http://localhost:8070/api/docente -H "Content-Type: application/json" -d "{...,\"linea_investigacion_principal\":9999}"
# → 409

```

## Fase 4 — grupo_investigacion y semillero

| Elemento | Detalle | 
| ----- | ----- | 
| **Archivos** | Las dos rebanadas completas: `Modelos/GrupoInvestigacion.cs`, `Modelos/Semillero.cs`, sus 3 peticiones cada una, sus repositorios, servicios y controladores | 
| **Lo que importa** | `GrupoInvestigacion` tiene la FK opcional `Universidsad` y el campo `TotalSemilleros` que NO se envía en POST/PUT/PATCH. Semillero tiene la FK obligatoria `GrupoInvestigacion` | 
| **Verificación** | Los 5 verbos de las dos · el 409 de la FK opcional (grupo con universidad inexistente) · el 422 de la FK obligatoria faltante (semillero sin grupo) · el 409 de la FK obligatoria inexistente (semillero con grupo que no existe) · el `total_semilleros` se actualiza solo al crear/retirar semilleros | 

```
# Crear un grupo sin universidad
curl.exe --% -X POST http://localhost:8070/api/grupo_investigacion -H "Content-Type: application/json" -d "{\"id\":1,\"nombre\":\"Sistemas Inteligentes\",...,\"universidsad\":null}"
# → 200

# Crear un semillero en ese grupo
curl.exe --% -X POST http://localhost:8070/api/semillero -H "Content-Type: application/json" -d "{\"id\":1,\"nombre\":\"Semillero IA\",\"fecha_fundacion\":\"2024-03-15\",\"grupo_investigacion\":1}"
# → 200

# El trigger trabaja: el contador sube a 1
curl.exe http://localhost:8070/api/grupo_investigacion/1
# → {..., "total_semilleros": 1}

# Retirar el semillero (borrado logico = UPDATE)
curl.exe -X DELETE http://localhost:8070/api/semillero/1
# → 200

# El contador baja a 0 — sin que la API lo haya enviado
curl.exe http://localhost:8070/api/grupo_investigacion/1
# → {..., "total_semilleros": 0}

```

## Fase 5 — Las 7 tablas puente

| Elemento | Detalle | 
| ----- | ----- | 
| **Archivos** | Las 7 rebanadas de las puentes: `participa_grupo`, `participa_semillero`, `grupo_linea`, `semillero_linea`, `ac_linea`, `ods_linea`, `aa_linea` — sin peticiones de Reemplazo ni Actualizar | 
| **Lo que importa** | Las rutas llevan guion bajo (`api/participa_grupo`, `api/ac_linea`). El DELETE lleva dos valores en la URL. Los dos listados por lado existen | 
| **Verificación** | Agregar una pareja → 200 · la misma otra vez → 409 · quitarla con sus dos claves → 200 · listar por los dos lados devuelve lo que debe · crear una puente sin campos propios (`grupo_linea`) funciona con solo las dos FK | 

```
# Crear una pareja en participa_grupo
curl.exe --% -X POST http://localhost:8070/api/participa_grupo -H "Content-Type: application/json" -d "{\"docente_cedula\":1017245,\"grupo_investigacion_id\":1,\"rol\":\"investigador\",\"fecha_inicio\":\"2024-01-15\"}"
# → 200

# Repetirla
curl.exe --% -i -X POST http://localhost:8070/api/participa_grupo -H "Content-Type: application/json" -d "{\"docente_cedula\":1017245,\"grupo_investigacion_id\":1,\"rol\":\"investigador\",\"fecha_inicio\":\"2024-01-15\"}"
# → 409

# Listar por los DOS lados
curl.exe http://localhost:8070/api/participa_grupo/docente/1017245
curl.exe http://localhost:8070/api/participa_grupo/grupo/1

# Quitar con LAS DOS claves
curl.exe -X DELETE http://localhost:8070/api/participa_grupo/1017245/1
# → 200

# Una puente sin campos propios
curl.exe --% -X POST http://localhost:8070/api/grupo_linea -H "Content-Type: application/json" -d "{\"grupo_investigacion\":1,\"linea_investigacion\":10}"
# → 200

```

Hasta aquí la API está completa: los 16 recursos. Y la versión no está cerrada, porque falta la mitad.

## Fase 6 — Front: las 3 pantallas de los recursos con FK simple

| Elemento | Detalle | 
| ----- | ----- | 
| **Archivos** | `Servicios/ServicioDocente.cs` · `ServicioGrupo.cs` · `ServicioSemillero.cs` del front · `Components/Pages/Docentes.razor` · `Grupos.razor` · `Semilleros.razor` · el menú · el `Program.cs` del front | 
| **Lo que importa** | El desplegable cargado de la API: muestra el nombre, manda el id/cédula. El opcional con «(ninguna)» → null. Y el nombre del .razor no puede chocar con el de un modelo (por eso `Docentes.razor`, no `Docente.razor`) | 
| **Verificación** | Abrir `/docentes`: el desplegable de línea está lleno. Crear un docente sin línea: se crea con `linea_investigacion_principal: null` · crear un grupo y ver que `total_semilleros` sale en la tabla, pero no en el formulario | 

```
# Verificar en el navegador:
# 1. /docentes tiene el desplegable de linea lleno
# 2. El JSON que viaja al crear lleva el id (no el nombre)
# 3. /grupos muestra la columna total_semilleros
# 4. /semilleros tiene el desplegable de grupo lleno

```

## Fase 7 — Front: las 7 pantallas de las tablas puente

| Elemento | Detalle | 
| ----- | ----- | 
| **Archivos** | Los 7 servicios del front (`ServicioParticipaGrupo.cs`, `ServicioParticipaSemillero.cs`, `ServicioGrupoLinea.cs`, `ServicioSemilleroLinea.cs`, `ServicioAcLinea.cs`, `ServicioOdsLinea.cs`, `ServicioAaLinea.cs`) + las 7 pantallas `.razor` con sus nombres «de persona» (`ParticipacionesEnGrupos.razor`, `ParticipacionesEnSemilleros.razor`, `LineasPorGrupo.razor`, `LineasPorSemillero.razor`, `AreasDeLinea.razor`, `OdsDeLinea.razor`, `AreasAplicacionDeLinea.razor`) | 
| **Lo que importa** | Dos desplegables por pantalla (los dos lados de la puente). El botón de quitar usa las dos claves. No hay editar — una pareja existe o no existe. Un servicio por recurso, nunca genérico | 
| **Verificación** | En cada pantalla: los dos desplegables están llenos · agregar una pareja → 200 · repetirla → 409 con mensaje en castellano · quitarla con sus dos claves → 200 | 

## Fase 8 — Front: los 3 maestro-detalle embebidos

| Elemento | Detalle | 
| ----- | ----- | 
| **Archivos** | `Universidades.razor` (modificada) · `LineasInvestigacion.razor` (modificada) · `Grupos.razor` (modificada) | 
| **Lo que importa** | Al seleccionar un maestro, se ven sus hijos en la misma pantalla. El botón «+ Agregar hijo» abre un mini-formulario sin navegar. El hijo lleva la FK del maestro automáticamente | 
| **Verificación** | En `/grupos`: seleccionar un grupo → se ven sus semilleros → agregar uno → el contador `total_semilleros` de la ficha sube solo. En `/universidades`: seleccionar una universidad → se ven sus grupos. En `/lineas-investigacion`: seleccionar una línea → se ven sus docentes | 

```
1. Abra /grupos
2. Seleccione un grupo: aparece la ficha + la lista de sus semilleros
3. Pulse «+ Agregar semillero»: aparece un mini-formulario EN LA MISMA PANTALLA
4. Llene y guarde: el semillero aparece en la lista
5. Mire el total_semilleros de la ficha: subio a 1 (lo hizo el disparador)
6. Retire el semillero: el contador vuelve a 0

```

## Fase 9 — El cierre

1. La regresión: la prueba de humo de la v1, completa

2. Los 18 criterios de `2_spec.md §5`, con `7_quickstart.md`

3. Apagar la API y recargar una interfaz: sigue en pie, con su aviso y el menú intacto

4. Verificar que los 80 SPs existen y que ningún repositorio tiene SQL directo

5. Commit y tag v2

```
# Los 80 SPs en la BD
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd `
  -S localhost -U sa -P "Aplicacionweb123!" -C -d investigacion_local `
  -Q "SELECT COUNT(*) FROM sys.procedures WHERE name LIKE 'sp_%'"
# → 80

# El trigger
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd `
  -S localhost -U sa -P "Aplicacionweb123!" -C -d investigacion_local `
  -Q "SELECT name FROM sys.triggers WHERE name = 'trg_contar_semilleros'"
# → 1 fila

# Ningún SQL directo en los 16 repositorios
cd api_investigacion\Repositorios
Select-String -Path *.cs -Pattern "SELECT |INSERT INTO |UPDATE .* SET |DELETE FROM " | Where-Object { $_.Line -notmatch "sp_" -and $_.Line -notmatch "EXEC" }
# → sin resultados

```

El criterio 18 va al final y se hace de verdad, porque es el único que prueba que la interfaz no supone que la API siempre responde.

## Resumen de las 9 fases

| Fase | Qué construye | Verificación clave | 
| ----- | ----- | ----- | 
| **0** | El punto de partida | La v1 funciona | 
| **1** | Los 80 SPs + el trigger | `COUNT(*)` de SPs = 80 · el trigger existe | 
| **2** | Migrar los 6 repos de la v1 a SPs | grep de SQL directo = 0 · regresión v1 pasa | 
| **3** | docente (rebanada completa) | 409 de la FK opcional · PUT 422 / PATCH 200 | 
| **4** | grupo_investigacion + semillero | total_semilleros cambia solo · 409 de la FK obligatoria | 
| **5** | Las 7 tablas puente | 409 de la pareja repetida · listar por los dos lados | 
| **6** | Front de las 3 con FK | Desplegables llenos · total_semilleros en la tabla pero no en el form | 
| **7** | Front de las 7 puentes | Dos desplegables · 409 con mensaje en castellano | 
| **8** | Los 3 maestro-detalle embebidos | Agregar hijo sin navegar · el contador sube solo | 
| **9** | El cierre | Los 18 criterios + tag v2 | 
