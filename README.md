# Sistema de Gestión de Trámites - Backend

API REST para el Sistema de Gestión de Trámites desarrollada con .NET 9 y Clean Architecture.

## 🚀 Despliegue en Google Cloud Run

Este proyecto está configurado para despliegue automático en Google Cloud Run usando GitHub Actions.

### Configuración requerida en GitHub Secrets:

1. **GCP_SA_KEY**: Clave JSON de la cuenta de servicio de Google Cloud con permisos para:
   - Cloud Run Admin
   - Service Account User
   - Artifact Registry Writer
   - Storage Admin (opcional, para archivos)

### Variables de entorno necesarias:

- `PROJECT_ID`: ID del proyecto de Google Cloud (actual: `flash-adapter-424617-u4`)
- `SERVICE_NAME`: Nombre del servicio en Cloud Run (actual: `sistema-gestion-tramites-api`)
- `REGION`: Región de despliegue (actual: `us-central1`)

### Flujo de CI/CD:

1. **Build and Test**: Compila todos los proyectos y ejecuta tests (si existen)
2. **Deploy**: Construye imagen Docker y despliega en Cloud Run (solo en push a main/master)

## 🏗️ Arquitectura

- **SistemaGestionTramites.API**: Capa de presentación (Controllers, Middleware)
- **SistemaGestionTramites.Application**: Lógica de aplicación (Handlers, DTOs, Validators)
- **SistemaGestionTramites.Infrastructure**: Implementaciones (Data, Services, Storage)
- **SistemaGestionTramites.Domain**: Entidades y contratos (Interfaces, Enums)

## 📦 Stack Tecnológico

- .NET 9
- Entity Framework Core
- SQL Server
- SignalR (Notificaciones en tiempo real)
- JWT Authentication
- MediatR (CQRS)

## 🔧 Desarrollo Local

```bash
# Restaurar dependencias
dotnet restore

# Compilar
dotnet build

# Ejecutar
cd SistemaGestionTramites.API
dotnet run
```

## 🐳 Docker

```bash
# Construir imagen
docker build -t sistema-gestion-tramites-api .

# Ejecutar contenedor
docker run -p 8080:8080 sistema-gestion-tramites-api
```

## 📝 Base de Datos

Conexión de producción configurada en `appsettings.json`:
- Servidor: SQL5113.site4now.net
- Base de datos: db_ac27fb_sistemagestiontram

## 🔐 Seguridad

- Autenticación JWT
- CORS configurado
- Políticas de autorización por roles (Admin, User, Area)

## 📄 Licencia

Proyecto privado
