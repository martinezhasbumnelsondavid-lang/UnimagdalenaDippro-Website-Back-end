# Descripción de la Arquitectura del Sistema - DIPPRO Website Backend

## 5.2.1. Arquitectura de la Solución

### Introducción

La arquitectura del sistema backend para el sitio web DIPPRO está diseñada siguiendo los principios de arquitectura en capas (Layered Architecture) y el patrón de diseño Repository/Service. Esta arquitectura garantiza la separación de responsabilidades, facilitando el mantenimiento, la escalabilidad y la prueba del sistema.

### Justificación Arquitectónica

La solución se integra dentro del ecosistema de la Universidad del Magdalena, específicamente para el programa de prácticas profesionales. La arquitectura propuesta permite:

1. **Modularidad**: Organización por módulos funcionales (Convocatorias, Calendario, Estudiantes, Empresas, etc.)
2. **Escalabilidad**: Separación de capas permite escalar componentes independientemente
3. **Mantenibilidad**: Código organizado y fácil de entender
4. **Seguridad**: Middleware dedicado para seguridad y auditoría
5. **Integración**: Facilita la integración con sistemas externos (API Unimagdalena)

### Componentes Principales de la Arquitectura

#### 1. Capa de Presentación (Controllers)

**Responsabilidades:**
- Recibir y validar peticiones HTTP
- Gestionar respuestas HTTP
- Aplicar autorización basada en roles
- Delegar lógica de negocio a los servicios

**Componentes:**
- `AuthController`: Gestión de autenticación y autorización
- `ConvocatoriasController`: Gestión de convocatorias de prácticas
- `CalendarControllers`: Gestión de eventos y fechas académicas
- `CompaniesControllers`: Gestión de empresas aliadas y destacadas
- `StudentsControllers`: Gestión de testimonios y estudiantes
- `StatisticsController`: Gestión de estadísticas del sistema

**Interacciones:**
- Recibe peticiones del frontend React
- Valida autenticación mediante JWT
- Aplica políticas de autorización por roles
- Retorna respuestas JSON estructuradas

#### 2. Capa de Aplicación (Middleware)

**Responsabilidades:**
- Interceptar todas las peticiones HTTP
- Aplicar políticas de seguridad
- Registrar eventos de auditoría
- Gestionar CORS para el frontend

**Componentes:**
- `SecurityHeadersMiddleware`: Agrega headers de seguridad HTTP
- `AuditLoggingMiddleware`: Registra eventos de acceso y autenticación
- `CORS Policy`: Permite comunicación con aplicación React

**Interacciones:**
Se ejecuta antes de llegar a los controladores
Registra información de seguridad y auditoría
Aplica restricciones de origen para peticiones

#### 3. Capa de Lógica de Negocio (Services)

**Responsabilidades:**
Implementar la lógica de negocio del sistema
Transformar entidades a DTOs y viceversa
Validar reglas de negocio
Coordinar operaciones entre múltiples entidades

**Componentes Principales:**

**Servicios de Autenticación:**
`AuthService`: Coordina el proceso de autenticación
`UnimagdalenaAuthService`: Integración con API externa de Unimagdalena
`JwtTokenService`: Generación y validación de tokens JWT

**Servicios de Convocatorias:**
`ConvocatoriaService`: Gestión de convocatorias
`CompanyService`: Gestión de empresas
`ProgramaRequeridoService`: Gestión de programas académicos requeridos

**Servicios de Calendario:**
`CalendarEventService`: Gestión de eventos del calendario
`AcademicDateService`: Gestión de fechas académicas

**Servicios de Empresas Destacadas:**
`FeaturedPeriodService`: Gestión de períodos destacados
`AllyCompanyService`: Gestión de empresas aliadas
`FeaturedAssignmentService`: Gestión de asignaciones destacadas

**Servicios de Estudiantes:**
`StudentTestimonyService`: Gestión de testimonios de estudiantes
`StudentService`: Gestión de información de estudiantes

**Servicios de Recursos:**
`StepResourceService`: Recursos compartidos por pasos
`HeroImageService`: Gestión de imágenes hero
`GedopracVideoResourceService` / `GedopracDocumentResourceService`: Recursos GEDOPRAC
`PrePracticasVideoResourceService` / `PrePracticasDocumentResourceService`: Recursos pre-prácticas

**Interacciones:**
- Recibe solicitudes de los controladores mediante inyección de dependencias
- Utiliza AutoMapper para transformaciones DTO ↔ Entity
- Accede a datos mediante Entity Framework Core
- Gestiona archivos en el sistema de archivos

#### 4. Capa de Acceso a Datos (Data Access Layer)

**Responsabilidades:**
Abstraer el acceso a la base de datos
Gestionar el ciclo de vida de las entidades
Aplicar configuraciones de mapeo objeto-relacional
Optimizar consultas mediante connection pooling

**Componentes:**
`SliderDbContext`: Contexto principal de Entity Framework Core
`AutoMapper`: Configuración de mapeo entre entidades y DTOs

**Características:**
Connection Pooling configurado con tamaño de 128 conexiones
Migrations automáticas para gestión de esquema
Configuración de relaciones y restricciones de integridad referencial
Índices optimizados para consultas frecuentes

**Interacciones:**
Proporciona acceso a entidades mediante DbSet
Ejecuta consultas LINQ que se traducen a SQL
Gestiona transacciones implícitas

#### 5. Capa de Persistencia (Database)

**Responsabilidades:**
- Almacenar datos de forma persistente
- Garantizar integridad referencial
- Optimizar rendimiento mediante índices
- Proporcionar transaccionalidad ACID

**Tecnología:**
- SQL Server: Base de datos relacional

**Entidades Principales:**
- **Convocatorias**: Convocatoria, Company, ProgramaRequerido, ResumeSubmission
- **Estudiantes**: Student, StudentTestimony, TestimonyCompany
- **Calendario**: CalendarEvent, AcademicDate
- **Empresas**: AllyCompany, FeaturedPeriod, FeaturedAssignment
- **Recursos**: StepResource, HeroImage, TutorGuideResource, GedopracVideoResource, GedopracDocumentResource
- **Autenticación**: User, Role, Permission, LoginAuditLog
- **General**: TeamMember, Statistic, Modality, AcademicProgram, Faculty

**Interacciones:**
- Recibe comandos SQL generados por Entity Framework
- Retorna resultados de consultas
- Ejecuta transacciones para garantizar consistencia

#### 6. Servicios Externos

**API Unimagdalena:**
- **Propósito**: Validación de credenciales de usuarios
- **Tecnología**: HTTP Client con configuración de timeout y reintentos
- **Interacción**: El servicio de autenticación realiza peticiones HTTP para validar credenciales

**Almacenamiento de Archivos:**
- **Propósito**: Almacenar archivos subidos (imágenes, documentos, videos)
- **Ubicación**: Sistema de archivos local en `wwwroot/uploads`
- **Organización**: Carpetas por tipo de recurso (slider, team, studentTestimonies, etc.)

### Flujo de Datos Típico

#### Flujo de Autenticación:
1. Cliente envía credenciales a `AuthController`
2. `AuthController` delega a `AuthService`
3. `AuthService` valida con `UnimagdalenaAuthService` (API externa)
4. Si es válido, `JwtTokenService` genera token JWT
5. Token se retorna al cliente
6. `AuditLoggingMiddleware` registra el evento

#### Flujo de Consulta de Datos:
1. Cliente realiza petición GET a un controlador
2. Middleware valida seguridad y registra auditoría
3. Controlador valida autorización (si aplica)
4. Controlador invoca servicio correspondiente
5. Servicio consulta datos mediante `DbContext`
6. Entity Framework ejecuta consulta SQL
7. Resultados se mapean a DTOs con AutoMapper
8. DTOs se retornan como JSON al cliente

#### Flujo de Creación/Actualización:
1. Cliente envía datos en petición POST/PUT
2. Middleware procesa petición
3. Controlador valida modelo y autorización
4. Controlador invoca servicio
5. Servicio valida reglas de negocio
6. Servicio transforma DTO a Entity con AutoMapper
7. Servicio persiste mediante `DbContext`
8. Entity Framework ejecuta INSERT/UPDATE
9. Resultado se retorna al cliente

### Decisiones de Diseño

1. **Arquitectura en Capas**: Facilita separación de responsabilidades y testing
2. **Patrón Repository/Service**: Abstrae lógica de acceso a datos
3. **Inyección de Dependencias**: Facilita testing y mantenimiento
4. **DTOs con AutoMapper**: Separa modelos de dominio de modelos de transferencia
5. **JWT Authentication**: Autenticación stateless y escalable
6. **Connection Pooling**: Optimiza uso de conexiones a base de datos
7. **Middleware de Seguridad**: Centraliza políticas de seguridad
8. **CORS Configurado**: Permite comunicación con frontend en diferentes dominios

### Alineación con Requisitos

La arquitectura cumple con los requisitos identificados:

- **Funcionalidad**: Módulos organizados cubren todos los casos de uso
- **Seguridad**: Autenticación JWT, autorización por roles, middleware de seguridad
- **Rendimiento**: Connection pooling, índices en base de datos
- **Mantenibilidad**: Separación de capas, código organizado
- **Integración**: HTTP Client para API externa, CORS para frontend
- **Auditoría**: Middleware de logging de eventos de seguridad

### Conclusión

La arquitectura propuesta proporciona una base sólida, escalable y mantenible para el sistema backend del sitio web DIPPRO. La separación en capas, el uso de patrones de diseño establecidos y la integración con sistemas externos garantizan que el sistema cumpla con los objetivos funcionales y no funcionales definidos.
