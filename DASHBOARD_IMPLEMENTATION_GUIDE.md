# 📊 Guía Completa de Implementación del Bounded Context Dashboard

## 📚 Tabla de Contenidos

1. [Introducción](#introducción)
2. [Estructura del Bounded Context](#estructura-del-bounded-context)
3. [Capa de Dominio (Domain)](#capa-de-dominio-domain)
4. [Capa de Aplicación (Application)](#capa-de-aplicación-application)
5. [Capa de Infraestructura (Infrastructure)](#capa-de-infraestructura-infrastructure)
6. [Capa de Interfaces (REST API)](#capa-de-interfaces-rest-api)
7. [Configuración e Integración](#configuración-e-integración)
8. [Cómo Usar el Dashboard](#cómo-usar-el-dashboard)
9. [Conceptos Clave para Estudiantes](#conceptos-clave-para-estudiantes)

---

## 🎯 Introducción

El **Dashboard Bounded Context** es un ejemplo completo de cómo implementar un módulo siguiendo los patrones:
- **DDD (Domain-Driven Design)**
- **CQRS (Command Query Responsibility Segregation)**
- **Arquitectura Hexagonal** (Puertos y Adaptadores)

### ¿Qué hace el Dashboard?

1. **Registra actividades del usuario** (Login, ViewTutorial, etc.)
2. **Obtiene estadísticas agregadas** de múltiples bounded contexts
3. **Provee análisis de datos** para el usuario autenticado
4. **Integra con IAM** para autenticación
5. **Consume datos** de Profiles y Publishing contexts

---

## 🏗️ Estructura del Bounded Context

```
Dashboard/
├── Domain/                              # Capa de Dominio
│   ├── Model/
│   │   ├── Aggregates/
│   │   │   ├── UserActivityLog.cs       # Agregado principal
│   │   │   └── UserActivityLogAudit.cs  # Propiedades de auditoría
│   │   ├── Commands/
│   │   │   └── LogUserActivityCommand.cs # Comando para escribir
│   │   ├── Queries/
│   │   │   ├── GetDashboardSummaryQuery.cs
│   │   │   ├── GetUserActivityLogsQuery.cs
│   │   │   └── GetActivityStatisticsQuery.cs
│   │   └── ValueObjects/
│   │       └── ActivityType.cs          # Value Object inmutable
│   ├── Repositories/
│   │   └── IUserActivityLogRepository.cs # Puerto (interfaz)
│   └── Services/
│       ├── IDashboardCommandService.cs
│       └── IDashboardQueryService.cs
│
├── Application/                         # Capa de Aplicación
│   └── Internal/
│       ├── CommandServices/
│       │   └── DashboardCommandService.cs # Lógica de negocio (Commands)
│       └── QueryServices/
│           └── DashboardQueryService.cs    # Lógica de negocio (Queries)
│
├── Infrastructure/                      # Capa de Infraestructura
│   ├── Persistence/
│   │   └── EFC/
│   │       ├── Repositories/
│   │       │   └── UserActivityLogRepository.cs # Adaptador (Entity Framework)
│   │       └── Configuration/
│   │           └── Extensions/
│   │               └── ModelBuilderExtensions.cs # Configuración de BD
│   └── Interfaces/
│       └── ASP/
│           └── Configuration/
│               └── Extensions/
│                   └── WebApplicationBuilderExtensions.cs # DI
│
└── Interfaces/                          # Capa de Interfaces
    └── REST/
        ├── Resources/                   # DTOs para API
        │   ├── LogActivityResource.cs
        │   └── ActivityLogResource.cs
        ├── Transform/                   # Assemblers (Transformadores)
        │   ├── LogUserActivityCommandFromResourceAssembler.cs
        │   └── ActivityLogResourceFromEntityAssembler.cs
        └── DashboardController.cs       # Controlador REST
```

---

## 🎨 Capa de Dominio (Domain)

### 1. Agregado: UserActivityLog

El **Agregado** es la entidad raíz que protege la consistencia del dominio.

**Archivo**: `Dashboard/Domain/Model/Aggregates/UserActivityLog.cs`

```csharp
public partial class UserActivityLog
{
    // Constructor que recibe parámetros individuales
    public UserActivityLog(int userId, string activityType, string description)
    {
        UserId = userId;
        ActivityType = new ActivityType(activityType);  // Value Object
        Description = description;
        Timestamp = DateTime.UtcNow;
    }

    // Constructor que recibe un Command (patrón CQRS)
    public UserActivityLog(LogUserActivityCommand command)
        : this(command.UserId, command.ActivityType, command.Description)
    {
    }

    // Propiedades con encapsulamiento
    public int Id { get; }                              // Auto-generado por BD
    public int UserId { get; private set; }            // Solo modificable internamente
    public ActivityType ActivityType { get; private set; }
    public string Description { get; private set; }
    public DateTime Timestamp { get; private set; }
}
```

**Conceptos clave:**
- `private set`: Solo la clase puede modificar estos valores
- `ActivityType`: Es un **Value Object** (objeto de valor inmutable)
- `partial class`: Permite dividir la clase en múltiples archivos

### 2. Value Object: ActivityType

Los **Value Objects** son inmutables y se comparan por valor, no por identidad.

**Archivo**: `Dashboard/Domain/Model/ValueObjects/ActivityType.cs`

```csharp
public record ActivityType
{
    public ActivityType(string type)
    {
        if (string.IsNullOrWhiteSpace(type))
            throw new ArgumentException("Activity type cannot be empty");

        Type = type;
    }

    public string Type { get; init; }  // init: solo se puede asignar en construcción

    // Valores predefinidos (patrón Factory)
    public static ActivityType Login => new("Login");
    public static ActivityType ViewTutorial => new("ViewTutorial");
    public static ActivityType CreateProfile => new("CreateProfile");
}
```

**Conceptos clave:**
- `record`: Tipo inmutable que compara por valor
- `init`: Propiedad de solo inicialización
- **Factory pattern**: `ActivityType.Login` crea instancias predefinidas

### 3. Commands (CQRS - Escritura)

Los **Commands** representan intenciones de cambiar el estado del sistema.

**Archivo**: `Dashboard/Domain/Model/Commands/LogUserActivityCommand.cs`

```csharp
public record LogUserActivityCommand(int UserId, string ActivityType, string Description);
```

**Sintaxis**: `record` con constructor primario crea propiedades automáticamente.

### 4. Queries (CQRS - Lectura)

Las **Queries** representan peticiones de información sin modificar el estado.

**Archivo**: `Dashboard/Domain/Model/Queries/GetDashboardSummaryQuery.cs`

```csharp
public record GetDashboardSummaryQuery(int UserId);
```

**Archivo**: `Dashboard/Domain/Model/Queries/GetUserActivityLogsQuery.cs`

```csharp
public record GetUserActivityLogsQuery(int UserId, int? Limit = 50);
```

**Concepto**: `int?` significa "int nullable" - puede ser un número o null.

### 5. Repository (Puerto - Interfaz)

El **Repository** abstrae cómo se persisten los datos (patrón Hexagonal).

**Archivo**: `Dashboard/Domain/Repositories/IUserActivityLogRepository.cs`

```csharp
public interface IUserActivityLogRepository : IBaseRepository<UserActivityLog>
{
    // Métodos específicos del dominio Dashboard
    Task<IEnumerable<UserActivityLog>> FindByUserIdAsync(int userId, int? limit = null);
    Task<int> CountByUserIdAndTypeAsync(int userId, string activityType);
    Task<int> CountByUserIdAsync(int userId);
    Task<IEnumerable<UserActivityLog>> FindByUserIdAndDateRangeAsync(
        int userId, DateTime startDate, DateTime endDate);
}
```

**Conceptos clave:**
- `Task<T>`: Operación asíncrona que devuelve tipo T
- `IEnumerable<T>`: Colección de elementos tipo T
- La interfaz hereda de `IBaseRepository<T>` (operaciones CRUD básicas)

---

## ⚙️ Capa de Aplicación (Application)

### 1. Command Service (Maneja Commands - Escritura)

**Archivo**: `Dashboard/Application/Internal/CommandServices/DashboardCommandService.cs`

```csharp
public class DashboardCommandService(
    IUserActivityLogRepository userActivityLogRepository,
    IUnitOfWork unitOfWork)
    : IDashboardCommandService
{
    public async Task<UserActivityLog?> Handle(LogUserActivityCommand command)
    {
        // 1. Crear el agregado desde el command
        var activityLog = new UserActivityLog(command);

        try
        {
            // 2. Persistir usando el repositorio
            await userActivityLogRepository.AddAsync(activityLog);

            // 3. Guardar cambios (Unit of Work pattern)
            await unitOfWork.CompleteAsync();

            return activityLog;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error logging activity: {e.Message}");
            return null;
        }
    }
}
```

**Conceptos clave:**
- **Constructor primario**: `public class Service(IDependency dep)` inyecta dependencias
- **Unit of Work**: Agrupa múltiples operaciones en una transacción
- `async/await`: Programación asíncrona para mejor performance

### 2. Query Service (Maneja Queries - Lectura)

**Archivo**: `Dashboard/Application/Internal/QueryServices/DashboardQueryService.cs`

```csharp
public class DashboardQueryService(
    IUserActivityLogRepository userActivityLogRepository,
    IIamContextFacade iamContextFacade,           // ACL para IAM
    IProfileQueryService profileQueryService,      // Servicio de Profiles
    ITutorialQueryService tutorialQueryService)    // Servicio de Publishing
    : IDashboardQueryService
{
    public async Task<object> Handle(GetDashboardSummaryQuery query)
    {
        // 1. Obtener datos del contexto IAM usando ACL
        var username = await iamContextFacade.FetchUsernameByUserId(query.UserId);

        // 2. Obtener perfil del usuario
        var profile = await profileQueryService.Handle(
            new GetProfileByIdQuery(query.UserId));

        // 3. Calcular estadísticas
        var totalActivities = await userActivityLogRepository.CountByUserIdAsync(query.UserId);
        var loginCount = await userActivityLogRepository.CountByUserIdAndTypeAsync(
            query.UserId, "Login");

        // 4. Obtener actividades recientes
        var recentActivities = await userActivityLogRepository.FindByUserIdAsync(
            query.UserId, 10);

        // 5. Crear objeto de resumen (DTO anónimo)
        var dashboardSummary = new
        {
            UserId = query.UserId,
            Username = username,
            ProfileData = profile != null ? new
            {
                profile.FullName,
                profile.EmailAddress
            } : null,
            Statistics = new
            {
                TotalActivities = totalActivities,
                LoginCount = loginCount
            },
            RecentActivities = recentActivities.Select(a => new
            {
                a.Id,
                a.ActivityType.Type,
                a.Description,
                a.Timestamp
            }).ToList()
        };

        return dashboardSummary;
    }
}
```

**Conceptos clave:**
- **ACL (Anti-Corruption Layer)**: `IIamContextFacade` protege de dependencias directas
- **Agregación de datos**: Combina información de múltiples bounded contexts
- **Objetos anónimos**: `new { Propiedad = valor }` crea DTOs temporales
- **LINQ**: `Select()`, `ToList()` transforman colecciones

---

## 🔧 Capa de Infraestructura (Infrastructure)

### 1. Repository Implementation (Adaptador)

**Archivo**: `Dashboard/Infrastructure/Persistence/EFC/Repositories/UserActivityLogRepository.cs`

```csharp
public class UserActivityLogRepository(AppDbContext context)
    : BaseRepository<UserActivityLog>(context), IUserActivityLogRepository
{
    public async Task<IEnumerable<UserActivityLog>> FindByUserIdAsync(
        int userId, int? limit = null)
    {
        var query = Context.Set<UserActivityLog>()
            .Where(log => log.UserId == userId)           // Filtrar por usuario
            .OrderByDescending(log => log.Timestamp);     // Más recientes primero

        if (limit.HasValue)
            query = (IOrderedQueryable<UserActivityLog>)query.Take(limit.Value);

        return await query.ToListAsync();  // Ejecutar query en BD
    }

    public async Task<int> CountByUserIdAsync(int userId)
    {
        return await Context.Set<UserActivityLog>()
            .CountAsync(log => log.UserId == userId);
    }
}
```

**Conceptos clave:**
- **Entity Framework Core**: ORM para acceder a la base de datos
- `Context.Set<T>()`: Accede a la tabla de entidades tipo T
- **LINQ to Entities**: `Where()`, `OrderBy()`, `Count()` se traducen a SQL
- `ToListAsync()`: Ejecuta la query de forma asíncrona

### 2. Configuración de Entity Framework

**Archivo**: `Dashboard/Infrastructure/Persistence/EFC/Configuration/Extensions/ModelBuilderExtensions.cs`

```csharp
public static void ConfigureDashboardContext(this ModelBuilder builder)
{
    builder.Entity<UserActivityLog>(entity =>
    {
        // Nombre de la tabla en la BD
        entity.ToTable("UserActivityLogs");

        // Llave primaria
        entity.HasKey(e => e.Id);

        // Configurar propiedades
        entity.Property(e => e.Id)
            .IsRequired()
            .ValueGeneratedOnAdd();  // Auto-incremento

        entity.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(500);

        // Value Object como columna embebida
        entity.OwnsOne(e => e.ActivityType, activityType =>
        {
            activityType.Property(at => at.Type)
                .HasColumnName("ActivityType")
                .IsRequired()
                .HasMaxLength(50);
        });

        // Índices para mejorar performance de queries
        entity.HasIndex(e => e.UserId);
        entity.HasIndex(e => e.Timestamp);
    });
}
```

**Conceptos clave:**
- **Fluent API**: Configuración de EF usando métodos encadenados
- `OwnsOne()`: Mapea Value Objects como columnas de la misma tabla
- **Índices**: Mejoran velocidad de búsquedas en columnas específicas

### 3. Dependency Injection Configuration

**Archivo**: `Dashboard/Infrastructure/Interfaces/ASP/Configuration/Extensions/WebApplicationBuilderExtensions.cs`

```csharp
public static void AddDashboardContextServices(this WebApplicationBuilder builder)
{
    // Registrar repositorios
    builder.Services.AddScoped<IUserActivityLogRepository, UserActivityLogRepository>();

    // Registrar servicios CQRS
    builder.Services.AddScoped<IDashboardCommandService, DashboardCommandService>();
    builder.Services.AddScoped<IDashboardQueryService, DashboardQueryService>();
}
```

**Conceptos clave:**
- `AddScoped`: Crea una instancia por petición HTTP
- **Patrón**: `Interface → Implementación`
- El contenedor de DI resuelve dependencias automáticamente

---

## 🌐 Capa de Interfaces (REST API)

### 1. Resources (DTOs para API)

**Archivo**: `Dashboard/Interfaces/REST/Resources/LogActivityResource.cs`

```csharp
// Request DTO - Lo que el cliente envía
public record LogActivityResource(string ActivityType, string Description);
```

**Archivo**: `Dashboard/Interfaces/REST/Resources/ActivityLogResource.cs`

```csharp
// Response DTO - Lo que el servidor devuelve
public record ActivityLogResource(
    int Id,
    int UserId,
    string ActivityType,
    string Description,
    DateTime Timestamp);
```

### 2. Assemblers (Transformadores)

Los **Assemblers** convierten entre capas (REST ↔ Domain).

**Archivo**: `Dashboard/Interfaces/REST/Transform/LogUserActivityCommandFromResourceAssembler.cs`

```csharp
public static class LogUserActivityCommandFromResourceAssembler
{
    // Resource (REST) → Command (Domain)
    public static LogUserActivityCommand ToCommandFromResource(
        LogActivityResource resource,
        int userId)
    {
        return new LogUserActivityCommand(userId, resource.ActivityType, resource.Description);
    }
}
```

**Archivo**: `Dashboard/Interfaces/REST/Transform/ActivityLogResourceFromEntityAssembler.cs`

```csharp
public static class ActivityLogResourceFromEntityAssembler
{
    // Entity (Domain) → Resource (REST)
    public static ActivityLogResource ToResourceFromEntity(UserActivityLog entity)
    {
        return new ActivityLogResource(
            entity.Id,
            entity.UserId,
            entity.ActivityType.Type,  // Extrae el valor del Value Object
            entity.Description,
            entity.Timestamp);
    }
}
```

### 3. Controller (API Endpoints)

**Archivo**: `Dashboard/Interfaces/REST/DashboardController.cs`

```csharp
[Authorize]  // Requiere autenticación JWT
[ApiController]
[Route("api/v1/[controller]")]
public class DashboardController(
    IDashboardCommandService dashboardCommandService,
    IDashboardQueryService dashboardQueryService)
    : ControllerBase
{
    // GET: api/v1/dashboard/summary
    [HttpGet("summary")]
    public async Task<IActionResult> GetDashboardSummary()
    {
        // 1. Obtener usuario autenticado del middleware
        var authenticatedUser = HttpContext.Items["User"] as User;

        if (authenticatedUser == null)
            return Unauthorized(new { message = "User is not authenticated" });

        // 2. Crear y ejecutar query
        var query = new GetDashboardSummaryQuery(authenticatedUser.Id);
        var summary = await dashboardQueryService.Handle(query);

        // 3. Devolver resultado
        return Ok(summary);
    }

    // POST: api/v1/dashboard/log-activity
    [HttpPost("log-activity")]
    public async Task<IActionResult> LogUserActivity([FromBody] LogActivityResource resource)
    {
        // 1. Obtener usuario autenticado
        var authenticatedUser = HttpContext.Items["User"] as User;

        if (authenticatedUser == null)
            return Unauthorized();

        // 2. Transformar Resource → Command
        var command = LogUserActivityCommandFromResourceAssembler
            .ToCommandFromResource(resource, authenticatedUser.Id);

        // 3. Ejecutar comando
        var activityLog = await dashboardCommandService.Handle(command);

        if (activityLog == null)
            return BadRequest(new { message = "Failed to log activity" });

        // 4. Transformar Entity → Resource
        var activityResource = ActivityLogResourceFromEntityAssembler
            .ToResourceFromEntity(activityLog);

        // 5. Devolver resultado con status 201 Created
        return CreatedAtAction(nameof(GetUserActivityLogs),
                              new { limit = 1 },
                              activityResource);
    }
}
```

**Conceptos clave:**
- `[Authorize]`: Atributo que requiere JWT token
- `[HttpGet]`, `[HttpPost]`: Verbos HTTP
- `[FromBody]`: Datos vienen del cuerpo de la petición
- `HttpContext.Items["User"]`: Usuario guardado por el middleware
- `Ok()`, `Unauthorized()`, `BadRequest()`: Métodos helper para respuestas HTTP

---

## 🔌 Configuración e Integración

### 1. Actualizar AppDbContext

**Archivo**: `Shared/Infrastructure/Persistence/EFC/Configuration/AppDbContext.cs`

```csharp
using ACME.LearningCenterPlatform.API.Dashboard.Infrastructure.Persistence.EFC.Configuration.Extensions;

protected override void OnModelCreating(ModelBuilder builder)
{
    base.OnModelCreating(builder);

    builder.ApplyPublishingConfiguration();
    builder.ApplyProfilesConfiguration();
    builder.ApplyIamConfiguration();
    builder.ConfigureDashboardContext();  // ← Agregar esta línea

    builder.UseSnakeCaseNamingConvention();
}
```

### 2. Registrar en Program.cs

**Archivo**: `Program.cs`

```csharp
// 1. Agregar using
using ACME.LearningCenterPlatform.API.Dashboard.Infrastructure.Interfaces.ASP.Configuration.Extensions;

// 2. Registrar servicios (IMPORTANTE: después de IAM)
builder.AddIamContextServices();
builder.AddDashboardContextServices();  // ← Agregar esta línea
```

**IMPORTANTE**: El Dashboard debe registrarse **después de IAM** porque depende de `IIamContextFacade`.

---

## 🚀 Cómo Usar el Dashboard

### 1. Autenticarse (Obtener JWT Token)

```bash
POST http://localhost:5000/api/v1/authentication/sign-in
Content-Type: application/json

{
  "username": "john",
  "password": "password123"
}
```

**Respuesta:**
```json
{
  "id": 1,
  "username": "john",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

### 2. Obtener Dashboard Summary

```bash
GET http://localhost:5000/api/v1/dashboard/summary
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Respuesta:**
```json
{
  "userId": 1,
  "username": "john",
  "profileData": {
    "fullName": "John Doe",
    "emailAddress": "john@example.com"
  },
  "statistics": {
    "totalActivities": 45,
    "loginCount": 12,
    "tutorialsViewedCount": 20
  },
  "recentActivities": [
    {
      "id": 45,
      "type": "ViewTutorial",
      "description": "Viewed tutorial: Introduction to C#",
      "timestamp": "2025-11-14T10:30:00Z"
    }
  ]
}
```

### 3. Registrar una Actividad

```bash
POST http://localhost:5000/api/v1/dashboard/log-activity
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "activityType": "ViewTutorial",
  "description": "Viewed tutorial: Advanced DDD Patterns"
}
```

### 4. Obtener Estadísticas

```bash
GET http://localhost:5000/api/v1/dashboard/statistics?startDate=2025-11-01&endDate=2025-11-14
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Respuesta:**
```json
{
  "period": {
    "startDate": "2025-11-01",
    "endDate": "2025-11-14"
  },
  "totalActivities": 45,
  "activityBreakdown": [
    { "activityType": "ViewTutorial", "count": 20 },
    { "activityType": "Login", "count": 12 },
    { "activityType": "CreateProfile", "count": 1 }
  ],
  "dailyActivity": [
    { "date": "2025-11-01", "count": 5 },
    { "date": "2025-11-02", "count": 8 }
  ],
  "averageDailyActivities": 3.21,
  "mostActiveDay": {
    "date": "2025-11-05",
    "count": 12
  }
}
```

---

## 🎓 Conceptos Clave para Estudiantes

### 1. DDD (Domain-Driven Design)

| Concepto | Archivo | Descripción |
|----------|---------|-------------|
| **Aggregate Root** | `UserActivityLog.cs` | Entidad principal que protege consistencia |
| **Value Object** | `ActivityType.cs` | Objeto inmutable comparado por valor |
| **Repository** | `IUserActivityLogRepository.cs` | Abstracción para persistencia |
| **Domain Service** | `IDashboardQueryService.cs` | Lógica de negocio compleja |

### 2. CQRS (Command Query Responsibility Segregation)

| Tipo | Archivo | Propósito |
|------|---------|-----------|
| **Command** | `LogUserActivityCommand.cs` | Modifica estado del sistema |
| **Query** | `GetDashboardSummaryQuery.cs` | Solo lee datos |
| **Command Service** | `DashboardCommandService.cs` | Maneja Commands |
| **Query Service** | `DashboardQueryService.cs` | Maneja Queries |

### 3. Arquitectura Hexagonal

| Concepto | Ejemplo | Descripción |
|----------|---------|-------------|
| **Puerto (Interface)** | `IUserActivityLogRepository` | Define QUÉ hace |
| **Adaptador (Implementation)** | `UserActivityLogRepository` | Define CÓMO lo hace |
| **ACL (Anti-Corruption Layer)** | `IIamContextFacade` | Protege de dependencias externas |

### 4. Patrones de Diseño Utilizados

- **Repository Pattern**: Abstrae persistencia de datos
- **Unit of Work**: Agrupa operaciones en transacciones
- **Dependency Injection**: Inyecta dependencias en constructores
- **DTO Pattern**: Transforma datos entre capas (Resources, Assemblers)
- **Factory Pattern**: `ActivityType.Login` crea instancias predefinidas
- **CQRS Pattern**: Separa lectura de escritura

### 5. Sintaxis C# Moderna

```csharp
// Constructor primario (C# 12)
public class Service(IDependency dep) { }

// Records (inmutables)
public record Command(string Property);

// Nullable reference types
Task<User?> FindUser();  // Puede devolver null

// Init-only properties
public string Name { get; init; }

// Objetos anónimos
var obj = new { Property = "value" };

// Pattern matching
if (user is not null) { }

// Operador null-coalescing
return result ?? defaultValue;
```

---

## ✅ Checklist de Implementación

Cuando crees un nuevo bounded context, asegúrate de:

- [ ] Crear estructura de carpetas siguiendo el patrón
- [ ] Implementar Aggregates con encapsulamiento (`private set`)
- [ ] Crear Commands y Queries como `record`
- [ ] Definir interfaces de Repository (puertos)
- [ ] Implementar Command y Query Services
- [ ] Crear Repositories con Entity Framework (adaptadores)
- [ ] Configurar Entity Framework (ModelBuilderExtensions)
- [ ] Crear Resources (DTOs) para la API
- [ ] Crear Assemblers para transformar entre capas
- [ ] Implementar Controllers con `[Authorize]`
- [ ] Registrar servicios en WebApplicationBuilderExtensions
- [ ] Actualizar AppDbContext con la configuración
- [ ] Registrar en Program.cs (después de dependencias)
- [ ] Crear migraciones de base de datos
- [ ] Probar endpoints con Swagger/Postman

---

## 🎯 Conclusión

Has aprendido a crear un **bounded context completo** siguiendo los patrones profesionales:

✅ **DDD**: Dominio en el centro, encapsulamiento, Value Objects
✅ **CQRS**: Separación de lecturas y escrituras
✅ **Arquitectura Hexagonal**: Puertos (interfaces) y Adaptadores (implementaciones)
✅ **Integración**: Uso de ACL para comunicación entre contextos
✅ **Autenticación**: Integración con IAM y JWT
✅ **Buenas prácticas**: Inyección de dependencias, async/await, LINQ

Este patrón es reutilizable para cualquier nuevo módulo que necesites crear.
