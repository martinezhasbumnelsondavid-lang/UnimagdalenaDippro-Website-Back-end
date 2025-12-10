# Descripción del Diagrama de Despliegue
## Sistema Backend DIPPRO Website

---

## INTRODUCCIÓN

El diagrama de despliegue presenta la distribución física de los componentes del sistema DIPPRO Website en la infraestructura tecnológica disponible. Este diagrama muestra cómo los diferentes artefactos de software se despliegan en los nodos de hardware y software, así como las conexiones y protocolos de comunicación entre ellos.

El diagrama utiliza la notación UML estándar para diagramas de despliegue y evidencia la arquitectura de infraestructura que soporta el sistema en producción.

---

## NODOS DE INFRAESTRUCTURA

### 1. Nodo: Cliente

**Descripción**: Representa los dispositivos y navegadores de los usuarios finales.

**Componentes Desplegados**:
- **Navegador Web**: Aplicación cliente que ejecuta el frontend

**Características**:
- Navegadores soportados: Chrome, Firefox, Edge, Safari
- Acceso mediante HTTPS
- Ejecuta JavaScript del frontend React

**Conexiones**:
- Se conecta a Internet mediante HTTPS
- Accede al frontend desplegado en Vercel

---

### 2. Nodo: Vercel Cloud Platform

**Descripción**: Plataforma de hosting y CDN para el frontend React.

**Tecnología**: Vercel (Plataforma de despliegue)

**Componentes Desplegados**:

#### Aplicación React
- **Tecnología**: React.js
- **Build Tool**: Next.js / Vite
- **Despliegue**: Automático desde repositorio Git
- **Dominios**:
  - Producción: `https://dippro-website-*.vercel.app`
  - Desarrollo: `http://localhost:3000`

**Características**:
- CDN global para distribución de contenido
- Auto-scaling según demanda
- HTTPS forzado
- Build automático en cada commit
- Optimización automática de assets

#### Static Assets
- Archivos CSS compilados
- JavaScript bundles optimizados
- Imágenes y recursos estáticos
- Fuentes y iconos

**Conexiones**:
- Recibe peticiones HTTPS de clientes
- Realiza peticiones HTTPS al backend
- Distribuye contenido mediante CDN

---

### 3. Nodo: Servidor Web ASP.NET Core

**Descripción**: Servidor que aloja y ejecuta la aplicación backend.

**Tecnología**: 
- **Runtime**: .NET 9.0
- **Web Server**: Kestrel
- **Sistema Operativo**: Windows Server / Linux (según configuración)

**Componentes Desplegados**:

#### ASP.NET Core Runtime
- **Versión**: .NET 9.0
- **Runtime**: ASP.NET Core
- **Web Server**: Kestrel (servidor web integrado)
- **Características**:
  - Alto rendimiento
  - Asíncrono y escalable
  - Soporte para HTTP/2

#### Aplicación Backend
**Estructura de Componentes**:

**Controllers**:
- 25+ controladores API REST
- Endpoints organizados por módulos funcionales
- Manejo de peticiones HTTP/HTTPS

**Services**:
- 30+ servicios de lógica de negocio
- Implementación de interfaces
- Coordinación de operaciones

**Middleware**:
- SecurityHeadersMiddleware
- AuditLoggingMiddleware
- CORS Policy
- JWT Authentication

**AutoMapper**:
- Transformación Entities ↔ DTOs
- Configuración mediante Profiles

**Configuración**:
- HTTPS Redirection habilitado
- CORS Policy configurado para Vercel
- Security Headers aplicados
- Environment: Production

#### Entity Framework Core
- **Versión**: Entity Framework Core 8.0
- **ORM**: Mapeo objeto-relacional
- **Connection Pooling**: 128 conexiones simultáneas
- **Migrations**: Sistema de migraciones automáticas
- **Características**:
  - LINQ to SQL
  - Transacciones implícitas
  - Lazy Loading (cuando aplica)

#### Sistema de Archivos
**Ubicación**: `wwwroot/uploads/`

**Estructura de Carpetas**:
- `resume-submissions/`: CVs subidos por estudiantes (PDF)
- `studentTestimonies/`: Fotos de perfil de estudiantes
- `studentTestimoniesGallery/`: Imágenes de galería
- `slider/`: Imágenes del slider principal
- `team/`: Fotos de miembros del equipo
- `ally-companies/`: Logos de empresas aliadas
- `featured/`: Imágenes de empresas destacadas
- `GEDOPRACForCompaniesDocumentResources/`: Documentos GEDOPRAC
- `intership-regulations/`: Reglamentos de prácticas (PDF)
- `modalities/`: Documentos de modalidades
- `prePracticasSupport/`: Material de apoyo pre-prácticas
- `tutor-guide/`: Recursos de guía para tutores

**Tipos de Archivos**:
- Imágenes: PNG, JPG, JPEG, WEBP
- Documentos: PDF, XLSX
- Videos: MP4

**Características**:
- Almacenamiento local en servidor
- Acceso mediante StaticFiles middleware
- Validación de tipos y tamaños
- Nombres únicos generados (GUID)

#### Application Logs
- Logs de eventos del sistema
- Errores y excepciones
- Warnings e información
- Auditoría de accesos

**Conexiones**:
- Recibe peticiones HTTPS del frontend
- Se conecta a SQL Server mediante TCP/IP (puerto 1433)
- Escribe archivos en sistema de archivos local
- Realiza peticiones HTTP a API externa
- Escribe logs en sistema de logging

---

### 4. Nodo: Servidor de Base de Datos

**Descripción**: Servidor dedicado para la base de datos SQL Server.

**Tecnología**: Microsoft SQL Server

**Componentes Desplegados**:

#### SQL Server Database
**Base de Datos**: SliderDB

**Características**:
- **Versión**: SQL Server 2019 o superior
- **Puerto**: 1433 (TCP/IP)
- **Autenticación**: SQL Server Authentication
- **Connection Pooling**: 128 conexiones simultáneas
- **Transaccionalidad**: ACID garantizada
- **Integridad Referencial**: Restricciones activas
- **Índices**: ~25 índices optimizados

**Esquema**:
- ~50 tablas organizadas en 9 módulos funcionales
- Relaciones bien definidas
- Constraints de integridad
- Triggers (si aplica)

**Operaciones Principales**:
- SELECT: Consultas de lectura
- INSERT: Creación de registros
- UPDATE: Actualización de registros
- DELETE: Eliminación de registros
- Transacciones: Operaciones atómicas

#### Backup System
- **Tipo**: Sistema de respaldo automático
- **Frecuencia**: Configurada (diaria recomendada)
- **Retención**: Según política de la organización
- **Ubicación**: Almacenamiento secundario

**Conexiones**:
- Recibe conexiones del backend mediante TCP/IP
- Connection Pool gestionado por Entity Framework
- Ejecuta comandos SQL generados por EF Core
- Retorna resultados de consultas

---

### 5. Nodo: Infraestructura Unimagdalena

**Descripción**: Infraestructura externa de la Universidad del Magdalena.

**Componentes Desplegados**:

#### API Unimagdalena
**Tipo**: API REST Externa

**Endpoint**: `https://api-servicios.unimagdalena.edu.co/api/auth/login/directorio-activo`

**Funcionalidad**:
- Validación de credenciales de usuarios
- Integración con Directorio Activo
- Autenticación de estudiantes y profesores

**Configuración en Backend**:
- **Timeout**: 10 segundos
- **Retry Attempts**: 3 intentos
- **Protocol**: HTTPS
- **Método**: POST

**Conexiones**:
- Recibe peticiones HTTPS del backend
- Retorna respuestas de validación (éxito/fallo)

---

### 6. Nodo: Internet

**Descripción**: Red de comunicación que conecta todos los nodos.

**Protocolos Utilizados**:
- **HTTPS (443)**: Comunicación segura entre frontend y backend
- **HTTP (80)**: Redirección a HTTPS
- **TCP/IP (1433)**: Conexión a SQL Server
- **Red Interna**: Para comunicación dentro de la infraestructura universitaria

**Características**:
- Encriptación TLS/SSL para HTTPS
- Firewall y seguridad de red
- Balanceo de carga (si aplica)

---

## FLUJOS DE COMUNICACIÓN

### Flujo 1: Cliente → Frontend
1. Usuario accede mediante navegador
2. Navegador realiza petición HTTPS a Vercel
3. CDN de Vercel distribuye aplicación React
4. Navegador carga y ejecuta JavaScript
5. React renderiza interfaz de usuario

### Flujo 2: Frontend → Backend
1. React realiza petición API (fetch/axios)
2. Petición HTTPS sale de Vercel
3. Petición llega al servidor backend
4. Kestrel recibe y procesa petición
5. Pipeline de middleware procesa petición
6. Controller maneja endpoint
7. Service ejecuta lógica de negocio
8. Respuesta JSON retorna al frontend

### Flujo 3: Backend → Base de Datos
1. Service invoca método de DbContext
2. Entity Framework construye consulta LINQ
3. EF traduce LINQ a SQL
4. Conexión del pool se asigna
5. Comando SQL se envía a SQL Server
6. SQL Server ejecuta consulta
7. Resultados se retornan a EF
8. EF mapea resultados a Entities
9. Entities se transforman a DTOs
10. DTOs se retornan al Controller

### Flujo 4: Backend → API Externa
1. AuthService invoca UnimagdalenaAuthService
2. HTTP Client realiza petición POST
3. Petición HTTPS sale del servidor
4. Petición llega a API Unimagdalena
5. API valida credenciales
6. Respuesta retorna al backend
7. Backend procesa resultado

### Flujo 5: Backend → Sistema de Archivos
1. Service recibe archivo (IFormFile)
2. Service valida tipo y tamaño
3. Service genera nombre único (GUID)
4. Service escribe archivo en `wwwroot/uploads/`
5. Service guarda metadata en base de datos
6. Archivo queda disponible mediante StaticFiles

---

## PROTOCOLOS Y PUERTOS

### Protocolos de Comunicación

| Origen | Destino | Protocolo | Puerto | Descripción |
|--------|---------|-----------|--------|-------------|
| Cliente | Vercel | HTTPS | 443 | Acceso al frontend |
| Frontend | Backend | HTTPS | 443 | Peticiones API REST |
| Backend | SQL Server | TCP/IP | 1433 | Conexiones de base de datos |
| Backend | API Unimagdalena | HTTPS | 443 | Validación de credenciales |
| Backend | File System | File I/O | - | Escritura de archivos |

### Seguridad de Red

- **HTTPS**: Todas las comunicaciones externas usan HTTPS
- **TLS/SSL**: Encriptación de datos en tránsito
- **Firewall**: Protección de red perimetral
- **CORS**: Política de origen cruzado configurada
- **Security Headers**: Headers de seguridad HTTP aplicados

---

## CONFIGURACIONES DE DESPLIEGUE

### Frontend (Vercel)

**Configuración**:
- Build Command: `npm run build`
- Output Directory: `dist` o `build`
- Environment Variables: Configuradas en Vercel
- Domain: Configurado automáticamente
- HTTPS: Forzado automáticamente

**Características**:
- Auto-deployment desde Git
- CDN global
- Auto-scaling
- Analytics integrado

### Backend (ASP.NET Core)

**Configuración**:
- Runtime: .NET 9.0
- Environment: Production
- Kestrel: Configurado para HTTPS
- Connection String: Configurado en appsettings.Production.json
- CORS: Orígenes permitidos configurados

**Variables de Entorno**:
- `ASPNETCORE_ENVIRONMENT`: Production
- `ConnectionStrings__DefaultConnection`: Cadena de conexión a BD
- `JwtSettings__SecretKey`: Clave secreta JWT
- `UnimagdalenaAuth__ApiUrl`: URL de API externa

**Características**:
- Connection Pooling: 128 conexiones
- Logging: Configurado para producción
- Error Handling: Páginas de error personalizadas
- Static Files: Habilitado para wwwroot

### Base de Datos (SQL Server)

**Configuración**:
- Authentication: SQL Server Authentication
- Port: 1433 (TCP/IP)
- Connection Pooling: Gestionado por EF Core
- Backup: Automático configurado
- Indexes: Optimizados para consultas frecuentes

**Características**:
- Transacciones ACID
- Integridad referencial
- Índices estratégicos
- Backup automático

---

## ESCALABILIDAD Y RENDIMIENTO

### Frontend (Vercel)
- **CDN Global**: Distribución geográfica de contenido
- **Auto-scaling**: Escala automáticamente según tráfico
- **Caching**: Caché de assets estáticos
- **Optimización**: Minificación y compresión automática

### Backend (ASP.NET Core)
- **Connection Pooling**: 128 conexiones reutilizables
- **Async/Await**: Operaciones asíncronas para mejor rendimiento
- **Caching**: Caché de datos frecuentes (si implementado)
- **Load Balancing**: Posible balanceo de carga con múltiples instancias

### Base de Datos (SQL Server)
- **Índices**: Optimización de consultas
- **Connection Pooling**: Reutilización de conexiones
- **Query Optimization**: Optimizador de consultas SQL Server
- **Replication**: Posible replicación para lectura (futuro)

---

## SEGURIDAD

### Capas de Seguridad

1. **Red**:
   - Firewall perimetral
   - HTTPS forzado
   - Restricción de puertos

2. **Aplicación**:
   - Security Headers (X-Content-Type-Options, X-Frame-Options)
   - CORS Policy configurado
   - JWT Authentication
   - Rate Limiting

3. **Base de Datos**:
   - Autenticación SQL Server
   - Permisos granulares
   - Encriptación de conexión (si configurado)

4. **Archivos**:
   - Validación de tipos
   - Validación de tamaños
   - Nombres únicos (GUID)
   - Acceso controlado

---

## MONITOREO Y MANTENIMIENTO

### Logging
- **Application Logs**: Eventos de aplicación
- **Error Logs**: Errores y excepciones
- **Audit Logs**: Registro de accesos y operaciones
- **Performance Logs**: Métricas de rendimiento

### Backup
- **Base de Datos**: Backups automáticos diarios
- **Archivos**: Backup de sistema de archivos (recomendado)
- **Configuración**: Backup de archivos de configuración

### Monitoreo
- **Health Checks**: Endpoints de salud (si implementados)
- **Performance Monitoring**: Monitoreo de rendimiento
- **Error Tracking**: Seguimiento de errores

---

## CONSIDERACIONES DE INFRAESTRUCTURA

### Requisitos de Hardware (Estimados)

**Servidor Web Backend**:
- CPU: 2+ cores
- RAM: 4GB+ (recomendado 8GB)
- Disco: 50GB+ (para archivos y logs)
- Red: 100Mbps+

**Servidor de Base de Datos**:
- CPU: 4+ cores
- RAM: 8GB+ (recomendado 16GB)
- Disco: 100GB+ (SSD recomendado)
- Red: 1Gbps+

### Requisitos de Software

**Backend**:
- .NET 9.0 Runtime
- Windows Server 2019+ / Linux (Ubuntu 20.04+)
- IIS / Nginx (opcional, para reverse proxy)

**Base de Datos**:
- SQL Server 2019 o superior
- Windows Server / Linux (según versión)

---

## CONCLUSIÓN

El diagrama de despliegue evidencia:

1. **Arquitectura Distribuida**: Componentes distribuidos en diferentes nodos
2. **Separación de Responsabilidades**: Frontend, Backend y Base de Datos en nodos separados
3. **Escalabilidad**: Diseño que permite escalar componentes independientemente
4. **Seguridad**: Múltiples capas de seguridad implementadas
5. **Conectividad**: Protocolos seguros (HTTPS) para todas las comunicaciones externas
6. **Resiliencia**: Sistema de backup y recuperación

Esta infraestructura proporciona una base sólida, escalable y segura para el sistema DIPPRO Website, permitiendo el crecimiento futuro y el mantenimiento eficiente.

---

## REFERENCIAS

- UML 2.5 Specification - Deployment Diagrams
- PlantUML Documentation
- ASP.NET Core Hosting Documentation
- SQL Server Deployment Best Practices
- Vercel Platform Documentation
