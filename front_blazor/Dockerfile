# =============================================================================
# Dockerfile del FRONT (Blazor Server)
#
# Igual que la API: imagen del SDK con `dotnet watch` para recompilar al
# guardar. El front NO tiene paquetes de acceso a datos (Artículo 1.1).
# =============================================================================

FROM mcr.microsoft.com/dotnet/sdk:10.0

WORKDIR /app

EXPOSE 8071

ENV ASPNETCORE_URLS=http://+:8071
ENV DOTNET_USE_POLLING_FILE_WATCHER=1

COPY FrontInvestigacion.csproj ./
RUN dotnet restore

COPY . ./

CMD ["dotnet", "watch", "run", "--urls", "http://0.0.0.0:8071"]