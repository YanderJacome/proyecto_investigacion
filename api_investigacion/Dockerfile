# =============================================================================
# Dockerfile de la API de Investigación
#
# Usamos la imagen del SDK (no la de runtime) porque el contenedor corre con
# `dotnet watch`: guardar un .cs recompila y reinicia la API automáticamente.
# Es el ciclo de desarrollo que pide el curso (Artículo 4).
# =============================================================================

FROM mcr.microsoft.com/dotnet/sdk:10.0

# Directorio de trabajo dentro del contenedor
WORKDIR /app

# Puerto que expone la API
EXPOSE 8070

# Le decimos a ASP.NET que escuche en el puerto 8070 dentro del contenedor
ENV ASPNETCORE_URLS=http://+:8070

# El "polling file watcher" es necesario cuando el código está montado como
# volumen (Docker Desktop en Windows no propaga eventos de sistema de archivos
# al contenedor). Sin esto, `dotnet watch` no detecta los cambios.
ENV DOTNET_USE_POLLING_FILE_WATCHER=1

# Copiamos el .csproj y restauramos los paquetes primero, para aprovechar
# la caché de capas de Docker (si no cambia el .csproj, no reinstala)
COPY ApiInvestigacion.csproj ./
RUN dotnet restore

# Copiamos el resto del código
COPY . ./

# Arrancamos con dotnet watch
CMD ["dotnet", "watch", "run", "--urls", "http://0.0.0.0:8070"]