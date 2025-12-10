# Descripción del Diagrama de Clases
## Sistema Backend DIPPRO Website

---

## INTRODUCCIÓN

El diagrama de clases presentado muestra la estructura lógica del software del sistema DIPPRO Website, organizando las clases principales en paquetes según su responsabilidad dentro de la arquitectura en capas. El diagrama utiliza la notación UML estándar y evidencia las relaciones entre entidades, atributos, métodos y comportamientos del sistema.

---

## ORGANIZACIÓN POR PAQUETES

El diagrama está organizado en los siguientes paquetes principales:

1. Models: Entidades de dominio que representan el modelo de datos
2. Controllers: Controladores de la capa de presentación
3. Services.Interfaces: Interfaces que definen contratos de servicios
4. Services: Implementaciones de servicios de lógica de negocio
5. Data: Capa de acceso a datos (DbContext)
6. DTOs: Objetos de transferencia de datos
7. Middleware: Componentes de middleware del pipeline

---

## PAQUETE: MODELS (Entidades de Dominio)

### Descripción General

Este paquete contiene las entidades principales del sistema que representan el modelo de dominio. Estas clases son mapeadas directamente a tablas en la base de datos mediante Entity Framework Core.

### Clases Principales

#### Convocatoria
**Responsabilidad**: Representa una convocatoria de prácticas profesionales

**Atributos Principales**:
- `Id`: Identificador único
- `Title`: Título de la convocatoria
- `CompanyId`: Referencia a la empresa
- `Status`: Estado (Activa, Cerrada, etc.)
- `StartDate`, `EndDate`: Fechas de vigencia
- `Vacancies`: Número de vacantes
- `Description`: Descripción detallada

**Relaciones**:
- Pertenece a una `Company` (relación 1:N)
- Tiene múltiples `ConvocatoriaRequirement` (1:N)
- Tiene múltiples `ResumeSubmission` (1:N)

#### Company
**Responsabilidad**: Representa una empresa que publica convocatorias

**Atributos Principales**:
- `Id`: Identificador único
- `Name`: Nombre de la empresa
- `CreatedAt`: Fecha de creación

**Relaciones**:
- Publica múltiples `Convocatoria` (1:N)

#### User
**Responsabilidad**: Representa un usuario del sistema con funcionalidades de seguridad

**Atributos Principales**:
- `Id`: Identificador único
- `Username`: Nombre de usuario (único)
- `Email`: Correo electrónico
- `IsActive`: Estado activo/inactivo
- `FailedLoginAttempts`: Contador de intentos fallidos
- `LockedUntil`: Fecha de desbloqueo
- `RefreshTokenHash`: Hash del token de refresco

**Métodos (Comportamientos)**:
- `IsLocked()`: Verifica si el usuario está bloqueado
- `ResetFailedAttempts()`: Reinicia el contador de intentos fallidos
- `IncrementFailedAttempts()`: Incrementa intentos y aplica bloqueo progresivo

**Relaciones**:
- Tiene múltiples `UserRole` (N:M con Role)
- Genera múltiples `LoginAuditLog` (1:N)

#### Student
**Responsabilidad**: Representa un estudiante del sistema

**Atributos Principales**:
- `Id`: Identificador único
- `Name`: Nombre del estudiante
- `StudentCode`: Código de estudiante
- `Email`: Correo electrónico
- `PhotoUrl`: URL de foto de perfil

**Relaciones**:
- Tiene múltiples `StudentTestimony` (1:N)

#### StudentTestimony
**Responsabilidad**: Representa un testimonio de un estudiante sobre su experiencia

**Atributos Principales**:
- `Id`: Identificador único
- `StudentId`: Referencia al estudiante
- `ProgramaRequeridoId`: Referencia al programa
- `TestimonyCompanyId`: Referencia a la empresa
- `Duration`: Duración de la práctica
- `ShortText`, `FullText`: Textos del testimonio

**Relaciones**:
- Pertenece a un `Student` (N:1)
- Pertenece a un `ProgramaRequerido` (N:1)
- Pertenece a un `TestimonyCompany` (N:1)
- Tiene múltiples `StudentTestimonyVideo` y `StudentTestimonyGalleryImage` (1:N)

#### Role y UserRole
**Responsabilidad**: Sistema de roles y permisos

**Role**:
- `Id`: Identificador único
- `Name`: Nombre del rol (único)
- `Description`: Descripción del rol

**UserRole** (Tabla de unión):
- `UserId`: Referencia al usuario
- `RoleId`: Referencia al rol

**Relaciones**:
- `User` ↔ `Role` (N:M mediante `UserRole`)

#### Faculty y AcademicProgram
**Responsabilidad**: Gestión de programas académicos

**Faculty**:
- `Id`: Identificador único
- `Name`: Nombre de la facultad

**AcademicProgram**:
- `Id`: Identificador único
- `Name`: Nombre del programa
- `FacultyId`: Referencia a la facultad
- `SniesCode`: Código SNIES
- `Description`, `Mission`, `ProfessionalProfile`: Información del programa

**Relaciones**:
- `Faculty` tiene múltiples `AcademicProgram` (1:N)

---

## PAQUETE: CONTROLLERS (Capa de Presentación)

### Descripción General

Este paquete contiene los controladores que manejan las peticiones HTTP y coordinan la respuesta del sistema. Los controladores delegan la lógica de negocio a los servicios.

### Clases Principales

#### AuthController
**Responsabilidad**: Gestiona autenticación y autorización

**Dependencias**:
- `IAuthService`: Servicio de autenticación
- `ILogger<AuthController>`: Logger para auditoría
- `IConfiguration`: Configuración de la aplicación

**Métodos Principales**:
- `Login(LoginRequestDto request)`: Procesa login de usuario
- `RefreshToken(RefreshTokenRequestDto request)`: Renueva token de acceso
- `GetCurrentUserInfo()`: Obtiene información del usuario actual

**Métodos Privados**:
- `CheckRateLimit()`: Verifica límite de intentos
- `RecordLoginAttempt()`: Registra intento de login

#### ConvocatoriasController
**Responsabilidad**: Gestiona operaciones CRUD de convocatorias

**Dependencias**:
- `IConvocatoriaService`: Servicio de convocatorias

**Métodos Principales**:
- `GetAll()`: Obtiene todas las convocatorias
- `GetById(int id)`: Obtiene convocatoria por ID
- `Create(ConvocatoriaCreateDTO dto)`: Crea nueva convocatoria (requiere SuperAdmin)
- `Update(int id, ConvocatoriaUpdateDTO dto)`: Actualiza convocatoria (requiere SuperAdmin)
- `Delete(int id)`: Elimina convocatoria (requiere SuperAdmin)

#### ResumeSubmissionsController
**Responsabilidad**: Gestiona envíos de CVs

**Dependencias**:
- `IResumeSubmissionService`: Servicio de envíos de CV

**Métodos Principales**:
- `Create(ResumeSubmissionCreateDTO dto, IFormFile file)`: Crea nuevo envío de CV
- `GetByConvocatoriaId(int convocatoriaId)`: Obtiene CVs por convocatoria

---

## PAQUETE: SERVICES.INTERFACES (Contratos)

### Descripción General

Este paquete define las interfaces que establecen los contratos que deben cumplir las implementaciones de servicios. Esto permite desacoplamiento y facilita testing.

### Interfaces Principales

#### IAuthService
**Responsabilidad**: Define contrato para servicios de autenticación

**Métodos**:
- `LoginAsync()`: Autentica usuario y genera tokens
- `RefreshTokenAsync()`: Renueva token de acceso
- `LogoutAsync()`: Invalida refresh token

#### IConvocatoriaService
**Responsabilidad**: Define contrato para servicios de convocatorias

**Métodos**:
- `GetAllAsync()`: Obtiene todas las convocatorias
- `GetByIdAsync(int id)`: Obtiene convocatoria por ID
- `CreateAsync(ConvocatoriaCreateDTO dto)`: Crea nueva convocatoria
- `UpdateAsync(int id, ConvocatoriaUpdateDTO dto)`: Actualiza convocatoria
- `DeleteAsync(int id)`: Elimina convocatoria
- `UpdateExpiredConvocatoriasAsync()`: Actualiza estado de convocatorias expiradas

#### ICompanyService
**Responsabilidad**: Define contrato para servicios de empresas

**Métodos**: Operaciones CRUD estándar (GetAll, GetById, Create, Update, Delete)

#### IResumeSubmissionService
**Responsabilidad**: Define contrato para servicios de envíos de CV

**Métodos**:
- `CreateAsync(ResumeSubmissionCreateDTO dto, IFormFile file)`: Crea envío de CV con archivo
- `GetByConvocatoriaIdAsync(int convocatoriaId)`: Obtiene CVs por convocatoria
- `DeleteAsync(int id)`: Elimina envío de CV

#### IUnimagdalenaAuthService
**Responsabilidad**: Define contrato para validación externa de credenciales

**Métodos**:
- `ValidateCredentialsAsync(string username, string password)`: Valida credenciales con API externa

#### IJwtTokenService
**Responsabilidad**: Define contrato para generación y validación de tokens JWT

**Métodos**:
- `GenerateAccessToken()`: Genera token de acceso JWT
- `GenerateRefreshToken()`: Genera token de refresco
- `ValidateToken(string token)`: Valida y extrae claims de token

---

## PAQUETE: SERVICES (Implementaciones)

### Descripción General

Este paquete contiene las implementaciones concretas de los servicios de lógica de negocio.

### Clases Principales

#### AuthService
**Responsabilidad**: Implementa lógica de autenticación completa

**Dependencias**:
- `SliderDbContext`: Acceso a base de datos
- `IUnimagdalenaAuthService`: Validación externa
- `IJwtTokenService`: Generación de tokens
- `ILogger<AuthService>`: Logger
- `SecuritySettings`, `JwtSettings`: Configuraciones

**Métodos Principales**:
- `LoginAsync()`: Coordina proceso completo de login
  - Valida credenciales con API externa
  - Genera tokens JWT
  - Guarda refresh token en BD
  - Registra auditoría
- `RefreshTokenAsync()`: Renueva token de acceso
- `LogoutAsync()`: Invalida refresh token

**Métodos Privados**:
- `LogLoginAttemptAsync()`: Registra intentos de login en auditoría

#### ConvocatoriaService
**Responsabilidad**: Implementa lógica de negocio de convocatorias

**Dependencias**:
- `SliderDbContext`: Acceso a base de datos
- `IMapper`: AutoMapper para transformaciones
- `ILogger<ConvocatoriaService>`: Logger

**Métodos Principales**:
- `GetAllAsync()`: Consulta y transforma convocatorias a DTOs
- `CreateAsync()`: Crea nueva convocatoria con validaciones
- `UpdateAsync()`: Actualiza convocatoria existente
- `DeleteAsync()`: Elimina convocatoria

**Métodos Privados**:
- `ValidateBusinessRules()`: Valida reglas de negocio (fechas, empresa, etc.)

#### ResumeSubmissionService
**Responsabilidad**: Implementa lógica de envíos de CV

**Dependencias**:
- `SliderDbContext`: Acceso a base de datos
- `IMapper`: AutoMapper
- `IWebHostEnvironment`: Ambiente para acceso a sistema de archivos
- `ILogger<ResumeSubmissionService>`: Logger

**Métodos Principales**:
- `CreateAsync()`: Crea envío de CV
  - Valida archivo (tipo, tamaño)
  - Genera nombre único
  - Guarda archivo en sistema de archivos
  - Persiste metadata en BD

**Métodos Privados**:
- `GenerateUniqueFileName()`: Genera nombre único con GUID
- `ValidateFile()`: Valida tipo y tamaño de archivo

#### UnimagdalenaAuthService
**Responsabilidad**: Integración con API externa de Unimagdalena

**Dependencias**:
- `HttpClient`: Cliente HTTP para peticiones
- `UnimagdalenaAuthSettings`: Configuración de API
- `ILogger<UnimagdalenaAuthService>`: Logger

**Métodos**:
- `ValidateCredentialsAsync()`: Realiza petición HTTP a API externa

#### JwtTokenService
**Responsabilidad**: Generación y validación de tokens JWT

**Dependencias**:
- `JwtSettings`: Configuración JWT
- `ILogger<JwtTokenService>`: Logger

**Métodos**:
- `GenerateAccessToken()`: Crea token JWT con claims
- `GenerateRefreshToken()`: Genera token aleatorio
- `ValidateToken()`: Valida y decodifica token

**Métodos Privados**:
- `GetSigningCredentials()`: Obtiene credenciales de firma

---

## PAQUETE: DATA (Acceso a Datos)

### Descripción General

Este paquete contiene el contexto de Entity Framework Core que gestiona el acceso a la base de datos.

### Clase Principal

#### SliderDbContext
**Responsabilidad**: Contexto principal de Entity Framework Core

**DbSets Principales**:
- `Convocatorias`: Acceso a convocatorias
- `Companies`: Acceso a empresas
- `Students`: Acceso a estudiantes
- `StudentTestimonies`: Acceso a testimonios
- `Users`: Acceso a usuarios
- `Roles`: Acceso a roles
- `ResumeSubmissions`: Acceso a envíos de CV
- `AcademicPrograms`: Acceso a programas académicos
- `Faculties`: Acceso a facultades

**Métodos Principales**:
- `SaveChangesAsync()`: Persiste cambios en base de datos
- `OnModelCreating(ModelBuilder modelBuilder)`: Configura relaciones y restricciones

**Características**:
- Connection Pooling (128 conexiones)
- Migrations automáticas
- LINQ to SQL

---

## PAQUETE: DTOs (Data Transfer Objects)

### Descripción General

Este paquete contiene objetos de transferencia de datos que se utilizan para comunicar información entre capas sin exponer las entidades de dominio directamente.

### Clases Principales

#### ConvocatoriaCreateDTO
**Responsabilidad**: DTO para creación de convocatorias

**Atributos**: Campos necesarios para crear una convocatoria (Title, CompanyId, StartDate, EndDate, etc.)

#### ConvocatoriaResponseDTO
**Responsabilidad**: DTO para respuesta de convocatorias

**Atributos**: Información de convocatoria para el cliente (Id, Title, CompanyName, Status, etc.)

#### LoginRequestDto
**Responsabilidad**: DTO para solicitud de login

**Atributos**:
- `Username`: Nombre de usuario
- `Password`: Contraseña

#### LoginResponseDto
**Responsabilidad**: DTO para respuesta de login

**Atributos**:
- `AccessToken`: Token JWT de acceso
- `RefreshToken`: Token de refresco
- `ExpiresAt`: Fecha de expiración
- `UserInfo`: Información del usuario

#### ResumeSubmissionCreateDTO
**Responsabilidad**: DTO para creación de envío de CV

**Atributos**:
- `ConvocatoriaId`: ID de la convocatoria
- `StudentName`: Nombre del estudiante
- `StudentCode`: Código de estudiante (opcional)

---

## PAQUETE: MIDDLEWARE

### Descripción General

Este paquete contiene componentes de middleware que se ejecutan en el pipeline de ASP.NET Core.

### Clases Principales

#### SecurityHeadersMiddleware
**Responsabilidad**: Agrega headers de seguridad HTTP

**Métodos**:
- `InvokeAsync(HttpContext context)`: Procesa petición y agrega headers
- `AddSecurityHeaders(HttpResponse response)`: Agrega headers específicos

#### AuditLoggingMiddleware
**Responsabilidad**: Registra eventos de acceso para auditoría

**Dependencias**:
- `SliderDbContext`: Para escribir logs
- `ILogger<AuditLoggingMiddleware>`: Logger

**Métodos**:
- `InvokeAsync(HttpContext context)`: Intercepta petición y registra acceso
- `LogAccess(HttpContext context)`: Escribe log de acceso

---

## TIPOS DE RELACIONES

### Asociación (→)
- **Convocatoria → Company**: Una convocatoria pertenece a una empresa
- **User → UserRole**: Un usuario tiene múltiples roles
- **Student → StudentTestimony**: Un estudiante tiene múltiples testimonios

### Dependencia (..>)
- **Controllers ..> Services**: Los controladores dependen de los servicios
- **Services ..> DTOs**: Los servicios procesan DTOs
- **Services ..> Models**: Los servicios transforman modelos

### Implementación (..|>)
- **AuthService ..|> IAuthService**: AuthService implementa IAuthService
- **ConvocatoriaService ..|> IConvocatoriaService**: Implementación de interfaz

### Composición (-->)
- **SliderDbContext --> Models**: El contexto contiene las entidades
- **Services --> SliderDbContext**: Los servicios usan el contexto

---

## PATRONES DE DISEÑO APLICADOS

### 1. Repository Pattern (Implícito)
- Los servicios actúan como repositorios, abstraen acceso a datos
- `SliderDbContext` proporciona acceso a entidades

### 2. Service Layer Pattern
- Separación clara entre controladores y lógica de negocio
- Servicios encapsulan reglas de negocio

### 3. Dependency Injection
- Todas las dependencias se inyectan mediante constructor
- Facilita testing y desacoplamiento

### 4. DTO Pattern
- Separación entre modelos de dominio y objetos de transferencia
- Protege la estructura interna del dominio

### 5. Interface Segregation
- Interfaces específicas por funcionalidad
- Permite múltiples implementaciones

---

## CARACTERÍSTICAS DESTACADAS

### Encapsulación
- Atributos privados con propiedades públicas
- Métodos privados para lógica interna

### Comportamiento en Modelos
- La clase `User` incluye métodos de negocio (`IsLocked()`, `IncrementFailedAttempts()`)
- Lógica de dominio encapsulada en entidades

### Separación de Responsabilidades
- **Controllers**: Manejo de HTTP
- **Services**: Lógica de negocio
- **Models**: Estructura de datos
- **DTOs**: Transferencia de datos

### Extensibilidad
- Interfaces permiten agregar nuevas implementaciones
- Servicios pueden extenderse sin modificar controladores

---

## CONCLUSIÓN

El diagrama de clases evidencia:

1. **Arquitectura en Capas**: Separación clara entre presentación, negocio y datos
2. **Desacoplamiento**: Uso de interfaces y DTOs para reducir dependencias
3. **Reutilización**: Servicios reutilizables por múltiples controladores
4. **Mantenibilidad**: Estructura organizada y responsabilidades claras
5. **Escalabilidad**: Diseño que permite agregar nuevas funcionalidades

Este diagrama sirve como documentación técnica del sistema y facilita la comprensión de la estructura lógica para desarrolladores y arquitectos.

---

## REFERENCIAS

- UML 2.5 Specification
- PlantUML Documentation
- Entity Framework Core Documentation
- ASP.NET Core Documentation
- Design Patterns: Elements of Reusable Object-Oriented Software
