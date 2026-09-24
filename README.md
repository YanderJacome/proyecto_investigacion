# Proyecto Investigación — Versión 1: Catálogos

API REST + Front Blazor Server para los **6 catálogos del módulo Investigación**,
construida siguiendo la metodología del curso al pie de la letra.

---

## 1. Arranque: un solo comando

Solo hace falta **Docker Desktop**. No hay que instalar .NET ni SQL Server.

```powershell
git clone https://github.com/YanderJacome/proyecto_investigacion.git
cd proyecto_investigacion
docker compose up -d --build
```
| Qué | Dónde |
|---|---|
| **LA PANTALLA** *(lo que ve el usuario)* | http://localhost:8071 |
| **API — diagnóstico** | http://localhost:8070/ |
| **Documentación interactiva** | http://localhost:8070/swagger |
| **Áreas de conocimiento** | http://localhost:8071/areas-de-conocimiento |
| **ODS** | http://localhost:8071/ods |
| **Áreas de aplicación** | http://localhost:8071/areas-aplicacion |
| **Términos clave** | http://localhost:8071/terminos-clave |
| **Universidades** | http://localhost:8071/universidades |
| **Líneas de investigación** | http://localhost:8071/lineas-investigacion |
| **SQL Server** *(SSMS o SQLTools, opcional)* | `localhost,11470` · usuario `sa` |

**Pruebe la joya didáctica de la v1:** un `PUT` sin uno de los campos  
responde **422**; el **mismo cuerpo** enviado por `PATCH` responde **200**.  
Esa diferencia es parte de lo que enseña esta versión.

> **¿La contraseña de la base?** Está a la vista en el  
> `docker-compose.yml`. Es una excepción **declarada** (Artículo 7 de la  
> [constitución](https://docs/spec_kit/1_constitution.md)): este repositorio es una  
> plantilla que corre en contenedores desechables y nunca se despliega.  
> **En un proyecto real eso no se copia:** ahí los secretos van en un  
> `.env` fuera de git.

### Los días siguientes

```powershell
docker compose up -d           # encender
docker compose down            # apagar (los datos se conservan)
docker compose down -v         # resetear la base a su estado original
```
Si edita un `.cs` o un `.razor`, **no hay que hacer nada**: el código está  
montado y `dotnet watch` recompila y reinicia solo.

----------

## 2. Qué construye la versión 1

El CRUD completo de **las 6 tablas sin clave foránea saliente** del módulo  
Investigación, de punta a punta: controlador, servicio, repositorio,  
interfaces, peticiones por verbo, **y una pantalla en Blazor** por cada una.

| Tabla | Filas | PK | Notas |
|---|---|---|---|
| **`area_conocimiento`** | 218 | texto (`1A01`) | Catálogo oficial |
| **`objetivo_desarrollo_sostenible`** | 17 | int | ODS oficiales |
| **`area_aplicacion`** | 21 | int | Sectores económicos |
| **`termino_clave`** | 0 | texto | Vacío en el catálogo de referencia |
| **`universidad`** | 6 | int | Universidades de referencia |
| **`linea_investigacion`** | 0 | int `IDENTITY` | El `POST` no envía `id` |

**42 endpoints** en total (7 por tabla) y **6 pantallas** con su ciclo CRUD  
completo.

Las tablas con FK salientes (`docente`, `grupo_investigacion`, `semillero`  
y las relaciones muchos-a-muchos) son territorio de la v2 y v3. **No se  
anticipan** (Artículo 1 de la constitución).

## 3. Estructura

```
mi_v1_catalogos/
├── db/                                 el script y su inicializador (artefacto DADO)
├── api_investigacion/
│   ├── Controllers/                    CAPA 1: HTTP — 6 controladores, 42 endpoints
│   ├── Peticiones/                     la frontera de entrada: valida el cuerpo → 422
│   ├── Modelos/                        las 6 entidades
│   ├── Servicios/                      CAPA 2: negocio — no conoce HTTP ni el motor
│   ├── Repositorios/                   CAPA 3: datos — el SQL con Dapper
│   ├── Excepciones/                    cómo el negocio avisa un 404 sin hablar de HTTP
│   └── pruebas/                        el servicio con un repositorio de mentiras
├── front_blazor/                       el front (Blazor Server) — TERCER PROCESO
│   ├── Servicios/                      un servicio HTTP por recurso (6)
│   └── Components/Pages/               una pantalla por recurso (6)
├── docs/spec_kit/                      LA FUENTE DE VERDAD (ver abajo)
├── pruebas_humo/                       prueba de humo del front (python)
└── docker-compose.yml                  TODO el sistema declarado en un archivo
```
**La regla de lectura:** el sistema vive en `docker-compose.yml`, la API en  
`api_investigacion/` (una carpeta por capa), el front en `front_blazor/`, y  
**todo lo que explica** vive en `docs/`.

----------

## 4. El spec kit: lo que se escribió ANTES del código

| Documento | Qué contiene |
|---|---|
| **`1_constitution.md`** | Las 11 reglas permanentes del proyecto |
| **`2_spec.md`** | QUÉ construir, los 11 criterios de aceptación y las Clarificaciones (C1 a C10) |
| **`3_plan.md`** | CÓMO: capas, decisiones y el Chequeo de constitución |
| **`4_research.md`** | Las decisiones con la alternativa que se descartó (D-v1-1 a D-v1-11) |
| **`5_data_model.md`** | Las 6 tablas, sus semillas exactas y quién no puede escribir qué |
| **`6_contracts.md`** | Los 42 endpoints con TODOS sus códigos de respuesta |
| **`7_quickstart.md`** | El smoke test, comando por comando |
| **`8_tasks.md`** | Las 9 fases de construcción, cada una con su compuerta |
| **`9_checklist.md`** | La lista con la que se revisa la spec antes de programar |
| **`GUIA_IA1.md`** | Cómo reconstruir esta versión con ayuda de IA |

## 5. La arquitectura en una imagen

```

HTTP → Controller (valida el body contra la PETICIÓN → 422)
 → IServicio<Entidad>       (interfaz — reglas de negocio)
 → IRepositorio<Entidad>    (interfaz — el servicio no sabe qué motor hay)
 → Repositorio<Entidad>SqlServer  (Dapper, SQL a mano parametrizado)
 → la base de datos
```
Y en el front:

```

FRONT Blazor (:8071) ──HTTP──> API C# (:8070) ──SQL──> SQL Server (:11470)

El front **no tiene línea hacia la base de datos** — se demuestra apagando  
la API (criterio 11 de la spec).
```
----------

## 6. Cómo probar

```powershell

# Smoke test de la API (con curl)
curl.exe http://localhost:8070/
curl.exe http://localhost:8070/api/area_conocimiento
curl.exe http://localhost:8070/api/linea_investigacion
# Prueba de humo del front (requiere Python)
py pruebas_humo\humo_front.py
```
El smoke test completo está en  
[7_quickstart.md](https://docs/spec_kit/versiones/v1_catalogos/7_quickstart.md).

## 7. Stack

| Pieza | Elección |
|---|---|
| **Lenguaje / framework** | C# / ASP.NET Core (.NET 10) |
| **Acceso a datos** | Dapper + `Microsoft.Data.SqlClient`, SQL a mano parametrizado |
| **Motor** | SQL Server 2022 en contenedor |
| **Documentación** | Swashbuckle (Swagger) en `/swagger` |
| **Front** | Blazor Server (.NET 10), proyecto propio |
| **Orquestación** | Docker Compose, 4 servicios |

## 8. Versión

**v1** — Catálogos del módulo Investigación. Cerrada con tag `v1`.

Próximas versiones (fuera del alcance de la v1):

-   **v2**: tablas con FK (`docente`, `grupo_investigacion`, `semillero`)
    
-   **v3**: tablas puente + autenticación JWT
    
-   **v4**: dashboard y consultas multitabla
    

----------

## 9. Créditos

Proyecto de aula del curso de **Aplicaciones y Servicios Web**,  
construido siguiendo la metodología del módulo Investigación.  
El ejemplo de referencia del profesor está en  
`https://github.com/ccastro2050/proyecto_investigacion1`.

Este repositorio es la **adaptación del ejemplo a las 6 tablas sin FK**  
del módulo, con front Blazor de 6 pantallas.