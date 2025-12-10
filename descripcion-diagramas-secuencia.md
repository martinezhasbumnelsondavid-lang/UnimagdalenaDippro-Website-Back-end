# Descripción de Diagramas de Secuencia
## Sistema Backend DIPPRO Website

---

## INTRODUCCIÓN

Los diagramas de secuencia presentados muestran los flujos principales de interacción entre los componentes del sistema DIPPRO Website. Estos diagramas utilizan la notación UML estándar y evidencian cómo los diferentes actores y componentes del sistema colaboran para cumplir con los casos de uso principales.

Los diagramas están organizados por flujos funcionales críticos del sistema:

1. **Autenticación de Usuario (Login)**: Proceso completo de autenticación con validación externa
2. **Consulta de Convocatorias**: Obtención de listado de convocatorias disponibles
3. **Creación de Convocatoria**: Proceso de creación de una nueva convocatoria por SuperAdmin
4. **Subida de CV**: Proceso de envío de curriculum vitae por estudiantes

---

## DIAGRAMA 1: AUTENTICACIÓN DE USUARIO (LOGIN)

### Descripción General

Este diagrama muestra el flujo completo del proceso de autenticación, desde que el usuario ingresa sus credenciales hasta que recibe un token JWT de acceso.

### Actores y Componentes

- **Actor**: Usuario (estudiante, administrador, etc.)
- **Frontend React**: Interfaz de usuario
- **CORS Policy**: Política de origen cruzado
- **SecurityHeadersMiddleware**: Middleware de seguridad
- **AuditLoggingMiddleware**: Middleware de auditoría
- **AuthController**: Controlador de autenticación
- **AuthService**: Servicio de lógica de negocio de autenticación
- **UnimagdalenaAuthService**: Servicio de integración con API externa
- **API Unimagdalena**: Servicio externo de validación
- **JwtTokenService**: Servicio de generación de tokens JWT
- **SliderDbContext**: Contexto de base de datos
- **SQL Server**: Base de datos

### Flujo Principal

1. **Recepción de Credenciales**: El usuario ingresa username y password en el frontend
2. **Validación Inicial**: El controlador valida el modelo y aplica rate limiting
3. **Pipeline de Middleware**: La petición pasa por CORS, SecurityHeaders y AuditLogging
4. **Validación Externa**: El servicio de autenticación valida credenciales con API Unimagdalena
5. **Generación de Tokens**: Si las credenciales son válidas, se generan tokens JWT
6. **Persistencia**: Se guarda el refresh token en la base de datos
7. **Auditoría**: Se registra el intento de login (exitoso o fallido)
8. **Respuesta**: Se retorna el token de acceso y refresh token al frontend

### Casos Alternativos

- **Credenciales inválidas**: Se incrementa el contador de intentos fallidos y se registra en auditoría
- **Rate limiting excedido**: Se retorna error 429 TooManyRequests
- **Usuario no existe**: Se crea un nuevo usuario y se asigna rol SuperAdmin por defecto
- **Usuario bloqueado**: Se verifica si el usuario está bloqueado por intentos fallidos

### Características Destacadas

- **Rate Limiting**: Protección contra ataques de fuerza bruta
- **Auditoría Completa**: Registro de todos los intentos de login con IP, UserAgent y timestamp
- **Integración Externa**: Validación de credenciales con sistema externo de Unimagdalena
- **Gestión de Tokens**: Generación de access token y refresh token con diferentes tiempos de expiración
- **Seguridad**: Hash de refresh token con BCrypt antes de almacenar

---

## DIAGRAMA 2: CONSULTA DE CONVOCATORIAS

### Descripción General

Este diagrama muestra el flujo de consulta de convocatorias disponibles en el sistema, desde la petición del usuario hasta la visualización de los resultados.

### Actores y Componentes

Actor: Usuario (público o autenticado)
Frontend React: Interfaz de usuario
CORS Policy: Política de origen cruzado
SecurityHeadersMiddleware: Middleware de seguridad
AuditLoggingMiddleware: Middleware de auditoría
ConvocatoriasController: Controlador de convocatorias
ConvocatoriaService: Servicio de lógica de negocio
AutoMapper: Servicio de mapeo de objetos
SliderDbContext: Contexto de base de datos
SQL Server: Base de datos

### Flujo Principal

1. Petición: El usuario navega a la página de convocatorias
2. Pipeline de Middleware: La petición pasa por seguridad y auditoría
3. Consulta a Base de Datos: El servicio consulta convocatorias activas
4. Transformación: Los resultados se transforman de Entities a DTOs
5. Serialización: Los DTOs se serializan a JSON
6. Respuesta: Se retorna la lista de convocatorias al frontend
7. Visualización: El frontend renderiza la lista de convocatorias

### Características Destacadas

Consulta Optimizada: Uso de índices en Status y EndDate para mejorar rendimiento
Transformación de Datos: Separación entre Entities (modelo de dominio) y DTOs (modelo de transferencia)
Auditoría: Registro de accesos para análisis de uso
Headers de Seguridad: Protección contra ataques comunes

---

## DIAGRAMA 3: CREACIÓN DE CONVOCATORIA (SUPERADMIN)

### Descripción General

Este diagrama muestra el proceso completo de creación de una nueva convocatoria por un usuario con rol SuperAdmin, incluyendo validaciones de seguridad y autorización.

### Actores y Componentes

Actor: SuperAdmin
Frontend React: Interfaz de usuario
CORS Policy: Política de origen cruzado
SecurityHeadersMiddleware: Middleware de seguridad
AuditLoggingMiddleware: Middleware de auditoría
JWT Authentication: Middleware de autenticación JWT
Authorization: Middleware de autorización
ConvocatoriasController: Controlador de convocatorias
ConvocatoriaService: Servicio de lógica de negocio
AutoMapper: Servicio de mapeo de objetos
SliderDbContext: Contexto de base de datos
SQL Server: Base de datos

### Flujo Principal

1. Preparación: El SuperAdmin completa el formulario de convocatoria
2. Envío: El frontend envía los datos con token JWT en el header
3. Validación de Token: El middleware JWT valida el token y extrae claims
4. Autorización: Se verifica que el usuario tenga rol SuperAdmin
5. Validación de Modelo: Se valida que los datos cumplan con las restricciones
6. Validación de Negocio: Se validan reglas de negocio (fechas, empresa, etc.)
7. Transformación: El DTO se transforma a Entity
8. Persistencia: Se guarda la convocatoria en la base de datos dentro de una transacción
9. Respuesta: Se retorna la convocatoria creada con su ID

### Casos Alternativos

Token inválido o expirado: Se retorna error 401 Unauthorized
Usuario sin rol SuperAdmin: Se retorna error 403 Forbidden
Validación de modelo falla: Se retorna error 400 BadRequest con detalles
Validación de negocio falla: Se retorna error 400 BadRequest con mensaje específico

### Características Destacadas

Seguridad Multi-Capa: Validación de token, autorización por roles, y validación de datos
Transaccionalidad: Operación atómica garantizada por transacciones de base de datos
Validación de Negocio: Reglas de negocio validadas antes de persistir
Auditoría: Registro de todas las operaciones de creación

---

## DIAGRAMA 4: SUBIDA DE CV (RESUME SUBMISSION)

### Descripción General

Este diagrama muestra el proceso de envío de curriculum vitae por un estudiante para una convocatoria específica, incluyendo validación de archivos y almacenamiento.

### Actores y Componentes

Actor: Estudiante
Frontend React: Interfaz de usuario
CORS Policy: Política de origen cruzado
SecurityHeadersMiddleware: Middleware de seguridad
AuditLoggingMiddleware: Middleware de auditoría
JWT Authentication: Middleware de autenticación JWT
ResumeSubmissionsController: Controlador de envíos de CV
ResumeSubmissionService: Servicio de lógica de negocio
FileSystem: Sistema de archivos local
SliderDbContext: Contexto de base de datos
SQL Server: Base de datos

### Flujo Principal

1. Selección: El estudiante selecciona archivo PDF y convocatoria
2. Validación Frontend: Validación inicial de tipo y tamaño de archivo
3. Envío: El frontend envía archivo mediante multipart/form-data con token JWT
4. Autenticación: Validación del token JWT
5. Validación de Archivo: Validación de tipo (PDF) y tamaño (máx 5MB)
6. Generación de Nombre: Generación de nombre único para el archivo (Guid)
7. Almacenamiento: Escritura del archivo en el sistema de archivos
8. Persistencia: Guardado de metadata en base de datos
9. Respuesta: Confirmación de envío exitoso

### Casos Alternativos

Archivo inválido: Se retorna error 400 BadRequest si no es PDF o excede tamaño
Error de escritura: Manejo de errores de sistema de archivos

### Características Destacadas

Validación de Archivos**: Validación estricta de tipo y tamaño antes de almacenar
Nombres Únicos**: Uso de GUID para evitar conflictos de nombres
Almacenamiento Separado**: Archivos en sistema de archivos, metadata en base de datos

---

## PATRONES Y CARACTERÍSTICAS COMUNES

### Pipeline de Middleware

Todos los flujos pasan por un pipeline de middleware en el siguiente orden:

1. **CORS Policy**: Valida origen de la petición
2. **SecurityHeadersMiddleware**: Agrega headers de seguridad HTTP
3. **AuditLoggingMiddleware**: Registra eventos de acceso
4. **JWT Authentication** (si aplica): Valida tokens JWT
5. **Authorization** (si aplica): Valida roles y permisos

### Manejo de Errores

- **Validación de Modelo**: Errores 400 BadRequest con detalles
- **Autenticación**: Errores 401 Unauthorized
- **Autorización**: Errores 403 Forbidden
- **Errores de Servidor**: Errores 500 Internal Server Error con logging

### Transformación de Datos

- **DTOs ↔ Entities**: Uso de AutoMapper para transformación bidireccional
- **Separación de Capas**: Entities para dominio, DTOs para transferencia
- **Serialización**: JSON como formato de intercambio

### Persistencia

- **Transacciones**: Operaciones críticas dentro de transacciones
- **Connection Pooling**: Uso eficiente de conexiones a base de datos
- **Índices**: Consultas optimizadas mediante índices estratégicos

---

## NOTACIÓN UML UTILIZADA

Los diagramas utilizan la notación UML estándar:

- **Actores**: Representados como figuras humanas
- **Participantes**: Representados como cajas rectangulares
- **Líneas de Vida**: Líneas verticales que representan el tiempo
- **Mensajes**: Flechas que representan llamadas entre componentes
- **Activación**: Rectángulos en líneas de vida durante ejecución
- **Alternativas**: Bloques `alt` para casos alternativos
- **Notas**: Anotaciones para clarificar comportamientos

---

## CONCLUSIÓN

Los diagramas de secuencia presentados evidencian:

1. **Arquitectura en Capas**: Separación clara entre presentación, aplicación, negocio y datos
2. **Seguridad Multi-Capa**: Múltiples niveles de validación y autorización
3. **Trazabilidad**: Auditoría completa de operaciones
4. **Robustez**: Manejo adecuado de casos alternativos y errores
5. **Eficiencia**: Optimizaciones en consultas y uso de recursos

Estos diagramas sirven como documentación técnica del sistema y facilitan la comprensión de los flujos de interacción para desarrolladores, arquitectos y stakeholders.

---

## REFERENCIAS

- UML 2.5 Specification
- PlantUML Documentation
- ASP.NET Core Middleware Documentation
- Entity Framework Core Documentation
