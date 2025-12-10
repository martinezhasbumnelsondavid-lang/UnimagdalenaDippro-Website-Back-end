# Descripción Técnica del Modelo de Persistencia de Datos
## Sistema Backend DIPPRO Website

---

## 1. INTRODUCCIÓN

El modelo de persistencia de datos del sistema DIPPRO Website está diseñado utilizando una base de datos relacional SQL Server, implementado mediante Entity Framework Core 8.0. El modelo sigue los principios de normalización de bases de datos relacionales y garantiza la integridad referencial mediante restricciones y relaciones bien definidas.

El modelo está organizado en **9 módulos funcionales** que agrupan entidades relacionadas según su propósito dentro del sistema:

1. **Convocatorias**: Gestión de convocatorias de prácticas profesionales
2. **Estudiantes y Testimonios**: Información de estudiantes y sus testimonios
3. **Autenticación y Seguridad**: Sistema de usuarios, roles y permisos
4. **Programas Académicos**: Información de facultades y programas académicos
5. **Empresas Destacadas**: Gestión de empresas aliadas y períodos destacados
6. **Calendario**: Eventos y fechas académicas
7. **Recursos Educativos**: Materiales educativos diversos
8. **Modalidades**: Modalidades de prácticas profesionales
9. **Información General**: Información general del sistema

---

## 2. DISEÑO DEL MODELO

### 2.1 Principios de Diseño

El modelo de datos sigue los siguientes principios:

- **Normalización**: El modelo está normalizado hasta la tercera forma normal (3NF) para evitar redundancia de datos
- **Integridad Referencial**: Todas las relaciones están definidas con restricciones de integridad referencial
- **Índices Optimizados**: Se han creado índices en campos de búsqueda frecuente y combinaciones de campos
- **Tipos de Datos Apropiados**: Uso de tipos de datos SQL Server optimizados para cada campo
- **Restricciones de Dominio**: Validaciones a nivel de base de datos mediante tipos enumerados y restricciones CHECK.

### 2.2 Tecnologías Utilizadas

- **Sistema de Gestión de Base de Datos**: Microsoft SQL Server
- **ORM**: Entity Framework Core 8.0
- **Connection Pooling**: Configurado con 128 conexiones simultáneas
- **Migrations**: Sistema de migraciones automáticas para gestión de esquema

---

## 3. MÓDULOS DEL MODELO DE DATOS

### 3.1 Módulo de Convocatorias

Este módulo gestiona toda la información relacionada con las convocatorias de prácticas profesionales.

#### Entidades Principales:

**Company (Empresa)**
- Almacena información de empresas que publican convocatorias
- Relación 1:N con Convocatoria
- Campos principales: Id, Name, CreatedAt

**Convocatoria**
- Entidad central del módulo
- Contiene toda la información de una convocatoria (título, fechas, descripción, requisitos, etc.)
- Relaciones:
  - Pertenece a una Company (N:1)
  - Tiene múltiples Requirements, Actividades, RequisitosVacante, PasosPostulacion (1:N)
  - Relación N:M con ProgramaRequerido mediante tabla de unión
  - Tiene múltiples ResumeSubmissions (1:N)
- Índices optimizados en Status y combinación (Status, EndDate) para consultas de convocatorias activas

**ConvocatoriaProgramaRequerido**
- Tabla de unión para relación N:M entre Convocatoria y ProgramaRequerido
- Índice único compuesto para evitar duplicados

**ResumeSubmission**
- Almacena información de CVs enviados por estudiantes
- Índices en ConvocatoriaId y combinación (ConvocatoriaId, CreatedAt) para consultas eficientes

### 3.2 Módulo de Estudiantes y Testimonios

Gestiona información de estudiantes y sus testimonios sobre prácticas profesionales.

#### Entidades Principales:

**Student**
- Información básica de estudiantes
- Relación 1:N con StudentTestimony

**StudentTestimony**
- Testimonio de un estudiante sobre su experiencia en prácticas
- Relaciones múltiples:
  - Pertenece a un Student (N:1)
  - Pertenece a un ProgramaRequerido (N:1)
  - Pertenece a un TestimonyCompany (N:1)
  - Tiene múltiples Videos, GalleryImages, Achievements, Recommendations (1:N)

**TestimonyCompany**
- Empresas mencionadas en testimonios
- Relación 1:N con StudentTestimony

### 3.3 Módulo de Autenticación y Seguridad

Sistema completo de autenticación y autorización basado en roles y permisos.

#### Entidades Principales:

**User**
- Información de usuarios del sistema
- Campos de seguridad: FailedLoginAttempts, LockedUntil, RefreshTokenHash
- Índice único en Username
- Relaciones:
  - N:M con Role mediante UserRole
  - 1:N con LoginAuditLog

**Role**
- Roles del sistema (ej: SuperAdmin, Admin, User)
- Índice único en Name
- Relaciones:
  - N:M con User mediante UserRole
  - N:M con Permission mediante RolePermission

**Permission**
- Permisos específicos del sistema
- Índice único en Name
- Relación N:M con Role mediante RolePermission

**UserRole y RolePermission**
- Tablas de unión para relaciones N:M
- Índices únicos compuestos para evitar duplicados

**LoginAuditLog**
- Registro de auditoría de intentos de login
- Índices en Timestamp y combinación (Username, Timestamp) para consultas de auditoría
- Relación opcional con User (SetNull) para registrar intentos de usuarios no existentes

### 3.4 Módulo de Programas Académicos

Gestiona información completa de facultades y programas académicos.

#### Entidades Principales:

**Faculty**
- Facultades de la universidad
- Relación 1:N con AcademicProgram y ProgramaRequerido

**AcademicProgram**
- Programas académicos completos
- Relaciones:
  - Pertenece a una Faculty (N:1)
  - Tiene un QualifiedRegistry (1:1)
  - Tiene un ContactInfo (1:1)
  - Tiene múltiples Accreditations, OccupationalAreas, LearningOutcomes (1:N)

**QualifiedRegistry y ContactInfo**
- Relaciones 1:1 con AcademicProgram
- Eliminación en cascada al eliminar el programa

### 3.5 Módulo de Empresas Destacadas

Gestiona períodos destacados y empresas aliadas.

#### Entidades Principales:

**AllyCompany**
- Empresas aliadas del sistema
- Índice único en Name
- Relaciones:
  - 1:1 con FeaturedPeriodTopCompany (empresa top de un período)
  - N:M con FeaturedPeriod mediante FeaturedPeriodCompany

**FeaturedPeriod**
- Períodos de tiempo donde se destacan empresas
- Índice único en Name
- Relaciones:
  - 1:1 con FeaturedPeriodTopCompany
  - 1:N con FeaturedPeriodCompany

**FeaturedPeriodCompany**
- Tabla de unión N:M entre FeaturedPeriod y AllyCompany
- Índice único compuesto para evitar duplicados

### 3.6 Módulo de Calendario

Gestiona eventos y fechas académicas.

#### Entidades Principales:

**CalendarEvent**
- Eventos del calendario
- Índice en Type para consultas por tipo
- Tipo almacenado como int (enum CalendarType)

**AcademicDate**
- Fechas académicas importantes
- Índice en Type para consultas por tipo
- Tipo almacenado como int (enum CalendarType)

### 3.7 Módulo de Recursos Educativos

Gestiona diversos tipos de recursos educativos.

#### Entidades Principales:

**StepResource y StepResourceDetail**
- Recursos compartidos por pasos
- Relación 1:1 entre ambas entidades
- Índice compuesto en (ResourceType, StepNumber)

**HeroImage**
- Imágenes hero del sitio
- Índices en Type y combinación (Type, Order) para ordenamiento

**TutorGuideResource, GedopracVideoResource, GedopracDocumentResource, PrePracticasVideoResource, PrePracticasDocumentResource, IntershipRegulation**
- Diferentes tipos de recursos educativos
- Índices optimizados según campos de búsqueda frecuente

### 3.8 Módulo de Modalidades

Gestiona modalidades de prácticas profesionales.

#### Entidades Principales:

**Modality**
- Modalidades de prácticas
- Índice en Type
- Relación 1:N con ModalityRequirement

**ModalityRequirement**
- Requisitos de cada modalidad
- Eliminación en cascada al eliminar la modalidad

### 3.9 Módulo de Información General

Información general del sistema.

#### Entidades Principales:

**TeamMember**
- Miembros del equipo
- Sin relaciones con otras entidades

**Statistic**
- Estadísticas del sistema
- Índice único compuesto en (Type, Key) para evitar duplicados

---

## 4. RELACIONES Y RESTRICCIONES

### 4.1 Tipos de Relaciones

El modelo implementa tres tipos principales de relaciones:

1. **One-to-Many (1:N)**: La mayoría de las relaciones del modelo
   - Ejemplo: Company → Convocatoria (una empresa tiene muchas convocatorias)

2. **One-to-One (1:1)**: Relaciones donde una entidad tiene exactamente una instancia de otra
   - Ejemplo: AcademicProgram → QualifiedRegistry

3. **Many-to-Many (N:M)**: Implementadas mediante tablas de unión
   - Ejemplo: Convocatoria ↔ ProgramaRequerido (ConvocatoriaProgramaRequerido)
   - Ejemplo: User ↔ Role (UserRole)

### 4.2 Comportamientos de Eliminación

Se han configurado tres comportamientos de eliminación según la lógica de negocio:

1. **Cascade**: Eliminación en cascada
   - Se usa cuando las entidades hijas no tienen sentido sin la entidad padre
   - Ejemplo: Al eliminar una Convocatoria, se eliminan sus Requirements

2. **Restrict**: Restricción de eliminación
   - Se usa cuando no se puede eliminar la entidad padre si tiene entidades hijas
   - Ejemplo: No se puede eliminar una Company si tiene Convocatorias activas

3. **SetNull**: Establecer NULL en la FK
   - Se usa cuando la relación es opcional
   - Ejemplo: Al eliminar un User, los LoginAuditLogs mantienen el registro pero sin referencia al usuario

### 4.3 Índices y Optimización

Se han creado índices estratégicos para optimizar el rendimiento:

- **Índices únicos**: Para campos que no pueden duplicarse (Username, Name, etc.)
- **Índices compuestos**: Para consultas frecuentes que filtran por múltiples campos
- **Índices simples**: Para campos de búsqueda frecuente (Type, Timestamp, etc.)

Ejemplos de índices:
- `Convocatorias(Status, EndDate)`: Para consultas de convocatorias activas por fecha
- `ResumeSubmissions(ConvocatoriaId, CreatedAt)`: Para consultas de CVs por convocatoria ordenados por fecha
- `LoginAuditLogs(Username, Timestamp)`: Para consultas de auditoría por usuario y fecha

---

## 5. INTEGRIDAD Y VALIDACIÓN

### 5.1 Restricciones de Integridad Referencial

Todas las relaciones están protegidas por restricciones de integridad referencial:
- No se pueden crear registros huérfanos (FK debe existir en la tabla padre)
- No se pueden eliminar registros padre si tienen hijos (cuando está configurado Restrict)
- Eliminación automática de registros hijos (cuando está configurado Cascade)

### 5.2 Validaciones a Nivel de Base de Datos

- **Campos Required**: Campos obligatorios mediante `IsRequired()`
- **Longitud Máxima**: Restricciones de longitud mediante `HasMaxLength()`
- **Valores Únicos**: Índices únicos para campos que no pueden duplicarse
- **Valores por Defecto**: Valores predeterminados para campos opcionales

### 5.3 Tipos Enumerados

Varios campos utilizan tipos enumerados almacenados como int:
- CalendarType, StatisticType, StepResourceType, HeroImageType, etc.
- Esto permite validación a nivel de aplicación y mejor rendimiento que strings

---

## 6. CARACTERÍSTICAS TÉCNICAS

### 6.1 Connection Pooling

- **Tamaño del Pool**: 128 conexiones simultáneas
- **Beneficio**: Optimiza el uso de recursos y mejora el rendimiento en aplicaciones de alta concurrencia

### 6.2 Migrations

- **Sistema**: Entity Framework Core Migrations
- **Ventaja**: Control de versiones del esquema de base de datos
- **Uso**: Migraciones automáticas al iniciar la aplicación

### 6.3 Transacciones

- **Gestión**: Automática mediante Entity Framework Core
- **Scope**: Por operación SaveChanges()
- **ACID**: Garantizado por SQL Server

---

## 7. ESTADÍSTICAS DEL MODELO

- **Total de Entidades**: ~50 entidades
- **Total de Relaciones**: ~40 relaciones
- **Tablas de Unión**: 4 tablas (ConvocatoriaProgramaRequerido, UserRole, RolePermission, FeaturedPeriodCompany)
- **Relaciones 1:1**: 4 relaciones
- **Relaciones 1:N**: ~30 relaciones
- **Relaciones N:M**: 4 relaciones
- **Índices**: ~25 índices (únicos, compuestos y simples)

---

## 8. CONSIDERACIONES DE ESCALABILIDAD

### 8.1 Optimizaciones Implementadas

- Índices estratégicos en campos de búsqueda frecuente
- Connection pooling para manejo eficiente de conexiones
- Normalización para evitar redundancia y mejorar mantenibilidad

### 8.2 Posibles Mejoras Futuras

- Particionamiento de tablas grandes (LoginAuditLogs, ResumeSubmissions)
- Archivo histórico de datos antiguos
- Replicación para lectura en sistemas de alta carga

---

## 9. CONCLUSIÓN

El modelo de persistencia de datos del sistema DIPPRO Website está diseñado para:

- **Escalabilidad**: Estructura normalizada que permite crecimiento
- **Integridad**: Restricciones que garantizan consistencia de datos
- **Rendimiento**: Índices optimizados para consultas frecuentes
- **Mantenibilidad**: Organización modular y relaciones claras
- **Seguridad**: Sistema robusto de autenticación y auditoría

El modelo cumple con los requisitos funcionales del sistema y proporciona una base sólida para el almacenamiento y gestión de información relacionada con prácticas profesionales en la Universidad del Magdalena.

---

## REFERENCIAS

- Microsoft SQL Server Documentation
- Entity Framework Core 8.0 Documentation
- Database Design Best Practices
- Normalization Principles (1NF, 2NF, 3NF)
