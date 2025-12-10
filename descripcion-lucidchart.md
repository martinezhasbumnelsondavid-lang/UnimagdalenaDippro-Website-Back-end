necesito que me crees un diagrama de arquitectura de software con la siguiente descripcion:
# Descripción Completa de Arquitectura para Lucidchart
## Sistema Backend DIPPRO Website

---

## CAPA 1: CLIENTE (Frontend)

### Componente: Aplicación React
- **Tipo**: Aplicación Web
- **Tecnología**: React.js
- **Ubicación**: Vercel (Producción) / Localhost:3000 (Desarrollo)
- **Descripción**: Frontend desarrollado en React que consume la API REST del backend
- **Responsabilidades**:
  - Interfaz de usuario para estudiantes, empresas y administradores
  - Gestión de autenticación y sesiones
  - Visualización de convocatorias, calendario, testimonios
  - Subida de archivos (CVs, documentos)
- **Conexiones**: 
  - → Envía peticiones HTTPS a Controladores API REST

---

## CAPA 2: CAPA DE PRESENTACIÓN (Controllers)

### Grupo: Controladores API REST

#### 2.1 AuthController
- **Ruta**: `/api/auth`
- **Responsabilidades**:
  - Endpoint POST `/login`: Autenticación de usuarios
  - Endpoint POST `/refresh`: Renovación de tokens JWT
  - Validación de credenciales
  - Rate limiting para seguridad
- **Autorización**: Endpoints públicos y protegidos
- **Conexiones**:
  - ← Recibe peticiones del Frontend React
  - → Utiliza AuthService, UnimagdalenaAuthService, JwtTokenService
  - → Registra eventos en AuditLoggingMiddleware

#### 2.2 ConvocatoriasController
- **Ruta**: `/api/Convocatorias`
- **Responsabilidades**:
  - GET: Listar todas las convocatorias
  - GET `/{id}`: Obtener convocatoria por ID
  - POST `/create`: Crear nueva convocatoria (SuperAdmin)
  - PUT `/update/{id}`: Actualizar convocatoria (SuperAdmin)
  - DELETE `/{id}`: Eliminar convocatoria (SuperAdmin)
- **Autorización**: SuperAdmin para operaciones de escritura
- **Conexiones**:
  - ← Recibe peticiones del Frontend
  - → Utiliza IConvocatoriaService

#### 2.8 StudentTestimoniesController
- **Ruta**: `/api/StudentTestimonies`
- **Responsabilidades**: Gestión de testimonios de estudiantes
- **Conexiones**:
  - → Utiliza IStudentTestimonyService, IStudentService

**Conexiones Generales de Controladores**:
- ← Reciben peticiones HTTPS del Frontend React
- → Pasan por Middleware (SecurityHeadersMiddleware, AuditLoggingMiddleware, CORS)
- → Utilizan Servicios mediante inyección de dependencias
- → Aplican autorización basada en roles (JWT)

---

## CAPA 3: CAPA DE APLICACIÓN (Middleware)

### 3.1 SecurityHeadersMiddleware
- **Tipo**: Middleware de Seguridad
- **Responsabilidades**:
  - Agregar headers de seguridad HTTP (X-Content-Type-Options, X-Frame-Options, etc.)
  - Prevenir ataques XSS y clickjacking
  - Configurar políticas de seguridad
- **Ejecución**: Se ejecuta antes de llegar a los controladores
- **Conexiones**:
  - ← Intercepta todas las peticiones HTTP
  - → Modifica headers de respuesta

### 3.2 AuditLoggingMiddleware
- **Tipo**: Middleware de Auditoría
- **Responsabilidades**:
  - Registrar eventos de acceso al sistema
  - Logging de intentos de autenticación (exitosos y fallidos)
  - Registro de IP, User-Agent, timestamp
  - Almacenar en base de datos (LoginAuditLog)
- **Conexiones**:
  - ← Intercepta todas las peticiones HTTP
  - → Escribe en base de datos mediante DbContext

### 3.3 CORS Policy
- **Tipo**: Política de CORS
- **Configuración**:
  - Orígenes permitidos:
    - `http://localhost:3000` (Desarrollo)
    - `https://dippro-website-*.vercel.app` (Producción)
  - Métodos: AllowAnyMethod
  - Headers: AllowAnyHeader
  - Credentials: AllowCredentials
- **Responsabilidades**: Permitir comunicación entre frontend y backend en diferentes dominios
- **Conexiones**:
  - ← Valida origen de peticiones
  - → Agrega headers CORS a respuestas

### 3.4 JWT Authentication Middleware
- **Tipo**: Middleware de Autenticación
- **Configuración**:
  - Esquema: JwtBearerDefaults
  - Validación de token: Issuer, Audience, Lifetime, SigningKey
  - RoleClaimType: ClaimTypes.Role
- **Responsabilidades**:
  - Validar tokens JWT en peticiones
  - Extraer claims de usuario y roles
  - Configurar ClaimsIdentity
- **Conexiones**:
  - ← Valida tokens JWT en headers Authorization
  - → Configura contexto de usuario autenticado

---

## CAPA 4: CAPA DE LÓGICA DE NEGOCIO (Services)

### Grupo: Servicios de Autenticación

#### 4.1 AuthService
- **Interfaz**: IAuthService
- **Responsabilidades**:
  - Coordinar proceso completo de autenticación
  - Validar credenciales con API externa
  - Gestionar tokens de acceso y refresh
  - Registrar eventos de autenticación
- **Conexiones**:
  - ← Utilizado por AuthController
  - → Utiliza UnimagdalenaAuthService
  - → Utiliza JwtTokenService
  - → Utiliza DbContext (para usuarios y auditoría)

#### 4.2 UnimagdalenaAuthService
- **Interfaz**: IUnimagdalenaAuthService
- **Tipo**: HTTP Client Service
- **Responsabilidades**:
  - Realizar peticiones HTTP a API de Unimagdalena
  - Validar credenciales de usuarios
  - Manejar timeouts y reintentos
- **Conexiones**:
  - ← Utilizado por AuthService
  - → Realiza peticiones HTTP a API Unimagdalena (Servicio Externo)

#### 4.3 JwtTokenService
- **Interfaz**: IJwtTokenService
- **Responsabilidades**:
  - Generar tokens JWT de acceso
  - Generar tokens JWT de refresh
  - Validar tokens JWT
  - Extraer claims de tokens
- **Configuración**: JwtSettings (SecretKey, Issuer, Audience, Expiration)
- **Conexiones**:
  - ← Utilizado por AuthService

### Grupo: Servicios de Convocatorias

#### 4.4 ConvocatoriaService
- **Interfaz**: IConvocatoriaService
- **Responsabilidades**:
  - CRUD de convocatorias
  - Validar reglas de negocio (fechas, estados)
  - Gestionar relaciones con empresas y programas requeridos
- **Conexiones**:
  - ← Utilizado por ConvocatoriasController
  - → Utiliza DbContext (Convocatoria, Company, ProgramaRequerido)
  - → Utiliza AutoMapper (DTOs ↔ Entities)

#### 4.5 CompanyService
- **Interfaz**: ICompanyService
- **Responsabilidades**: CRUD de empresas
- **Conexiones**:
  - ← Utilizado por CompaniesController
  - → Utiliza DbContext
  - → Utiliza AutoMapper

#### 4.6 ProgramaRequeridoService
- **Interfaz**: IProgramaRequeridoService
- **Responsabilidades**: Gestión de programas académicos requeridos
- **Conexiones**:
  - ← Utilizado por ProgramasRequeridosController
  - → Utiliza DbContext

#### 4.7 ResumeSubmissionService
- **Interfaz**: IResumeSubmissionService
- **Responsabilidades**:
  - Gestionar envío de CVs de estudiantes
  - Almacenar archivos PDF en sistema de archivos
  - Validar formato y tamaño de archivos
- **Conexiones**:
  - ← Utilizado por ResumeSubmissionsController
  - → Utiliza DbContext (ResumeSubmission)
  - → Escribe archivos en FileStorage

### Grupo: Servicios de Estudiantes

#### 4.13 StudentTestimonyService
- **Interfaz**: IStudentTestimonyService
- **Responsabilidades**: CRUD de testimonios de estudiantes
- **Conexiones**:
  - ← Utilizado por StudentTestimoniesController
  - → Utiliza DbContext (StudentTestimony, Student, TestimonyCompany)
  - → Escribe imágenes y videos en FileStorage

#### 4.14 StudentService
- **Interfaz**: IStudentService
- **Responsabilidades**: Gestión de información de estudiantes
- **Conexiones**:
  - ← Utilizado por StudentsController
  - → Utiliza DbContext (Student)

#### 4.15 TestimonyCompanyService
- **Interfaz**: ITestimonyCompanyService
- **Responsabilidades**: Gestión de empresas en testimonios
- **Conexiones**:
  - ← Utilizado por TestimonyCompaniesController
  - → Utiliza DbContext (TestimonyCompany)

#### 4.16 StudentTestimonyVideoService
- **Interfaz**: IStudentTestimonyVideoService
- **Responsabilidades**: Gestión de videos en testimonios
- **Conexiones**:
  - → Escribe videos en FileStorage

#### 4.17 StudentTestimonyGalleryImageService
- **Interfaz**: IStudentTestimonyGalleryImageService
- **Responsabilidades**: Gestión de imágenes de galería en testimonios
- **Conexiones**:
  - → Escribe imágenes en FileStorage

- **Interfaz**: IStepResourceService
- **Responsabilidades**: Gestión de recursos compartidos por pasos
- **Conexiones**:
  - ← Utilizado por StepResourcesController
  - → Utiliza DbContext (StepResource, StepResourceDetail)
  - → Escribe archivos en FileStorage

### Componente Compartido: AutoMapper
- **Tipo**: Biblioteca de Mapeo
- **Responsabilidades**:
  - Transformar Entities a DTOs
  - Transformar DTOs a Entities
  - Configuración mediante Profiles
- **Conexiones**:
  - ← Utilizado por todos los Servicios
  - → Mapea entre Models y DTOs

---

## CAPA 5: CAPA DE ACCESO A DATOS (Data Access Layer)

### 5.1 SliderDbContext
- **Tipo**: DbContext (Entity Framework Core)
- **Tecnología**: Entity Framework Core 8.0
- **Configuración**:
  - Connection Pooling: 128 conexiones
  - Provider: SQL Server
  - Migrations: Automáticas
- **Responsabilidades**:
  - Abstraer acceso a base de datos
  - Gestionar ciclo de vida de entidades
  - Aplicar configuraciones de mapeo ORM
  - Gestionar transacciones
- **DbSets Principales**:
  - **Convocatorias**: Convocatoria, Company, ProgramaRequerido, ResumeSubmission, ConvocatoriaRequirement, ConvocatoriaActividad
  - **Estudiantes**: Student, StudentTestimony, TestimonyCompany, StudentTestimonyVideo, StudentTestimonyGalleryImage
- **Características**:
  - Configuración de relaciones (One-to-Many, Many-to-Many)
  - Restricciones de integridad referencial (Cascade, Restrict, SetNull)
  - Índices optimizados para consultas frecuentes
  - Configuraciones de propiedades (MaxLength, Required, Conversions)
- **Conexiones**:
  - ← Utilizado por todos los Servicios
  - → Ejecuta consultas LINQ que se traducen a SQL
  - → Gestiona transacciones implícitas
  - → Se conecta a SQL Server mediante Connection String

---

## CAPA 6: CAPA DE PERSISTENCIA (Database)

### 6.1 SQL Server Database
- **Tipo**: Base de Datos Relacional
- **Tecnología**: Microsoft SQL Server
- **Características**:
  - Transaccionalidad ACID
  - Integridad referencial
  - Índices para optimización
  - Connection Pooling (128 conexiones)
- **Esquema Principal**:
  - **Tablas de Convocatorias**: Convocatorias, Companies, ProgramasRequeridos, ResumeSubmissions, ConvocatoriaRequirements, ConvocatoriaActividades, ConvocatoriaRequisitosVacante, ConvocatoriaPasosPostulacion, ConvocatoriaProgramasRequeridos
  - **Tablas de Estudiantes**: Students, StudentTestimonies, TestimonyCompanies, StudentTestimonyVideos, StudentTestimonyGalleryImages, StudentTestimonyAchievements, StudentTestimonyRecommendations
- **Conexiones**:
  - ← Recibe comandos SQL de Entity Framework Core
  - ← Recibe conexiones del Connection Pool
  - → Retorna resultados de consultas
  - → Ejecuta transacciones

---

## CAPA 7: SERVICIOS EXTERNOS

### 7.1 API Unimagdalena
- **Tipo**: API REST Externa
- **Propósito**: Validación de credenciales de usuarios
- **Tecnología**: HTTP Client
- **Configuración**:
  - Timeout configurado
  - Reintentos automáticos
  - Manejo de errores
- **Endpoints Utilizados**:
  - Validación de credenciales de estudiantes/profesores
- **Conexiones**:
  - ← Recibe peticiones HTTP de UnimagdalenaAuthService
  - → Retorna respuesta de validación (éxito/fallo)

### 7.2 Almacenamiento de Archivos (FileStorage)
- **Tipo**: Sistema de Archivos Local
- **Ubicación**: `wwwroot/uploads/`
- **Organización por Carpetas**:
  - `studentTestimonies/`: Fotos de perfil de estudiantes
  - `studentTestimoniesGallery/`: Imágenes de galería de testimonios
- **Tipos de Archivos**:
  - Imágenes: PNG, JPG, JPEG, WEBP
  - Documentos: PDF, XLSX
- **Responsabilidades**:
  - Almacenar archivos subidos por usuarios
  - Servir archivos estáticos mediante StaticFiles middleware
  - Validar tipos y tamaños de archivos
- **Conexiones**:
  - ← Recibe escrituras de archivos de múltiples Servicios
  - → Sirve archivos estáticos mediante HTTP

---

## FLUJOS DE DATOS PRINCIPALES

### Flujo 1: Autenticación de Usuario
1. **Frontend React** → Envía credenciales (POST `/api/auth/login`)
2. **AuthController** → Recibe petición, valida modelo
3. **SecurityHeadersMiddleware** → Agrega headers de seguridad
4. **AuditLoggingMiddleware** → Registra intento de login
5. **AuthController** → Invoca `AuthService.LoginAsync()`
6. **AuthService** → Invoca `UnimagdalenaAuthService.ValidateCredentialsAsync()`
7. **UnimagdalenaAuthService** → Realiza petición HTTP a **API Unimagdalena**
8. **API Unimagdalena** → Retorna validación (éxito/fallo)
9. **AuthService** → Si válido, invoca `JwtTokenService.GenerateTokenAsync()`
10. **JwtTokenService** → Genera token JWT
11. **AuthService** → Guarda refresh token en base de datos
12. **AuthController** → Retorna token al frontend
13. **AuditLoggingMiddleware** → Registra login exitoso en base de datos

### Flujo 2: Consulta de Convocatorias
1. **Frontend React** → Envía petición GET `/api/Convocatorias`
2. **SecurityHeadersMiddleware** → Agrega headers de seguridad
3. **AuditLoggingMiddleware** → Registra acceso
4. **ConvocatoriasController** → Valida autorización (si aplica)
5. **ConvocatoriasController** → Invoca `IConvocatoriaService.GetAllAsync()`
6. **ConvocatoriaService** → Consulta `DbContext.Convocatorias`
7. **SliderDbContext** → Ejecuta consulta LINQ → SQL
8. **SQL Server** → Ejecuta SELECT y retorna resultados
9. **SliderDbContext** → Mapea resultados a Entities
10. **ConvocatoriaService** → Utiliza AutoMapper para transformar Entities → DTOs
11. **ConvocatoriasController** → Retorna DTOs como JSON
12. **Frontend React** → Recibe y muestra datos

### Flujo 3: Creación de Convocatoria (SuperAdmin)
1. **Frontend React** → Envía datos (POST `/api/Convocatorias/create`) con JWT token
2. **JWT Authentication Middleware** → Valida token JWT
3. **SecurityHeadersMiddleware** → Agrega headers
4. **AuditLoggingMiddleware** → Registra acceso
5. **ConvocatoriasController** → Valida autorización (rol SuperAdmin)
6. **ConvocatoriasController** → Valida modelo (ModelState)
7. **ConvocatoriasController** → Invoca `IConvocatoriaService.CreateAsync(dto)`
8. **ConvocatoriaService** → Valida reglas de negocio
9. **ConvocatoriaService** → Utiliza AutoMapper para transformar DTO → Entity
10. **ConvocatoriaService** → Agrega Entity a `DbContext.Convocatorias`
11. **ConvocatoriaService** → Invoca `DbContext.SaveChangesAsync()`
12. **SliderDbContext** → Inicia transacción
13. **SQL Server** → Ejecuta INSERT
14. **SQL Server** → Confirma transacción
15. **ConvocatoriaService** → Retorna Entity convertida a DTO
16. **ConvocatoriasController** → Retorna CreatedAtAction con DTO
17. **Frontend React** → Recibe confirmación

### Flujo 4: Subida de Archivo (CV)
1. **Frontend React** → Envía archivo PDF (POST `/api/ResumeSubmissions`) con JWT
2. **JWT Authentication Middleware** → Valida token
3. **ResumeSubmissionsController** → Valida autorización y modelo
4. **ResumeSubmissionsController** → Invoca `IResumeSubmissionService.CreateAsync(dto, file)`
5. **ResumeSubmissionService** → Valida tipo y tamaño de archivo
6. **ResumeSubmissionService** → Genera nombre único para archivo
7. **ResumeSubmissionService** → Escribe archivo en `wwwroot/uploads/resume-submissions/`
8. **ResumeSubmissionService** → Crea Entity ResumeSubmission con ruta del archivo
9. **ResumeSubmissionService** → Guarda en base de datos mediante DbContext
10. **ResumeSubmissionService** → Retorna DTO con información del archivo
11. **ResumeSubmissionsController** → Retorna CreatedAtAction
12. **Frontend React** → Recibe confirmación

---

## RELACIONES ENTRE COMPONENTES

### Relaciones de Dependencia (Inyección de Dependencias):
- **Todos los Controladores** dependen de **Interfaces de Servicios**
- **Todos los Servicios** dependen de **SliderDbContext**
- **Todos los Servicios** utilizan **AutoMapper**
- **AuthService** depende de **UnimagdalenaAuthService** y **JwtTokenService**
- **Middleware** se ejecuta en el pipeline de ASP.NET Core

### Relaciones de Comunicación:
- **Frontend React** ↔ **Controladores**: HTTPS/REST
- **Controladores** ↔ **Servicios**: Inyección de dependencias (métodos)
- **Servicios** ↔ **DbContext**: Métodos LINQ
- **DbContext** ↔ **SQL Server**: SQL mediante Entity Framework
- **UnimagdalenaAuthService** ↔ **API Unimagdalena**: HTTP Client
- **Servicios** ↔ **FileStorage**: File I/O (System.IO)

### Relaciones de Ejecución (Pipeline):
1. **CORS Policy** → Valida origen
2. **SecurityHeadersMiddleware** → Agrega headers
3. **AuditLoggingMiddleware** → Registra acceso
4. **JWT Authentication** → Valida token
5. **Authorization** → Valida roles
6. **Controller** → Procesa petición
7. **Service** → Ejecuta lógica
8. **DbContext** → Accede a datos
9. **Response** → Retorna al cliente

---

## NOTAS ADICIONALES PARA EL DIAGRAMA

### Agrupaciones Visuales:
- Agrupa todos los Controladores en un contenedor "Capa de Presentación"
- Agrupa todos los Servicios en un contenedor "Capa de Lógica de Negocio"
- Agrupa Middleware en un contenedor "Capa de Aplicación"
- Agrupa DbContext y AutoMapper en "Capa de Acceso a Datos"

### Etiquetas de Conexiones:
- **"HTTPS/REST"**: Para conexiones Frontend ↔ Controllers
- **"Dependency Injection"**: Para Controllers ↔ Services
- **"LINQ/ORM"**: Para Services ↔ DbContext
- **"SQL"**: Para DbContext ↔ SQL Server
- **"HTTP Client"**: Para UnimagdalenaAuthService ↔ API Unimagdalena
- **"File I/O"**: Para Services ↔ FileStorage
- **"Pipeline"**: Para Middleware ↔ Controllers

### Título del Diagrama:
**"Arquitectura del Sistema Backend - DIPPRO Website"**

### Fuente:
**"Elaborado por: [Nelson Martinez] | Fecha: [04/12/2025] | Versión: 1.0"**