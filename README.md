# Tarker.Booking

Proyecto de ejemplo: API de reservas (`Tarker.Booking`). Estrucutra del proyecto separadas por capas:

- `Tarker.Booking.Api` – Web API (punto de entrada)
- `Tarker.Booking.Application` – Lógica de aplicación (comandos, queries, validadores, AutoMapper)
- `Tarker.Booking.Domain` – Entidades, modelos y enums
- `Tarker.Booking.Persistence` – Acceso a datos (EF Core `DbContext`)
- `Tarker.Booking.Common` y `Tarker.Booking.External` – utilidades e integraciones externas

## Requisitos

- .NET SDK (version compatible con el proyecto, p. ej. .NET 7/8 según el `TargetFramework` en los `.csproj`).
- SQL Server (para la base de datos) o usar un proveedor en memoria para pruebas.

## Configuración

- No subir credenciales reales al repositorio. Revisa `appsettings.json.example` para ver la plantilla de configuración.
- La key de conexión usada en el proyecto es `SQLConnectionStrings` (revisa `src/Tarker.Booking.Persistence/DependencyInjectionService.cs`).
- Para desarrollo local se recomienda usar `dotnet user-secrets` o variables de entorno.

Ejemplo (PowerShell) para configurar variable de entorno temporalmente:

```powershell
$env:SQLConnectionStrings = "Server=.;Database=TarkerBookingDb;User Id=sa;Password=YourPassword;"
dotnet run --project src/Tarker.Booking.Api
```

## Comandos comunes

- Restaurar paquetes:

```powershell
dotnet restore
```

- Compilar solución:

```powershell
dotnet build
```

- Ejecutar la API (desde la raíz del repo):

```powershell
dotnet run --project src/Tarker.Booking.Api
```

## Notas sobre desarrollo

- Validadores: FluentValidation está integrado en `Tarker.Booking.Application`.
- Mapeo: AutoMapper se registra en `DependencyInjectionService` de la capa `Application`.
- Manejo de errores: `ExceptionManager` está configurado como `TypeFilter` en los controladores.
- Rutas importantes: `BookingController` expone endpoints bajo `api/v1/booking`.
