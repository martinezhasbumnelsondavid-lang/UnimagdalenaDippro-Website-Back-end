# Documentación de Implementación
## Sistema Backend DIPPRO Website

---

## 5.4. Fase de Implementación

### Introducción

La implementación del sistema backend DIPPRO Website se llevó a cabo siguiendo una metodología estructurada, comenzando con el scaffolding inicial generado por las herramientas de desarrollo, sobre el cual se construyó la funcionalidad completa del sistema. Este documento describe el proceso de implementación, la estructura del proyecto, y los aspectos técnicos más relevantes.

---

## 1. SCAFFOLDING Y ESTRUCTURA INICIAL

### 1.1 Generación del Proyecto Base

El proyecto se inició utilizando el template de ASP.NET Core Web API, que proporciona la estructura base necesaria para una aplicación web moderna.

**Comando de generación inicial:**
```bash
dotnet new webapi -n dippro-website-backEnd
```

Este comando generó automáticamente:
- Estructura de carpetas básica
- Archivo `Program.cs` con configuración inicial
- Archivos de configuración (`appsettings.json`)
- Archivo de proyecto (`.csproj`)
- Configuración de launch settings

### 1.2 Estructura del Proyecto Generada

La estructura inicial del proyecto se organizó siguiendo los principios de arquitectura en capas:

```
dippro-website-backEnd/
├── Controllers/          # Capa de Presentación
├── Services/            # Capa de Lógica de Negocio
├── Models/              # Entidades de Dominio
├── Data/                # Capa de Acceso a Datos
├── Dtos/                # Data Transfer Objects
├── Mapping/             # Configuración de AutoMapper
├── Middleware/          # Middleware personalizado
├── Migrations/          # Migraciones de base de datos
├── wwwroot/             # Archivos estáticos
└── Properties/          # Configuraciones del proyecto
```

**Justificación de la estructura:**
Esta organización facilita la separación de responsabilidades, mejora la mantenibilidad y permite escalar el proyecto de forma ordenada. Cada carpeta tiene un propósito específico dentro de la arquitectura en capas.

### 1.3 Scaffolding de Base de Datos (Entity Framework Migrations)

El scaffolding de la base de datos se realizó mediante Entity Framework Core Migrations, que permite versionar el esquema de base de datos mediante código.

#### Migración Inicial

La primera migración (`InitialMigration`) creó la estructura base de la base de datos:

```csharp
// Migrations/20251015165641_InitialMigration.cs
public partial class InitialMigration : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Slides",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Slides", x => x.Id);
            });
    }
}
```

**Proceso de generación:**
1. Se crearon los modelos (Entities) en la carpeta `Models/`
2. Se configuró el `SliderDbContext` con todos los `DbSet`
3. Se ejecutó el comando: `dotnet ef migrations add InitialMigration`
4. Entity Framework generó automáticamente el código SQL necesario

**Evolución del esquema:**
A lo largo del desarrollo se crearon **32 migraciones** que reflejan la evolución del sistema:

- `InitialMigration`: Estructura base
- `AddStatisticsTable`: Tabla de estadísticas
- `AddTeamMemberTable`: Gestión de equipo
- `AddCalendarTables`: Sistema de calendario
- `AddFeaturedCompaniesTables`: Empresas destacadas
- `AddConvocatoriasTables`: Sistema de convocatorias
- `AddStudentTestimoniesTables`: Testimonios de estudiantes
- `AddPerformanceIndexes`: Optimización de índices
- Y otras migraciones específicas por funcionalidad

**Ventajas del scaffolding de migraciones:**
- Control de versiones del esquema de base de datos
- Sincronización entre entornos (desarrollo, producción)
- Posibilidad de revertir cambios
- Documentación automática de cambios en el esquema

---

## 2. CONFIGURACIÓN INICIAL Y SETUP

### 2.1 Configuración de Dependencias (Program.cs)

El archivo `Program.cs` es el punto de entrada de la aplicación y contiene toda la configuración de servicios y middleware. Este archivo fue configurado manualmente para integrar todos los componentes del sistema.

#### Configuración de Servicios

```csharp
// Program.cs - Configuración de servicios mediante Dependency Injection
builder.Services.AddScoped<IAcademicProgramService, AcademicProgramService>();
builder.Services.AddScoped<IFacultyService, FacultyService>();
builder.Services.AddScoped<IConvocatoriaService, ConvocatoriaService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
// ... más de 30 servicios registrados
```

**Justificación:**
La inyección de dependencias permite desacoplar componentes, facilitar testing y gestionar el ciclo de vida de objetos. Todos los servicios se registran como `Scoped`, lo que significa que se crea una instancia por petición HTTP, optimizando el uso de recursos.

#### Configuración de Entity Framework Core

```csharp
// Program.cs - Configuración de DbContext con Connection Pooling
builder.Services.AddDbContextPool<SliderDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")),
    poolSize: 128);
```

**Justificación:**
- **Connection Pooling**: Reutiliza conexiones a la base de datos, mejorando significativamente el rendimiento
- **Pool Size 128**: Permite manejar hasta 128 peticiones simultáneas sin crear nuevas conexiones
- **Configuración desde appsettings.json**: Facilita el cambio entre entornos sin modificar código

#### Configuración de Autenticación JWT

```csharp
// Program.cs - Configuración de JWT Bearer Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidateAudience = true,
        ValidAudience = jwtSettings.Audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        RoleClaimType = ClaimTypes.Role,
        NameClaimType = ClaimTypes.Name
    };
});
```

**Justificación:**
Esta configuración establece JWT como el esquema de autenticación por defecto y define los parámetros de validación de tokens. La validación estricta (sin ClockSkew) asegura que los tokens expirados sean rechazados inmediatamente, mejorando la seguridad.

#### Configuración de CORS

```csharp
// Program.cs - Configuración de CORS para frontend React
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins(
                    "http://localhost:3000",  // Desarrollo local
                    "https://dippro-website-*.vercel.app"  // Producción Vercel
                )
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
});
```

**Justificación:**
CORS permite que el frontend React, desplegado en Vercel (diferente dominio), pueda realizar peticiones al backend. La configuración permite cualquier header y método, y permite credenciales (cookies, tokens) para mantener la sesión del usuario.

### 2.2 Configuración de Archivos (appsettings.json)

El archivo `appsettings.json` centraliza toda la configuración de la aplicación, separándola del código fuente.

#### Configuración de Base de Datos

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=SliderDB;User Id=sa;Password=YourStrongPassword123;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

**Justificación:**
- **MultipleActiveResultSets=true**: Permite múltiples consultas simultáneas en la misma conexión, mejorando el rendimiento
- **TrustServerCertificate=True**: Necesario para desarrollo local con certificados autofirmados
- La cadena de conexión se puede sobrescribir mediante variables de entorno en producción

#### Configuración de JWT

```json
{
  "JwtSettings": {
    "SecretKey": "X9XDt890LTQ6BbHzsmwvmIiGsf82SxULDb9Yfh0/VQc=",
    "Issuer": "dippro-website-backend",
    "Audience": "dippro-website-frontend",
    "AccessTokenExpiryMinutes": 15,
    "RefreshTokenExpiryDays": 7
  }
}
```

**Justificación:**
- **SecretKey**: Clave secreta para firmar tokens (debe ser segura y única en producción)
- **Issuer y Audience**: Identifican el emisor y receptor de los tokens, previniendo uso de tokens en sistemas no autorizados
- **AccessTokenExpiryMinutes: 15**: Tokens de acceso de corta duración para mayor seguridad
- **RefreshTokenExpiryDays: 7**: Tokens de refresco de mayor duración para mejor experiencia de usuario

#### Configuración de Seguridad

```json
{
  "Security": {
    "AllowedAdminEmail": "convocatoriasunimag@unimagdalena.edu.co",
    "MaxLoginAttempts": 5,
    "LockoutDurationMinutes": 30,
    "MaxFailedAttemptsForPermanentLock": 15
  },
  "RateLimiting": {
    "LoginMaxAttempts": 5,
    "LoginWindowMinutes": 15,
    "RefreshMaxAttempts": 10,
    "RefreshWindowHours": 1
  }
}
```

**Justificación:**
- **AllowedAdminEmail**: Restringe la creación de administradores a un email específico
- **MaxLoginAttempts**: Limita intentos de login antes de bloqueo temporal
- **Rate Limiting**: Previene ataques de fuerza bruta limitando peticiones por IP

---

## 3. IMPLEMENTACIÓN DE COMPONENTES PRINCIPALES

### 3.1 Implementación del Sistema de Autenticación

#### Servicio de Generación de Tokens JWT

**Código significativo:**

```csharp
// Services/auth/JwtTokenService.cs
public string GenerateAccessToken(int userId, string username, string email, 
    List<string> roles, List<string> permissions)
{
    var claims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
        new Claim(JwtRegisteredClaimNames.UniqueName, username),
        new Claim(JwtRegisteredClaimNames.Email, email),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim(JwtRegisteredClaimNames.Iat, 
            new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(), 
            ClaimValueTypes.Integer64)
    };
    
    // Agregar roles como claims
    foreach (var role in roles)
    {
        claims.Add(new Claim(ClaimTypes.Role, role));
        claims.Add(new Claim("role", role));
    }

    // Agregar permisos como JSON en un claim
    if (permissions.Any())
    {
        var permissionsJson = System.Text.Json.JsonSerializer.Serialize(permissions);
        claims.Add(new Claim("permissions", permissionsJson));
    }

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
    var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: _settings.Issuer,
        audience: _settings.Audience,
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(_settings.AccessTokenExpiryMinutes),
        signingCredentials: credentials
    );

    return new JwtSecurityTokenHandler().WriteToken(token);
}
```

**Explicación:**
Este método genera tokens JWT con la siguiente información:
- **Sub (Subject)**: ID del usuario
- **UniqueName**: Username del usuario
- **Email**: Correo electrónico
- **Jti (JWT ID)**: Identificador único del token para prevenir replay attacks
- **Iat (Issued At)**: Timestamp de emisión
- **Roles**: Lista de roles del usuario (duplicados en diferentes formatos para compatibilidad)
- **Permissions**: Permisos serializados como JSON

**Justificación técnica:**
- Los claims estándar (Sub, Email, etc.) facilitan la integración con sistemas externos
- Los roles se agregan en dos formatos (`ClaimTypes.Role` y `"role"`) para compatibilidad con diferentes sistemas de autorización
- Los permisos se serializan como JSON para permitir estructuras complejas
- El JTI único permite invalidar tokens específicos si es necesario

#### Servicio de Autenticación Completo

**Código significativo:**

```csharp
// Services/auth/AuthService.cs - Método LoginAsync
public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request, 
    string ipAddress, string? userAgent, Dictionary<string, string>? headers)
{
    // Validación de credenciales con API externa
    var isValid = await _unimagdalenaAuth.ValidateCredentialsAsync(
        request.Username, request.Password);
    
    if (!isValid)
    {
        // Incrementar intentos fallidos y registrar en auditoría
        if (user != null)
        {
            user.IncrementFailedAttempts();
            await _context.SaveChangesAsync();
        }
        await LogLoginAttemptAsync(user?.Id, username, ipAddress, 
            userAgent, false, "Credenciales inválidas", headers);
        return null;
    }
    
    // Generar tokens
    var accessToken = _jwtTokenService.GenerateAccessToken(
        user.Id, user.Username, user.Email, roles, permissions);
    var refreshToken = _jwtTokenService.GenerateRefreshToken();
    
    // Guardar refresh token hasheado
    user.RefreshTokenHash = BCrypt.Net.BCrypt.HashPassword(refreshToken);
    user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays);
    
    await _context.SaveChangesAsync();
    
    // Registrar login exitoso
    await LogLoginAttemptAsync(user.Id, username, ipAddress, 
        userAgent, true, null, headers);
    
    return new LoginResponseDto
    {
        AccessToken = accessToken,
        RefreshToken = refreshToken,
        ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes),
        UserInfo = new UserInfoDto { /* ... */ }
    };
}
```

**Explicación:**
Este método coordina todo el proceso de autenticación:
1. Valida credenciales con API externa de Unimagdalena
2. Gestiona bloqueos por intentos fallidos
3. Genera tokens de acceso y refresco
4. Almacena refresh token hasheado con BCrypt
5. Registra el evento en auditoría

**Justificación técnica:**
- **Validación externa**: Reutiliza la infraestructura de autenticación de la universidad
- **Bloqueo progresivo**: Protege contra ataques de fuerza bruta
- **Hash de refresh token**: BCrypt protege los tokens almacenados
- **Auditoría completa**: Registra todos los intentos para análisis de seguridad

### 3.2 Implementación de Middleware Personalizado

#### SecurityHeadersMiddleware

**Código completo:**

```csharp
// Middleware/SecurityHeadersMiddleware.cs
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<SecurityHeadersMiddleware> _logger;

    public SecurityHeadersMiddleware(RequestDelegate next, 
        ILogger<SecurityHeadersMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
        context.Response.Headers.Add("X-Frame-Options", "DENY");
        context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
        context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");
        
        if (context.Request.IsHttps)
        {
            context.Response.Headers.Add("Strict-Transport-Security", 
                "max-age=31536000; includeSubDomains");
        }

        await _next(context);
    }
}
```

**Explicación:**
Este middleware agrega headers de seguridad HTTP a todas las respuestas:
- **X-Content-Type-Options: nosniff**: Previene MIME type sniffing
- **X-Frame-Options: DENY**: Previene clickjacking
- **X-XSS-Protection**: Habilita protección XSS en navegadores antiguos
- **Referrer-Policy**: Controla qué información de referrer se envía
- **Strict-Transport-Security**: Fuerza HTTPS en navegadores

**Justificación:**
Estos headers previenen vulnerabilidades comunes (XSS, clickjacking, MIME sniffing) sin requerir cambios en el código de la aplicación. Se aplican automáticamente a todas las respuestas.

#### AuditLoggingMiddleware

**Código significativo:**

```csharp
// Middleware/AuditLoggingMiddleware.cs
public async Task InvokeAsync(HttpContext context)
{
    var path = context.Request.Path.Value?.ToLower() ?? "";
    
    // Solo registrar eventos de autenticación
    if (path.Contains("/api/auth/login") || 
        path.Contains("/api/auth/refresh") || 
        path.Contains("/api/auth/logout"))
    {
        var stopwatch = Stopwatch.StartNew();
        
        // Interceptar respuesta para determinar éxito/fallo
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;
        
        await _next(context);
        
        stopwatch.Stop();
        
        // Registrar si hay error o login fallido
        if (context.Response.StatusCode >= 400 || 
            (path.Contains("/api/auth/login") && context.Response.StatusCode == 401))
        {
            await LogSecurityEventAsync(context, stopwatch.ElapsedMilliseconds);
        }
        
        // Copiar respuesta interceptada al stream original
        responseBody.Seek(0, SeekOrigin.Begin);
        await responseBody.CopyToAsync(originalBodyStream);
    }
    else
    {
        await _next(context);
    }
}

private async Task LogSecurityEventAsync(HttpContext context, long durationMs, 
    string? errorMessage = null)
{
    using var scope = _serviceScopeFactory.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<SliderDbContext>();
    
    var ipAddress = GetClientIpAddress(context);
    var userAgent = context.Request.Headers["User-Agent"].ToString();
    
    var auditLog = new LoginAuditLog
    {
        UserId = /* extraído de claims */,
        Username = /* extraído de headers o claims */,
        IpAddress = ipAddress,
        UserAgent = userAgent,
        Success = context.Response.StatusCode < 400 && errorMessage == null,
        FailureReason = errorMessage ?? $"HTTP {context.Response.StatusCode}",
        Timestamp = DateTime.UtcNow
    };
    
    dbContext.LoginAuditLogs.Add(auditLog);
    await dbContext.SaveChangesAsync();
}
```

**Explicación:**
Este middleware:
1. Intercepta peticiones a endpoints de autenticación
2. Captura la respuesta para determinar éxito/fallo
3. Extrae información del cliente (IP, User-Agent)
4. Registra el evento en base de datos para auditoría

**Justificación técnica:**
- **Interceptación de respuesta**: Permite determinar el resultado después de procesar la petición
- **Scope independiente**: Usa `IServiceScopeFactory` para crear un scope de DbContext independiente, evitando problemas de ciclo de vida
- **IP Address con proxies**: Maneja correctamente IPs cuando hay proxies o load balancers
- **Registro asíncrono**: No bloquea la respuesta al cliente

### 3.3 Implementación de Servicios de Negocio

#### ConvocatoriaService - Consulta Optimizada

**Código significativo:**

```csharp
// Services/convocatorias/ConvocatoriaService.cs
public async Task<List<ConvocatoriaResponseDTO>> GetAllAsync()
{
    // Actualizar automáticamente convocatorias vencidas
    await UpdateExpiredConvocatoriasAsync();

    var convocatorias = await _context.Convocatorias
        .AsNoTracking()  // Solo lectura, mejora rendimiento
        .Include(c => c.Company)  // Eager loading de empresa
        .Include(c => c.Requirements)  // Eager loading de requisitos
        .Include(c => c.Actividades)
        .Include(c => c.RequisitosVacante)
        .Include(c => c.PasosPostulacion)
        .Include(c => c.ConvocatoriaProgramas)
            .ThenInclude(cp => cp.ProgramaRequerido)
                .ThenInclude(pr => pr.Faculty)  // Carga anidada
        .OrderByDescending(c => c.CreatedAt)
        .ToListAsync();

    return _mapper.Map<List<ConvocatoriaResponseDTO>>(convocatorias);
}
```

**Explicación:**
- **AsNoTracking()**: Indica a EF que no necesita rastrear cambios, mejorando rendimiento en consultas de solo lectura
- **Include()**: Eager loading carga relaciones necesarias en una sola consulta, evitando N+1 queries
- **ThenInclude()**: Carga relaciones anidadas (Convocatoria → ProgramaRequerido → Faculty)
- **UpdateExpiredConvocatoriasAsync()**: Actualiza automáticamente el estado de convocatorias vencidas antes de retornarlas

**Justificación técnica:**
- **Rendimiento**: AsNoTracking y Eager Loading optimizan consultas complejas
- **Consistencia**: Actualización automática de estados asegura datos actualizados
- **Mantenibilidad**: Código claro y expresivo

#### ConvocatoriaService - Creación con Validaciones

**Código significativo:**

```csharp
// Services/convocatorias/ConvocatoriaService.cs
public async Task<ConvocatoriaResponseDTO> CreateAsync(ConvocatoriaCreateDTO dto)
{
    // Validar reglas de negocio
    ValidateBusinessRules(dto);
    
    // Transformar DTO a Entity
    var convocatoria = _mapper.Map<Convocatoria>(dto);
    
    // Agregar pasos de postulación según tipo
    if (dto.TipoPostulacion == "GEDOPRAC")
    {
        AddGedopracSteps(convocatoria);
    }
    else if (dto.TipoPostulacion == "Empresa")
    {
        AddEmpresaSteps(convocatoria);
    }
    else if (dto.TipoPostulacion == "Hoja de Vida")
    {
        AddHojaVidaSteps(convocatoria);
    }
    
    _context.Convocatorias.Add(convocatoria);
    await _context.SaveChangesAsync();
    
    // Cargar relaciones para respuesta completa
    await _context.Entry(convocatoria)
        .Collection(c => c.Requirements).LoadAsync();
    await _context.Entry(convocatoria)
        .Collection(c => c.ConvocatoriaProgramas).LoadAsync();
    
    return _mapper.Map<ConvocatoriaResponseDTO>(convocatoria);
}

private void ValidateBusinessRules(ConvocatoriaCreateDTO dto)
{
    if (dto.StartDate >= dto.EndDate)
    {
        throw new ArgumentException("La fecha de inicio debe ser anterior a la fecha de fin");
    }
    
    if (dto.EndDate < DateTime.UtcNow)
    {
        throw new ArgumentException("La fecha de fin no puede ser en el pasado");
    }
    
    // Validar que la empresa existe
    var companyExists = _context.Companies.Any(c => c.Id == dto.CompanyId);
    if (!companyExists)
    {
        throw new ArgumentException("La empresa especificada no existe");
    }
}
```

**Explicación:**
- **Validación de reglas de negocio**: Asegura integridad de datos antes de persistir
- **Pasos automáticos**: Agrega pasos de postulación según el tipo, reduciendo carga al administrador
- **Lazy loading después de guardar**: Carga relaciones necesarias para la respuesta completa

**Justificación técnica:**
- **Integridad de datos**: Validaciones previenen datos inconsistentes
- **Automatización**: Pasos predefinidos mejoran UX y reducen errores
- **Flexibilidad**: Permite agregar pasos personalizados si es necesario

### 3.4 Implementación de Gestión de Archivos

#### ResumeSubmissionService - Subida de CVs

**Código significativo:**

```csharp
// Services/convocatorias/ResumeSubmissionService.cs
public async Task<ResumeSubmissionDTO> CreateAsync(
    ResumeSubmissionCreateDTO dto, IFormFile file)
{
    // Validar archivo
    ValidateFile(file);
    
    // Generar nombre único
    var uniqueFileName = GenerateUniqueFileName(file.FileName);
    
    // Determinar ruta de almacenamiento
    var uploadsFolder = Path.Combine(
        _environment.WebRootPath, 
        "uploads", 
        "resume-submissions");
    
    // Crear directorio si no existe
    if (!Directory.Exists(uploadsFolder))
    {
        Directory.CreateDirectory(uploadsFolder);
    }
    
    var filePath = Path.Combine(uploadsFolder, uniqueFileName);
    
    // Guardar archivo en disco
    using (var stream = new FileStream(filePath, FileMode.Create))
    {
        await file.CopyToAsync(stream);
    }
    
    // Crear entidad y guardar metadata en BD
    var resumeSubmission = new ResumeSubmission
    {
        ConvocatoriaId = dto.ConvocatoriaId,
        StudentName = dto.StudentName,
        StudentCode = dto.StudentCode,
        IdentificationNumber = dto.IdentificationNumber,
        ResumeFilePath = $"/uploads/resume-submissions/{uniqueFileName}",
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };
    
    _context.ResumeSubmissions.Add(resumeSubmission);
    await _context.SaveChangesAsync();
    
    return _mapper.Map<ResumeSubmissionDTO>(resumeSubmission);
}

private void ValidateFile(IFormFile file)
{
    // Validar tipo de archivo
    var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
    var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
    
    if (!allowedExtensions.Contains(fileExtension))
    {
        throw new ArgumentException(
            "Solo se permiten archivos PDF o Word (.pdf, .doc, .docx)");
    }
    
    // Validar tamaño (máximo 5MB)
    const long maxFileSize = 5 * 1024 * 1024; // 5MB
    if (file.Length > maxFileSize)
    {
        throw new ArgumentException(
            "El archivo no puede exceder 5MB");
    }
}

private string GenerateUniqueFileName(string originalFileName)
{
    var extension = Path.GetExtension(originalFileName);
    var uniqueId = Guid.NewGuid().ToString();
    var sanitizedOriginalName = Path.GetFileNameWithoutExtension(originalFileName)
        .Replace(" ", "_")
        .Replace("á", "a")
        .Replace("é", "e")
        .Replace("í", "i")
        .Replace("ó", "o")
        .Replace("ú", "u");
    
    return $"{uniqueId}_{sanitizedOriginalName}{extension}";
}
```

**Explicación:**
- **Validación de archivo**: Verifica tipo y tamaño antes de guardar
- **Nombre único con GUID**: Previene conflictos de nombres y permite identificar archivos únicamente
- **Sanitización de nombres**: Elimina caracteres especiales que podrían causar problemas
- **Almacenamiento separado**: Archivo en sistema de archivos, metadata en base de datos

**Justificación técnica:**
- **Seguridad**: Validación previene uploads maliciosos
- **Organización**: Nombres únicos facilitan gestión y evitan sobrescrituras
- **Escalabilidad**: Separación archivo/metadata permite migrar a almacenamiento en la nube en el futuro

### 3.5 Implementación de Seed Data

**Código completo:**

```csharp
// Data/SeedData.cs
public static class SeedData
{
    public static async Task SeedAsync(SliderDbContext context)
    {
        // Crear rol SuperAdmin si no existe
        if (!await context.Roles.AnyAsync())
        {
            var newSuperAdminRole = new Role
            {
                Name = "SuperAdmin",
                Description = "Super Administrador con acceso completo al sistema"
            };
            context.Roles.Add(newSuperAdminRole);
            await context.SaveChangesAsync();
        }
        
        // Crear permisos base si no existen
        if (!await context.Permissions.AnyAsync())
        {
            var permissions = new List<Permission>
            {
                new Permission { Name = "ManageConvocatorias", Description = "Gestionar convocatorias" },
                new Permission { Name = "ManageCompanies", Description = "Gestionar empresas" },
                new Permission { Name = "ManageUsers", Description = "Gestionar usuarios" },
                new Permission { Name = "ManageRoles", Description = "Gestionar roles y permisos" },
                new Permission { Name = "ManageStatistics", Description = "Gestionar estadísticas" },
                new Permission { Name = "ManageCalendar", Description = "Gestionar calendario" },
                new Permission { Name = "ManageTestimonies", Description = "Gestionar testimonios" },
                new Permission { Name = "ManageModalities", Description = "Gestionar modalidades" },
                new Permission { Name = "ManageTeam", Description = "Gestionar equipo" },
                new Permission { Name = "ViewAuditLogs", Description = "Ver logs de auditoría" }
            };
            context.Permissions.AddRange(permissions);
            await context.SaveChangesAsync();
        }
        
        // Asignar todos los permisos al rol SuperAdmin
        var superAdminRole = await context.Roles
            .FirstOrDefaultAsync(r => r.Name == "SuperAdmin");
        if (superAdminRole != null)
        {
            var existingRolePermissions = await context.RolePermissions
                .Where(rp => rp.RoleId == superAdminRole.Id)
                .ToListAsync();

            if (!existingRolePermissions.Any())
            {
                var allPermissions = await context.Permissions.ToListAsync();
                var rolePermissions = allPermissions.Select(p => new RolePermission
                {
                    RoleId = superAdminRole.Id,
                    PermissionId = p.Id
                }).ToList();

                context.RolePermissions.AddRange(rolePermissions);
                await context.SaveChangesAsync();
            }
        }
    }
}
```

**Explicación:**
Este código se ejecuta al iniciar la aplicación y:
1. Crea el rol SuperAdmin si no existe
2. Crea permisos base del sistema
3. Asigna todos los permisos al rol SuperAdmin

**Justificación:**
- **Inicialización automática**: Facilita el setup inicial del sistema
- **Idempotente**: Puede ejecutarse múltiples veces sin duplicar datos
- **Datos base**: Proporciona estructura de roles y permisos desde el inicio

---

## 4. CONFIGURACIÓN DE ENTITY FRAMEWORK CORE

### 4.1 Configuración del DbContext

**Código significativo:**

```csharp
// Data/SliderDbContext.cs
public class SliderDbContext : DbContext
{
    public SliderDbContext(DbContextOptions<SliderDbContext> options)
        : base(options)
    {
    }

    // DbSets para todas las entidades
    public DbSet<Convocatoria> Convocatorias { get; set; } = null!;
    public DbSet<Company> Companies { get; set; } = null!;
    public DbSet<Student> Students { get; set; } = null!;
    // ... más de 40 DbSets

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de relaciones
        modelBuilder.Entity<Convocatoria>()
            .HasOne(c => c.Company)
            .WithMany(comp => comp.Convocatorias)
            .HasForeignKey(c => c.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);  // No eliminar empresa si tiene convocatorias

        // Configuración de índices para optimización
        modelBuilder.Entity<Convocatoria>()
            .HasIndex(c => new { c.Status, c.EndDate });

        modelBuilder.Entity<Convocatoria>()
            .HasIndex(c => c.Status);

        // Configuración de propiedades
        modelBuilder.Entity<ResumeSubmission>()
            .Property(r => r.StudentName)
            .HasMaxLength(200)
            .IsRequired();

        // ... más configuraciones
    }
}
```

**Explicación:**
- **DeleteBehavior.Restrict**: Previene eliminación de entidades padre si tienen hijos relacionados
- **Índices compuestos**: Optimizan consultas frecuentes (ej: convocatorias activas por fecha)
- **Configuración de propiedades**: Define restricciones a nivel de base de datos

**Justificación técnica:**
- **Integridad referencial**: Restrict previene datos huérfanos
- **Rendimiento**: Índices mejoran velocidad de consultas
- **Validación**: Restricciones en BD como segunda capa de validación

### 4.2 Migraciones de Optimización

**Código de migración significativa:**

```csharp
// Migrations/20251129205409_AddPerformanceIndexes.cs
public partial class AddPerformanceIndexes : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Índice para consultas de convocatorias por estado
        migrationBuilder.CreateIndex(
            name: "IX_Convocatorias_Status",
            table: "Convocatorias",
            column: "Status");

        // Índice compuesto para consultas de convocatorias activas por fecha
        migrationBuilder.CreateIndex(
            name: "IX_Convocatorias_Status_EndDate",
            table: "Convocatorias",
            columns: new[] { "Status", "EndDate" });

        // Índice para consultas de auditoría por usuario y fecha
        migrationBuilder.CreateIndex(
            name: "IX_LoginAuditLogs_UserId_Timestamp",
            table: "LoginAuditLogs",
            columns: new[] { "UserId", "Timestamp" });
    }
}
```

**Explicación:**
Esta migración agrega índices estratégicos para optimizar consultas frecuentes:
- Consultas de convocatorias filtradas por estado
- Consultas de convocatorias activas ordenadas por fecha de fin
- Consultas de auditoría por usuario y rango de fechas

**Justificación:**
Los índices mejoran significativamente el rendimiento de consultas que se ejecutan frecuentemente, especialmente en tablas grandes como Convocatorias y LoginAuditLogs.

---

## 5. ESTRUCTURA FINAL DEL PROYECTO

### 5.1 Organización por Capas

```
dippro-website-backEnd/
│
├── Controllers/                    # Capa de Presentación (34 archivos)
│   ├── AuthController.cs
│   ├── ConvocatoriasController.cs
│   ├── calendar/
│   ├── convocatorias/
│   ├── for-companies/
│   ├── for-students/
│   ├── gedoprac/
│   ├── information-general/
│   ├── shared/
│   └── statistics/
│
├── Services/                       # Capa de Lógica de Negocio (60 archivos)
│   ├── auth/
│   ├── calendar/
│   ├── convocatorias/
│   ├── for-companies/
│   ├── for-students/
│   ├── gedoprac/
│   ├── information-general/
│   ├── interfaces/                 # Interfaces de servicios (30 archivos)
│   ├── shared/
│   └── statistics/
│
├── Models/                        # Entidades de Dominio (52 archivos)
│   ├── auth/
│   ├── calendar/
│   ├── convocatorias/
│   ├── for-companies/
│   ├── for-students/
│   ├── gedoprac/
│   ├── information-general/
│   ├── modalities/
│   ├── shared/
│   └── statistics/
│
├── Data/                          # Capa de Acceso a Datos
│   ├── SliderDbContext.cs
│   └── SeedData.cs
│
├── Dtos/                          # Data Transfer Objects (78 archivos)
│   ├── Auth/
│   ├── Convocatorias/
│   └── ...
│
├── Mapping/                       # Configuración AutoMapper (16 archivos)
│   ├── calendar/
│   ├── convocatorias/
│   └── ...
│
├── Middleware/                    # Middleware personalizado
│   ├── SecurityHeadersMiddleware.cs
│   └── AuditLoggingMiddleware.cs
│
├── Migrations/                    # Migraciones de base de datos (32 migraciones)
│   ├── 20251015165641_InitialMigration.cs
│   ├── 20251129205409_AddPerformanceIndexes.cs
│   └── ...
│
├── wwwroot/                       # Archivos estáticos
│   └── uploads/                   # Archivos subidos por usuarios
│
├── Program.cs                     # Punto de entrada y configuración
├── appsettings.json              # Configuración de desarrollo
└── appsettings.Production.json   # Configuración de producción
```

**Total de archivos de código: ~270 archivos**

### 5.2 Evolución del Proyecto

El proyecto evolucionó de la siguiente manera:

1. **Fase Inicial (Scaffolding)**:
   - Proyecto base generado con `dotnet new webapi`
   - Primera migración con tabla Slides
   - Estructura básica de carpetas

2. **Fase de Desarrollo Incremental**:
   - Migraciones agregadas según se implementaban funcionalidades
   - Servicios y controladores agregados por módulos
   - DTOs y mapeos creados según necesidad

3. **Fase de Optimización**:
   - Migración de índices para mejorar rendimiento
   - Refactorización de tablas (unificación de StepResources, HeroImages)
   - Mejoras en seguridad y auditoría

4. **Fase de Producción**:
   - Configuración de producción
   - Optimizaciones finales
   - Documentación completa

---

## 6. FRAGMENTOS DE CÓDIGO SIGNIFICATIVOS

### 6.1 Controlador con Autorización

```csharp
// Controllers/ConvocatoriasController.cs
[ApiController]
[Route("api/[controller]")]
public class ConvocatoriasController : ControllerBase
{
    private readonly IConvocatoriaService _service;

    public ConvocatoriasController(IConvocatoriaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var convocatorias = await _service.GetAllAsync();
        return Ok(convocatorias);
    }

    [HttpPost("create")]
    [Authorize(Roles = "SuperAdmin")]  // Requiere rol SuperAdmin
    public async Task<IActionResult> Create([FromBody] ConvocatoriaCreateDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var convocatoria = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), 
                new { id = convocatoria.Id }, convocatoria);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
```

**Explicación:**
- **Dependency Injection**: El servicio se inyecta mediante constructor
- **Autorización por roles**: El atributo `[Authorize(Roles = "SuperAdmin")]` protege endpoints sensibles
- **Validación de modelo**: `ModelState.IsValid` valida automáticamente el DTO
- **Manejo de errores**: Try-catch captura excepciones de reglas de negocio

**Justificación:**
Este patrón se repite en todos los controladores, proporcionando consistencia y seguridad en toda la API.

### 6.2 Configuración de AutoMapper

```csharp
// Mapping/convocatorias/ConvocatoriaProfile.cs
public class ConvocatoriaProfile : Profile
{
    public ConvocatoriaProfile()
    {
        // Mapeo de Entity a DTO
        CreateMap<Convocatoria, ConvocatoriaResponseDTO>()
            .ForMember(dest => dest.CompanyName, 
                opt => opt.MapFrom(src => src.Company.Name))
            .ForMember(dest => dest.Requirements, 
                opt => opt.MapFrom(src => src.Requirements.Select(r => r.Description)))
            .ForMember(dest => dest.Programs, 
                opt => opt.MapFrom(src => src.ConvocatoriaProgramas
                    .Select(cp => cp.ProgramaRequerido.Name)));

        // Mapeo de DTO a Entity
        CreateMap<ConvocatoriaCreateDTO, Convocatoria>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, 
                opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.Company, opt => opt.Ignore());
    }
}
```

**Explicación:**
- **Mapeo bidireccional**: Define transformaciones en ambas direcciones
- **Mapeo de propiedades anidadas**: Extrae nombres de relaciones (Company.Name)
- **Mapeo de colecciones**: Transforma listas de entidades a listas de strings
- **Ignorar propiedades**: Excluye propiedades que no deben mapearse

**Justificación:**
AutoMapper elimina código repetitivo de transformación y centraliza la lógica de mapeo, facilitando mantenimiento y cambios futuros.

---

## 7. CONFIGURACIONES IMPORTANTES

### 7.1 Pipeline de Middleware

El orden de ejecución del pipeline es crítico:

```csharp
// Program.cs - Orden de middleware
var app = builder.Build();

app.UseCors("AllowReactApp");                    // 1. CORS primero
app.UseMiddleware<SecurityHeadersMiddleware>(); // 2. Headers de seguridad
app.UseMiddleware<AuditLoggingMiddleware>();     // 3. Auditoría
app.UseStaticFiles();                            // 4. Archivos estáticos
app.UseHttpsRedirection();                       // 5. Redirección HTTPS
app.UseRouting();                                // 6. Enrutamiento
app.UseAuthentication();                         // 7. Autenticación
app.UseAuthorization();                          // 8. Autorización
app.MapControllers();                            // 9. Mapeo de controladores
```

**Justificación del orden:**
1. **CORS primero**: Debe ejecutarse antes de cualquier otro middleware que pueda rechazar la petición
2. **Security Headers**: Se agregan temprano para proteger todas las respuestas
3. **Auditoría**: Intercepta peticiones antes de procesamiento
4. **Static Files**: Maneja archivos estáticos sin pasar por autenticación
5. **HTTPS Redirection**: Fuerza HTTPS antes de procesar peticiones
6. **Routing**: Identifica el endpoint antes de autenticación/autorización
7. **Authentication**: Valida tokens JWT
8. **Authorization**: Verifica roles y permisos
9. **MapControllers**: Ejecuta el controlador correspondiente

### 7.2 Configuración de JSON Serialization

```csharp
// Program.cs
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = 
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });
```

**Explicación:**
- **IgnoreCycles**: Previene errores de serialización cuando hay referencias circulares entre entidades
- **WriteIndented**: Formatea JSON para legibilidad (útil en desarrollo)

**Justificación:**
Las referencias circulares son comunes en modelos con relaciones bidireccionales. IgnoreCycles permite serializar sin errores, aunque se pierde información de referencias.

---

## 8. CÓMO EL SCAFFOLDING SIRVIÓ COMO BASE

### 8.1 Estructura Inicial como Fundamento

El scaffolding proporcionado por ASP.NET Core Web API template incluyó:

1. **Program.cs básico**: Estructura mínima que se extendió con toda la configuración
2. **Estructura de carpetas**: Organización estándar que se mantuvo y extendió
3. **Configuración base**: Archivos de configuración que se personalizaron

### 8.2 Migraciones como Base del Esquema

Las migraciones de Entity Framework Core:
- **Generaron el esquema inicial**: Primera migración creó las tablas base
- **Documentaron la evolución**: Cada migración refleja un cambio en el modelo
- **Facilitaron el despliegue**: Permiten aplicar cambios de esquema de forma controlada

### 8.3 Extensión del Scaffolding

Sobre la base del scaffolding se agregó:

- **30+ servicios** de lógica de negocio
- **25+ controladores** API REST
- **50+ modelos** de dominio
- **78 DTOs** para transferencia de datos
- **16 Profiles** de AutoMapper
- **2 middlewares** personalizados
- **32 migraciones** de base de datos

---

## 9. PROCESO DE DESARROLLO

### 9.1 Metodología de Implementación

1. **Diseño del modelo**: Se diseñaron las entidades y relaciones
2. **Generación de migraciones**: Se crearon migraciones para cada módulo
3. **Implementación de servicios**: Se desarrollaron servicios con lógica de negocio
4. **Creación de controladores**: Se expusieron endpoints API REST
5. **Configuración de mapeos**: Se configuró AutoMapper para transformaciones
6. **Implementación de seguridad**: Se agregó autenticación y autorización
7. **Optimización**: Se agregaron índices y mejoras de rendimiento

### 9.2 Pruebas y Validación

Durante el desarrollo se realizaron:
- Pruebas manuales de cada endpoint
- Validación de reglas de negocio
- Pruebas de seguridad (autenticación, autorización)
- Validación de integración con API externa
- Pruebas de carga de archivos

---

## 10. CONCLUSIONES

La implementación del sistema se basó en:

1. **Scaffolding sólido**: La estructura inicial proporcionada por ASP.NET Core sirvió como base sólida
2. **Desarrollo incremental**: Funcionalidades agregadas de forma modular y organizada
3. **Mejores prácticas**: Uso de patrones de diseño, inyección de dependencias, y arquitectura en capas
4. **Seguridad desde el inicio**: Autenticación, autorización y auditoría implementadas desde el principio
5. **Optimización continua**: Índices y mejoras de rendimiento agregados según necesidad

El sistema resultante es robusto, escalable, seguro y mantenible, cumpliendo con los requisitos funcionales y no funcionales definidos.

---

## REFERENCIAS

- ASP.NET Core Documentation
- Entity Framework Core Documentation
- JWT Authentication Best Practices
- Software Architecture Patterns
- Clean Code Principles
