# Modelo de Persistencia de Datos - DIPPRO Website
## Diagrama Entidad-Relación (ER)

---

## DESCRIPCIÓN PARA LUCIDCHART

### Notación: Crow's Foot (Notación IE)

### Organización Visual Recomendada:
- **Centro**: Entidades principales (Convocatoria, Student, Company)
- **Alrededor**: Entidades relacionadas agrupadas por módulos
- **Colores por módulo**:
  - Convocatorias: Azul
  - Estudiantes/Testimonios: Verde
  - Autenticación: Rojo
  - Recursos: Naranja
  - Calendario: Amarillo
  - Empresas Destacadas: Morado
  - General: Gris

---

## MÓDULO 1: CONVOCATORIAS

### 1.1 Company (Empresa)
**Tabla**: `Companies`
- **Id** (PK, int, Identity)
- **Name** (nvarchar(200), Required)
- **CreatedAt** (datetime2)

**Relaciones**:
- 1..* → Convocatoria (Una empresa tiene muchas convocatorias)

---

### 1.2 Convocatoria
**Tabla**: `Convocatorias`
- **Id** (PK, int, Identity)
- **Title** (nvarchar(300), Required)
- **CompanyId** (FK, int, Required) → Company.Id
- **Type** (nvarchar(100))
- **Status** (nvarchar(50), Default: "Activa")
- **StartDate** (datetime2, Required)
- **EndDate** (datetime2, Required)
- **Location** (nvarchar(200))
- **Vacancies** (int)
- **Description** (nvarchar(max))
- **Modality** (nvarchar(100))
- **Duration** (nvarchar(100))
- **ModalidadVinculacion** (nvarchar(100))
- **RemuneracionEconomica** (nvarchar(200), Default: "Sin remuneración")
- **PerfilProfesionalRequerido** (nvarchar(max))
- **ModalidadTrabajo** (nvarchar(50), Default: "Presencial")
- **TipoPostulacion** (nvarchar(50), Default: "GEDOPRAC")
- **EnlacePostulacion** (nvarchar(500))
- **PerfilVacante** (nvarchar(200))
- **Urgency** (nvarchar(50), Default: "Media")
- **Featured** (bit, Default: false)
- **CreatedAt** (datetime2)
- **UpdatedAt** (datetime2, nullable)

**Índices**:
- Índice compuesto: (Status, EndDate)
- Índice: Status

**Relaciones**:
- *..1 ← Company (Muchas convocatorias pertenecen a una empresa) - Restrict Delete
- 1..* → ConvocatoriaRequirement
- 1..* → ConvocatoriaActividad
- 1..* → ConvocatoriaRequisitoVacante
- 1..* → ConvocatoriaPasoPostulacion
- 1..* → ConvocatoriaProgramaRequerido
- 1..* → ResumeSubmission

---

### 1.3 ConvocatoriaRequirement
**Tabla**: `ConvocatoriaRequirements`
- **Id** (PK, int, Identity)
- **ConvocatoriaId** (FK, int, Required) → Convocatoria.Id
- **Description** (nvarchar(max))

**Relaciones**:
- *..1 ← Convocatoria (Muchos requisitos pertenecen a una convocatoria) - Cascade Delete

---

### 1.4 ConvocatoriaActividad
**Tabla**: `ConvocatoriaActividades`
- **Id** (PK, int, Identity)
- **ConvocatoriaId** (FK, int, Required) → Convocatoria.Id
- **Description** (nvarchar(max))

**Relaciones**:
- *..1 ← Convocatoria (Muchas actividades pertenecen a una convocatoria) - Cascade Delete

---

### 1.5 ConvocatoriaRequisitoVacante
**Tabla**: `ConvocatoriaRequisitosVacante`
- **Id** (PK, int, Identity)
- **ConvocatoriaId** (FK, int, Required) → Convocatoria.Id
- **Description** (nvarchar(max))

**Relaciones**:
- *..1 ← Convocatoria (Muchos requisitos de vacante pertenecen a una convocatoria) - Cascade Delete

---

### 1.6 ConvocatoriaPasoPostulacion
**Tabla**: `ConvocatoriaPasosPostulacion`
- **Id** (PK, int, Identity)
- **ConvocatoriaId** (FK, int, Required) → Convocatoria.Id
- **StepNumber** (int)
- **Description** (nvarchar(max))

**Relaciones**:
- *..1 ← Convocatoria (Muchos pasos pertenecen a una convocatoria) - Cascade Delete

---

### 1.7 ProgramaRequerido
**Tabla**: `ProgramasRequeridos`
- **Id** (PK, int, Identity)
- **FacultyId** (FK, int, Required) → Faculty.Id
- **Name** (nvarchar(200), Required)

**Relaciones**:
- *..1 ← Faculty (Muchos programas requeridos pertenecen a una facultad) - Restrict Delete
- 1..* → ConvocatoriaProgramaRequerido
- 1..* → StudentTestimony

---

### 1.8 ConvocatoriaProgramaRequerido (Tabla de Unión)
**Tabla**: `ConvocatoriaProgramasRequeridos`
- **Id** (PK, int, Identity)
- **ConvocatoriaId** (FK, int, Required) → Convocatoria.Id
- **ProgramaRequeridoId** (FK, int, Required) → ProgramaRequerido.Id

**Índices**:
- Índice único compuesto: (ConvocatoriaId, ProgramaRequeridoId)

**Relaciones**:
- *..1 ← Convocatoria (Muchas relaciones pertenecen a una convocatoria) - Cascade Delete
- *..1 ← ProgramaRequerido (Muchas relaciones pertenecen a un programa requerido) - Restrict Delete

---

### 1.9 ResumeSubmission
**Tabla**: `ResumeSubmissions`
- **Id** (PK, int, Identity)
- **ConvocatoriaId** (FK, int, Required) → Convocatoria.Id
- **StudentName** (nvarchar(200), Required)
- **StudentCode** (nvarchar(50), nullable)
- **IdentificationNumber** (nvarchar(50), nullable)
- **ResumeFilePath** (nvarchar(500), Required)
- **CreatedAt** (datetime2)
- **UpdatedAt** (datetime2)

**Índices**:
- Índice: ConvocatoriaId
- Índice compuesto: (ConvocatoriaId, CreatedAt)

**Relaciones**:
- *..1 ← Convocatoria (Muchos envíos de CV pertenecen a una convocatoria) - Cascade Delete

---

## MÓDULO 2: ESTUDIANTES Y TESTIMONIOS

### 2.1 Student
**Tabla**: `Students`
- **Id** (PK, int, Identity)
- **Name** (nvarchar(200), Required)
- **StudentCode** (nvarchar(50))
- **Email** (nvarchar(200))
- **PhotoUrl** (nvarchar(500))

**Relaciones**:
- 1..* → StudentTestimony (Un estudiante tiene muchos testimonios) - Restrict Delete

---

### 2.2 TestimonyCompany
**Tabla**: `TestimonyCompanies`
- **Id** (PK, int, Identity)
- **Name** (nvarchar(200), Required)
- **LogoUrl** (nvarchar(500))

**Relaciones**:
- 1..* → StudentTestimony (Una empresa de testimonio tiene muchos testimonios) - Restrict Delete

---

### 2.3 StudentTestimony
**Tabla**: `StudentTestimonies`
- **Id** (PK, int, Identity)
- **StudentId** (FK, int, Required) → Student.Id
- **ProgramaRequeridoId** (FK, int, Required) → ProgramaRequerido.Id
- **TestimonyCompanyId** (FK, int, Required) → TestimonyCompany.Id
- **Duration** (nvarchar(100), nullable)
- **ShortText** (nvarchar(300), nullable)
- **FullText** (nvarchar(max), nullable)
- **CreatedAt** (datetime2)
- **UpdatedAt** (datetime2, nullable)

**Relaciones**:
- *..1 ← Student (Muchos testimonios pertenecen a un estudiante) - Restrict Delete
- *..1 ← ProgramaRequerido (Muchos testimonios pertenecen a un programa requerido) - Restrict Delete
- *..1 ← TestimonyCompany (Muchos testimonios pertenecen a una empresa de testimonio) - Restrict Delete
- 1..* → StudentTestimonyVideo
- 1..* → StudentTestimonyGalleryImage
- 1..* → StudentTestimonyAchievement
- 1..* → StudentTestimonyRecommendation

---

### 2.4 StudentTestimonyVideo
**Tabla**: `StudentTestimonyVideos`
- **Id** (PK, int, Identity)
- **StudentTestimonyId** (FK, int, Required) → StudentTestimony.Id
- **VideoUrl** (nvarchar(500), Required)
- **ThumbnailUrl** (nvarchar(500))

**Relaciones**:
- *..1 ← StudentTestimony (Muchos videos pertenecen a un testimonio) - Cascade Delete

---

### 2.5 StudentTestimonyGalleryImage
**Tabla**: `StudentTestimonyGalleryImages`
- **Id** (PK, int, Identity)
- **StudentTestimonyId** (FK, int, Required) → StudentTestimony.Id
- **ImageUrl** (nvarchar(500), Required)

**Relaciones**:
- *..1 ← StudentTestimony (Muchas imágenes pertenecen a un testimonio) - Cascade Delete

---

### 2.6 StudentTestimonyAchievement
**Tabla**: `StudentTestimonyAchievements`
- **Id** (PK, int, Identity)
- **StudentTestimonyId** (FK, int, Required) → StudentTestimony.Id
- **Description** (nvarchar(max))

**Relaciones**:
- *..1 ← StudentTestimony (Muchos logros pertenecen a un testimonio) - Cascade Delete

---

### 2.7 StudentTestimonyRecommendation
**Tabla**: `StudentTestimonyRecommendations`
- **Id** (PK, int, Identity)
- **StudentTestimonyId** (FK, int, Required) → StudentTestimony.Id
- **Description** (nvarchar(max))

**Relaciones**:
- *..1 ← StudentTestimony (Muchas recomendaciones pertenecen a un testimonio) - Cascade Delete

---

## MÓDULO 3: AUTENTICACIÓN Y SEGURIDAD

### 3.1 User
**Tabla**: `Users`
- **Id** (PK, int, Identity)
- **Username** (nvarchar(200), Required, Unique)
- **Email** (nvarchar(200), Required)
- **IsActive** (bit, Default: true)
- **CreatedAt** (datetime2)
- **LastLoginAt** (datetime2, nullable)
- **FailedLoginAttempts** (int, Default: 0)
- **LockedUntil** (datetime2, nullable)
- **RefreshTokenHash** (nvarchar(500), nullable)
- **RefreshTokenExpiry** (datetime2, nullable)

**Índices**:
- Índice único: Username

**Relaciones**:
- 1..* → UserRole (Un usuario tiene muchos roles) - Cascade Delete
- 1..* → LoginAuditLog (Un usuario tiene muchos logs de auditoría) - SetNull Delete

---

### 3.2 Role
**Tabla**: `Roles`
- **Id** (PK, int, Identity)
- **Name** (nvarchar(100), Required, Unique)
- **Description** (nvarchar(500))

**Índices**:
- Índice único: Name

**Relaciones**:
- 1..* → UserRole (Un rol tiene muchos usuarios) - Restrict Delete
- 1..* → RolePermission (Un rol tiene muchos permisos) - Cascade Delete

---

### 3.3 Permission
**Tabla**: `Permissions`
- **Id** (PK, int, Identity)
- **Name** (nvarchar(100), Required, Unique)
- **Description** (nvarchar(500))

**Índices**:
- Índice único: Name

**Relaciones**:
- 1..* → RolePermission (Un permiso tiene muchos roles) - Restrict Delete

---

### 3.4 UserRole (Tabla de Unión)
**Tabla**: `UserRoles`
- **Id** (PK, int, Identity)
- **UserId** (FK, int, Required) → User.Id
- **RoleId** (FK, int, Required) → Role.Id

**Índices**:
- Índice único compuesto: (UserId, RoleId)

**Relaciones**:
- *..1 ← User (Muchas relaciones pertenecen a un usuario) - Cascade Delete
- *..1 ← Role (Muchas relaciones pertenecen a un rol) - Restrict Delete

---

### 3.5 RolePermission (Tabla de Unión)
**Tabla**: `RolePermissions`
- **Id** (PK, int, Identity)
- **RoleId** (FK, int, Required) → Role.Id
- **PermissionId** (FK, int, Required) → Permission.Id

**Índices**:
- Índice único compuesto: (RoleId, PermissionId)

**Relaciones**:
- *..1 ← Role (Muchas relaciones pertenecen a un rol) - Cascade Delete
- *..1 ← Permission (Muchas relaciones pertenecen a un permiso) - Restrict Delete

---

### 3.6 LoginAuditLog
**Tabla**: `LoginAuditLogs`
- **Id** (PK, int, Identity)
- **UserId** (FK, int, nullable) → User.Id
- **Username** (nvarchar(200), Required)
- **IpAddress** (nvarchar(50), Required)
- **UserAgent** (nvarchar(500))
- **Success** (bit)
- **FailureReason** (nvarchar(500))
- **Timestamp** (datetime2, Required)

**Índices**:
- Índice: Timestamp
- Índice compuesto: (Username, Timestamp)

**Relaciones**:
- *..1 ← User (Muchos logs pertenecen a un usuario) - SetNull Delete

---

## MÓDULO 4: PROGRAMAS ACADÉMICOS

### 4.1 Faculty
**Tabla**: `Faculties`
- **Id** (PK, int, Identity)
- **Name** (nvarchar(150), Required)

**Relaciones**:
- 1..* → AcademicProgram (Una facultad tiene muchos programas académicos) - Restrict Delete
- 1..* → ProgramaRequerido (Una facultad tiene muchos programas requeridos) - Restrict Delete

---

### 4.2 AcademicProgram
**Tabla**: `AcademicPrograms`
- **Id** (PK, int, Identity)
- **Name** (nvarchar(150), Required)
- **FacultyId** (FK, int, Required) → Faculty.Id
- **SniesCode** (nvarchar(20), Required)
- **FeaturedProgram** (bit)
- **IsHighQualityAccredited** (bit)
- **IsRequestableViaGedoprac** (bit, Default: false)
- **Description** (nvarchar(max), Required)
- **Mission** (nvarchar(max), Required)
- **ProfessionalProfile** (nvarchar(max), Required)

**Relaciones**:
- *..1 ← Faculty (Muchos programas pertenecen a una facultad) - Restrict Delete
- 1..1 → QualifiedRegistry (Un programa tiene un registro calificado) - Cascade Delete
- 1..1 → ContactInfo (Un programa tiene una información de contacto) - Cascade Delete
- 1..* → Accreditation (Un programa tiene muchas acreditaciones) - Cascade Delete
- 1..* → OccupationalArea (Un programa tiene muchas áreas ocupacionales) - Cascade Delete
- 1..* → LearningOutcome (Un programa tiene muchos resultados de aprendizaje) - Cascade Delete

---

### 4.3 QualifiedRegistry
**Tabla**: `QualifiedRegistries`
- **Id** (PK, int, Identity)
- **AcademicProgramId** (FK, int, Required, Unique) → AcademicProgram.Id
- **RegistryNumber** (nvarchar(100))
- **Resolution** (nvarchar(200))
- **Year** (nvarchar(10))

**Relaciones**:
- 1..1 ← AcademicProgram (Un registro calificado pertenece a un programa) - Cascade Delete

---

### 4.4 ContactInfo
**Tabla**: `ContactInfos`
- **Id** (PK, int, Identity)
- **AcademicProgramId** (FK, int, Required, Unique) → AcademicProgram.Id
- **Email** (nvarchar(200))
- **Phone** (nvarchar(50))
- **Address** (nvarchar(500))

**Relaciones**:
- 1..1 ← AcademicProgram (Una información de contacto pertenece a un programa) - Cascade Delete

---

### 4.5 Accreditation
**Tabla**: `Accreditations`
- **Id** (PK, int, Identity)
- **AcademicProgramId** (FK, int, Required) → AcademicProgram.Id
- **Type** (nvarchar(150), Required)
- **Entity** (nvarchar(150), Required)
- **Resolution** (nvarchar(100))
- **Year** (nvarchar(10))
- **Validity** (nvarchar(20))

**Relaciones**:
- *..1 ← AcademicProgram (Muchas acreditaciones pertenecen a un programa) - Cascade Delete

---

### 4.6 OccupationalArea
**Tabla**: `OccupationalAreas`
- **Id** (PK, int, Identity)
- **AcademicProgramId** (FK, int, Required) → AcademicProgram.Id
- **Description** (nvarchar(max))

**Relaciones**:
- *..1 ← AcademicProgram (Muchas áreas ocupacionales pertenecen a un programa) - Cascade Delete

---

### 4.7 LearningOutcome
**Tabla**: `LearningOutcomes`
- **Id** (PK, int, Identity)
- **AcademicProgramId** (FK, int, Required) → AcademicProgram.Id
- **Description** (nvarchar(max))

**Relaciones**:
- *..1 ← AcademicProgram (Muchos resultados de aprendizaje pertenecen a un programa) - Cascade Delete

---

## MÓDULO 5: EMPRESAS DESTACADAS

### 5.1 AllyCompany
**Tabla**: `AllyCompanies`
- **Id** (PK, int, Identity)
- **Name** (nvarchar(200), Required, Unique)
- **LogoUrl** (nvarchar(500))
- **WebsiteUrl** (nvarchar(500))
- **Description** (nvarchar(500))

**Índices**:
- Índice único: Name

**Relaciones**:
- 1..* → FeaturedPeriodTopCompany (Una empresa aliada puede ser top en muchos períodos) - Restrict Delete
- 1..* → FeaturedPeriodCompany (Una empresa aliada puede estar en muchos períodos destacados) - Restrict Delete

---

### 5.2 FeaturedPeriod
**Tabla**: `FeaturedPeriods`
- **Id** (PK, int, Identity)
- **Name** (nvarchar(100), Required, Unique)
- **StartDate** (datetime2)
- **EndDate** (datetime2)

**Índices**:
- Índice único: Name

**Relaciones**:
- 1..1 → FeaturedPeriodTopCompany (Un período tiene una empresa top) - Cascade Delete
- 1..* → FeaturedPeriodCompany (Un período tiene muchas empresas destacadas) - Cascade Delete

---

### 5.3 FeaturedPeriodTopCompany
**Tabla**: `FeaturedPeriodTopCompanies`
- **Id** (PK, int, Identity)
- **FeaturedPeriodId** (FK, int, Required, Unique) → FeaturedPeriod.Id
- **AllyCompanyId** (FK, int, Required) → AllyCompany.Id

**Índices**:
- Índice único: FeaturedPeriodId

**Relaciones**:
- 1..1 ← FeaturedPeriod (Una empresa top pertenece a un período) - Cascade Delete
- *..1 ← AllyCompany (Una empresa top es una empresa aliada) - Restrict Delete

---

### 5.4 FeaturedPeriodCompany (Tabla de Unión)
**Tabla**: `FeaturedPeriodCompanies`
- **Id** (PK, int, Identity)
- **FeaturedPeriodId** (FK, int, Required) → FeaturedPeriod.Id
- **AllyCompanyId** (FK, int, Required) → AllyCompany.Id

**Índices**:
- Índice único compuesto: (FeaturedPeriodId, AllyCompanyId)

**Relaciones**:
- *..1 ← FeaturedPeriod (Muchas relaciones pertenecen a un período) - Cascade Delete
- *..1 ← AllyCompany (Muchas relaciones pertenecen a una empresa aliada) - Restrict Delete

---

## MÓDULO 6: CALENDARIO

### 6.1 CalendarEvent
**Tabla**: `CalendarEvents`
- **Id** (PK, int, Identity)
- **Title** (nvarchar(200), Required)
- **Description** (nvarchar(max))
- **StartDate** (datetime2, Required)
- **EndDate** (datetime2)
- **Type** (int, Required) - Enum: CalendarType
- **Location** (nvarchar(200))

**Índices**:
- Índice: Type

**Relaciones**: Ninguna

---

### 6.2 AcademicDate
**Tabla**: `AcademicDates`
- **Id** (PK, int, Identity)
- **Title** (nvarchar(200), Required)
- **Description** (nvarchar(max))
- **Date** (datetime2, Required)
- **Type** (int, Required) - Enum: CalendarType

**Índices**:
- Índice: Type

**Relaciones**: Ninguna

---

## MÓDULO 7: RECURSOS EDUCATIVOS

### 7.1 StepResource
**Tabla**: `StepResources`
- **Id** (PK, int, Identity)
- **Title** (nvarchar(150), Required)
- **FileUrl** (nvarchar(500), Required)
- **IconName** (nvarchar(100))
- **ResourceType** (int, Required) - Enum: StepResourceType
- **StepNumber** (int, Required)

**Índices**:
- Índice compuesto: (ResourceType, StepNumber)

**Relaciones**:
- 1..1 → StepResourceDetail (Un recurso tiene un detalle) - Cascade Delete

---

### 7.2 StepResourceDetail
**Tabla**: `StepResourceDetails`
- **Id** (PK, int, Identity)
- **StepResourceId** (FK, int, Required, Unique) → StepResource.Id
- **Subtitle** (nvarchar(200))
- **Description** (nvarchar(2000))
- **Tips** (nvarchar(1000))
- **Color** (nvarchar(50))
- **Actions** (nvarchar(1000))

**Relaciones**:
- 1..1 ← StepResource (Un detalle pertenece a un recurso) - Cascade Delete

---

### 7.3 HeroImage
**Tabla**: `HeroImages`
- **Id** (PK, int, Identity)
- **ImageUrl** (nvarchar(500), Required)
- **Title** (nvarchar(200))
- **Type** (int, Required) - Enum: HeroImageType
- **Order** (int, Required)

**Índices**:
- Índice: Type
- Índice compuesto: (Type, Order)

**Relaciones**: Ninguna

---

### 7.4 TutorGuideResource
**Tabla**: `TutorGuideResources`
- **Id** (PK, int, Identity)
- **Title** (nvarchar(200), Required)
- **IconName** (nvarchar(50))
- **FilePath** (nvarchar(500))
- **VideoUrl** (nvarchar(500))
- **ResourceType** (int, Required) - Enum: ResourceType
- **ColumnNumber** (int, Required)

**Índices**:
- Índice compuesto: (ColumnNumber, ResourceType)

**Relaciones**: Ninguna

---

### 7.5 GedopracVideoResource
**Tabla**: `GedopracVideoResources`
- **Id** (PK, int, Identity)
- **Title** (nvarchar(200), Required)
- **Description** (nvarchar(500))
- **FileUrl** (nvarchar(500), Required)
- **ThumbnailUrl** (nvarchar(500))
- **Duration** (nvarchar(50))
- **CardType** (int, Required) - Enum: GedopracCardType

**Índices**:
- Índice: CardType

**Relaciones**: Ninguna

---

### 7.6 GedopracDocumentResource
**Tabla**: `GedopracDocumentResources`
- **Id** (PK, int, Identity)
- **Title** (nvarchar(200), Required)
- **Description** (nvarchar(500))
- **FileUrl** (nvarchar(500), Required)
- **CardType** (int, Required) - Enum: GedopracCardType
- **Category** (int, Required) - Enum: GedopracDocumentCategory

**Índices**:
- Índice compuesto: (CardType, Category)

**Relaciones**: Ninguna

---

### 7.7 PrePracticasVideoResource
**Tabla**: `PrePracticasVideoResources`
- **Id** (PK, int, Identity)
- **Title** (nvarchar(200), Required)
- **Description** (nvarchar(500))
- **VideoUrl** (nvarchar(500), Required)
- **ThumbnailUrl** (nvarchar(500))
- **Duration** (nvarchar(50))

**Relaciones**: Ninguna

---

### 7.8 PrePracticasDocumentResource
**Tabla**: `PrePracticasDocumentResources`
- **Id** (PK, int, Identity)
- **Title** (nvarchar(200), Required)
- **Description** (nvarchar(500))
- **FileUrl** (nvarchar(500), Required)
- **ResourceType** (int, Required) - Enum: PrePracticasDocumentResourceType

**Índices**:
- Índice: ResourceType

**Relaciones**: Ninguna

---

### 7.9 IntershipRegulation
**Tabla**: `IntershipRegulations`
- **Id** (PK, int, Identity)
- **Title** (nvarchar(200), Required)
- **IconName** (nvarchar(100), Required)
- **FilePath** (nvarchar(500), Required)
- **ColumnNumber** (int, Required)

**Índices**:
- Índice: ColumnNumber

**Relaciones**: Ninguna

---

## MÓDULO 8: MODALIDADES

### 8.1 Modality
**Tabla**: `Modalities`
- **Id** (PK, int, Identity)
- **Title** (nvarchar(200))
- **Duration** (nvarchar(100))
- **Description** (nvarchar(500))
- **Color** (nvarchar(50))
- **IconName** (nvarchar(100))
- **FullDescription** (nvarchar(5000))
- **FilePath** (nvarchar(500))
- **Type** (int, Required) - Enum: ModalityType

**Índices**:
- Índice: Type

**Relaciones**:
- 1..* → ModalityRequirement (Una modalidad tiene muchos requisitos) - Cascade Delete

---

### 8.2 ModalityRequirement
**Tabla**: `ModalityRequirements`
- **Id** (PK, int, Identity)
- **ModalityId** (FK, int, Required) → Modality.Id
- **Description** (nvarchar(max))

**Relaciones**:
- *..1 ← Modality (Muchos requisitos pertenecen a una modalidad) - Cascade Delete

---

## MÓDULO 9: INFORMACIÓN GENERAL

### 9.1 TeamMember
**Tabla**: `TeamMembers`
- **Id** (PK, int, Identity)
- **Name** (nvarchar(200), Required)
- **Role** (nvarchar(200), Required)
- **Description** (nvarchar(1000))
- **ImageUrl** (nvarchar(500))

**Relaciones**: Ninguna

---

### 9.2 Statistic
**Tabla**: `Statistics`
- **Id** (PK, int, Identity)
- **Type** (int, Required) - Enum: StatisticType
- **Key** (nvarchar(100), Required)
- **Value** (nvarchar(max))
- **Label** (nvarchar(200))

**Índices**:
- Índice único compuesto: (Type, Key)

**Relaciones**: Ninguna

---

## RESUMEN DE RELACIONES PRINCIPALES

### Relaciones One-to-Many (1..*):
1. Company → Convocatoria
2. Convocatoria → ConvocatoriaRequirement
3. Convocatoria → ConvocatoriaActividad
4. Convocatoria → ConvocatoriaRequisitoVacante
5. Convocatoria → ConvocatoriaPasoPostulacion
6. Convocatoria → ResumeSubmission
7. Faculty → AcademicProgram
8. Faculty → ProgramaRequerido
9. AcademicProgram → Accreditation
10. AcademicProgram → OccupationalArea
11. AcademicProgram → LearningOutcome
12. Student → StudentTestimony
13. TestimonyCompany → StudentTestimony
14. ProgramaRequerido → StudentTestimony
15. StudentTestimony → StudentTestimonyVideo
16. StudentTestimony → StudentTestimonyGalleryImage
17. StudentTestimony → StudentTestimonyAchievement
18. StudentTestimony → StudentTestimonyRecommendation
19. User → UserRole
20. User → LoginAuditLog
21. Role → UserRole
22. Role → RolePermission
23. Permission → RolePermission
24. FeaturedPeriod → FeaturedPeriodCompany
25. AllyCompany → FeaturedPeriodTopCompany
26. AllyCompany → FeaturedPeriodCompany
27. Modality → ModalityRequirement
28. StepResource → StepResourceDetail

### Relaciones One-to-One (1..1):
1. AcademicProgram → QualifiedRegistry
2. AcademicProgram → ContactInfo
3. FeaturedPeriod → FeaturedPeriodTopCompany
4. StepResource → StepResourceDetail

### Relaciones Many-to-Many (Tablas de Unión):
1. Convocatoria ↔ ProgramaRequerido (ConvocatoriaProgramaRequerido)
2. User ↔ Role (UserRole)
3. Role ↔ Permission (RolePermission)
4. FeaturedPeriod ↔ AllyCompany (FeaturedPeriodCompany)

---

## NOTAS TÉCNICAS

### Comportamientos de Eliminación:
- **Cascade**: Al eliminar la entidad padre, se eliminan automáticamente las entidades hijas
- **Restrict**: No se puede eliminar la entidad padre si tiene entidades hijas relacionadas
- **SetNull**: Al eliminar la entidad padre, la FK en la entidad hija se establece en NULL

### Índices:
- Índices únicos para campos que no pueden duplicarse (Username, Name, etc.)
- Índices compuestos para optimizar consultas frecuentes (Status + EndDate, Type + Key, etc.)
- Índices simples para campos de búsqueda frecuente (Type, Timestamp, etc.)

### Enums (Stored as int):
- CalendarType
- StatisticType
- StepResourceType
- HeroImageType
- ResourceType
- GedopracCardType
- GedopracDocumentCategory
- PrePracticasDocumentResourceType
- ModalityType

---

## TÍTULO DEL DIAGRAMA:
**"Modelo de Persistencia de Datos - DIPPRO Website"**

## FUENTE:
**"Elaborado por: [Nelson Martinez] | Fecha: [05/12/2025] | Versión: 1.0"**
