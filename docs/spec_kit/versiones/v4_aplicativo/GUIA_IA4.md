# Versión 4 con IA — Guía para construir el aplicativo completo (Módulo Investigación)

La versión del aplicativo. Hasta aquí el sistema sabía guardar (v1, v2) y proteger (v3). Lo que no sabía era responder preguntas del negocio. Eso es lo que hace la v4.

## 1. Lo que debes saber antes de pedirle código a la IA

### El sobre de las consultas NO es el del CRUD
Si la IA se equivoca aquí, las pantallas saldrán vacías sin dar error.

| Versión | Estructura del sobre JSON |
|---|---|
| **CRUD (v1–v3)** | `{ "tabla": "...", "limite": 50, "total": 8, "datos": [...] }` |
| **Consultas (v4)** | `{ "consulta": "...", "total": 3, "datos": [...] }` |

### Una consulta que devuelve CERO filas no está rota
Con los datos sembrados, dos de las diez consultas devuelven vacío:
* `lineas-sin-docentes` → `total: 0` (todas las líneas tienen docentes, ¡buena noticia!).
* `grupos-sin-semilleros` → `total: 0` (todos los grupos tienen semilleros).

Es la lección de la versión. "Vacío" y "roto" se ven exactamente igual en pantalla. La única forma de distinguirlos es provocar el caso: crea una línea nueva, no le asignes docentes, y vuelve a consultar. Si sigue en cero, ahora sí está rota.

### El tropiezo del tipo (CAST)
En SQL Server, `COUNT()` devuelve un entero (`int`). Pero si la IA no usa `CAST`, el promedio se trunca o falla. La regla: **Toda columna de conteo debe llevar `CAST(COUNT(*) AS INT)`**.

## 2. El Prompt Definitivo para la IA
Copia y pega este mensaje completo como el primer mensaje en un chat nuevo (o en tu IDE agéntico):

```text
Actúa como un Arquitecto de Software Senior y mi asistente de programación experto en C# (.NET 10), ASP.NET Core, Dapper, SQL Server y Blazor Server. Vamos a construir la VERSIÓN 4 (el aplicativo completo) de un proyecto universitario. Te adjunto los 9 documentos del spec kit de la v4 (2_spec.md, 3_plan.md, 4_research.md, 5_data_model.md, 6_contracts.md, 7_quickstart.md, 8_tasks.md, 9_checklist.md y esta guía). Léelos todos antes de responder.

=== CONTEXTO DEL PROYECTO (LO QUE YA EXISTE) ===
La v1, v2 y v3 ya están construidas, probadas y funcionando. 
- La v1 y v2 crearon 16 tablas en SQL Server con sus llaves foráneas.
- La v3 agregó un sistema de seguridad completo (JWT, BCrypt, Roles y Permisos) y protegió los 70 endpoints existentes.
- El proyecto tiene una arquitectura estricta en 3 capas: Controlador -> Servicio -> Repositorio (Dapper).
- El frontend es Blazor Server y guarda el token en un EstadoSesion (scoped).
- La v4 NO CREA NI MODIFICA TABLAS. Su único objetivo es agregar 10 consultas SQL analíticas (con JOINs y GROUP BY) y un Tablero (Dashboard) para visualizarlas.

=== REGLAS DE TRABAJO (NO NEGOCIABLES) ===
Si en algún momento sientes la tentación de violar una de estas reglas, DETENTE y avísame:
1. Cero Entity Framework. Usamos Dapper y SQL a mano, siempre parametrizado. Los paquetes permitidos son los de la constitución.
2. Los modelos en Modelos/Consultas.cs deben ser `record` (inmutables) y no clases. Los nombres de las propiedades deben ser descriptivos y en PascalCase.
3. En el SQL (RepositorioConsultasSqlServer.cs):
   - Es OBLIGATORIO usar CAST(COUNT(*) AS INT) o CAST(SUM(...) AS INT) en todas las columnas de conteo. Si no lo haces, la app explotará o truncará datos.
   - Todos los SELECT deben tener ALIAS en PascalCase para que Dapper mapee correctamente a los records (ej. SELECT u.nombre AS Docente, COUNT(*) AS TotalGrupos).
   - Las consultas 7 y 8 (líneas sin docentes, grupos sin semilleros) buscan "ausencias". Usa LEFT JOIN de forma obligatoria.
   - Si usas STRING_AGG para concatenar roles, no uses DISTINCT (T-SQL no lo soporta).
4. En el Controlador (ConsultasController.cs):
   - Debe llevar [Authorize] y [ExigePermiso("interfaz.inicio")] (igual que en la v3).
   - Las rutas deben ser específicas para cada consulta (ej. [HttpGet("docentes-por-grupo")]).
   - El JSON de respuesta debe ser exactamente { "consulta": "...", "total": X, "datos": [...] }. NO uses el sobre del CRUD.
5. En el Frontend (Blazor Server):
   - El servicio ServicioConsultas.cs debe inyectar EstadoSesion y enviar el token JWT en la cabecera Bearer.
   - En Tablero.razor, las 10 peticiones deben lanzarse simultáneamente usando Task.WhenAll. NO las pidas en fila.
   - Los gráficos de barras deben ser CSS puro (un div con style="width: X%"). Cero librerías (Chart.js), cero CDN.
   - Si una consulta falla, la tarjeta de esa consulta debe mostrar un aviso rojo, pero las otras 9 deben renderizarse en pantalla sin problemas.

=== METODOLOGÍA DE TRABAJO ===
Sigue el documento 8_tasks.md FASE POR FASE, en orden estricto. Para cada fase:
a. Explícame en 3 o 4 líneas qué vamos a hacer y por qué.
b. Entrégame los archivos DE A UNO (primero la ruta exacta y luego el contenido completo de UN solo archivo).
c. Espera mi "listo" antes de darme el siguiente archivo de esa misma fase.
d. Al terminar la fase, dame el comando de verificación (curl, PowerShell o SQL) para comprobar que funciona.

=== ADVERTENCIAS FINALES ===
- No inventes nombres de tablas o columnas que no estén en los documentos. Revisa el 5_data_model.md.
- La IA anterior olvidó registrar los servicios en Program.cs. ¡No lo olvides tú!
- Recuerda que si el usuario está en el navegador, la sesión vive en el circuito. No uses localStorage.

Empieza: resume en 5 líneas qué haremos en esta v4 (para confirmar que entendiste el alcance) y luego arranca con la Fase 1 (Los 10 records en Modelos/Consultas.cs).
```

## 3. Qué hacer cuando la IA te dé el código

| Paso | Acción a realizar |
|---|---|
| **1. Revisa el SQL** | Abre `RepositorioConsultasSqlServer.cs` (cuando lleguemos a la Fase 3) y verifica con tus propios ojos que los `JOIN` estén bien. Si falta un `CAST`, exígele a la IA que lo agregue. |
| **2. Revisa el Frontend** | Cuando lleguemos a la Fase 6, asegúrate de que el `ServicioConsultas.cs` del front inyecte el token (como hicimos en la v3) o de lo contrario la API te responderá `401`. |
| **3. Prueba con `7_quickstart.md`** | No avances a la Fase 7 sin haber corrido las pruebas de los Criterios 1 al 5. |

## 4. Cuándo está terminada la versión

* [ ] Las 10 consultas responden `200` en Swagger.
* [ ] Las consultas 7 y 8 (que dan vacío) se probaron creando un registro para ver que sí cambian.
* [ ] El tablero muestra los gráficos de barras CSS puro.
* [ ] La regresión de v1, v2 y v3 pasa completa.

```powershell
git tag -a v4 -m "Version 4: el aplicativo completo"
git push origin v4
```
