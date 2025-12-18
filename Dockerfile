# ========================================
# DOCKERFILE PARA SISTEMA DE GESTIÓN DE TRÁMITES
# ASP.NET Core 9.0
# ========================================

# Etapa 1: Build - Compilar la aplicación
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar archivos de proyecto y restaurar dependencias (en orden de dependencias)
COPY ["SistemaGestionTramites.Domain/SistemaGestionTramites.Domain.csproj", "SistemaGestionTramites.Domain/"]
COPY ["SistemaGestionTramites.Infrastructure/SistemaGestionTramites.Infrastructure.csproj", "SistemaGestionTramites.Infrastructure/"]
COPY ["SistemaGestionTramites.Application/SistemaGestionTramites.Application.csproj", "SistemaGestionTramites.Application/"]
COPY ["SistemaGestionTramites.API/SistemaGestionTramites.API.csproj", "SistemaGestionTramites.API/"]

# Restaurar dependencias
RUN dotnet restore "SistemaGestionTramites.API/SistemaGestionTramites.API.csproj"

# Copiar todo el código fuente
COPY . .

# Compilar la aplicación en modo Release
WORKDIR /src/SistemaGestionTramites.API
RUN dotnet build "SistemaGestionTramites.API.csproj" -c Release -o /app/build

# Etapa 2: Publish - Publicar la aplicación
FROM build AS publish
RUN dotnet publish "SistemaGestionTramites.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 3: Runtime - Imagen final optimizada
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Exponer el puerto 8080 (puerto predeterminado de Cloud Run)
EXPOSE 8080
EXPOSE 8081

# Copiar los archivos publicados desde la etapa publish
COPY --from=publish /app/publish .

# Crear directorio para storage si no existe
RUN mkdir -p /app/storage

# Configurar variables de entorno
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Punto de entrada de la aplicación
ENTRYPOINT ["dotnet", "SistemaGestionTramites.API.dll"]
