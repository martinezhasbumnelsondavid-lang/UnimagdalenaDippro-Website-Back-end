# Herramientas y Tecnologías Utilizadas
## Sistema Backend DIPPRO Website

---

## Tabla 2. Herramientas Tecnológicas

| Herramienta Utilizada | Versión | Para qué la utilizó | Justificación |
|----------------------|---------|---------------------|---------------|
| **LENGUAJES Y PLATAFORMAS** ||||
| C# | 13.0 | Lenguaje de programación principal del backend | C# es un lenguaje moderno, tipado y orientado a objetos que ofrece excelente rendimiento, seguridad de tipos y amplio ecosistema de librerías. Es el lenguaje estándar para desarrollo en .NET y permite desarrollar aplicaciones robustas y mantenibles. |
| .NET 9.0 | 9.0 | Plataforma de desarrollo y runtime | .NET 9.0 es la versión más reciente del framework, ofreciendo mejoras significativas en rendimiento, nuevas características de lenguaje y optimizaciones. Proporciona un runtime multiplataforma, alto rendimiento y excelente soporte para desarrollo web moderno. |
| ASP.NET Core | 9.0 | Framework web para construcción de APIs REST | ASP.NET Core es el framework web moderno de Microsoft, diseñado específicamente para construir APIs REST de alto rendimiento. Ofrece características como middleware pipeline, dependency injection integrado, y soporte nativo para async/await, esenciales para aplicaciones escalables. |
| **BASES DE DATOS Y ORM** ||||
| Microsoft SQL Server | 2019+ | Sistema de gestión de bases de datos relacional | SQL Server es un SGBD robusto y confiable que ofrece transaccionalidad ACID, integridad referencial, índices optimizados y excelente rendimiento. Es ampliamente utilizado en entornos empresariales y ofrece herramientas avanzadas de administración y monitoreo. |
| Entity Framework Core | 9.0.10 | Object-Relational Mapping (ORM) | Entity Framework Core simplifica el acceso a datos mediante mapeo objeto-relacional, eliminando la necesidad de escribir SQL manual. Ofrece características como LINQ to SQL, migraciones automáticas, connection pooling y soporte para transacciones, reduciendo significativamente el código de acceso a datos. |
| Entity Framework Core Tools | 9.0.10 | Herramientas para migraciones de base de datos | Permite crear y gestionar migraciones de esquema de base de datos de forma automática, facilitando el control de versiones del esquema y la sincronización entre entornos de desarrollo y producción. |
| **AUTENTICACIÓN Y SEGURIDAD** ||||
| JWT Bearer Authentication | 9.0.0 | Autenticación basada en tokens JWT | JWT (JSON Web Tokens) permite autenticación stateless y escalable. Los tokens JWT son ideales para APIs REST ya que no requieren almacenamiento de sesión en el servidor, facilitando la escalabilidad horizontal y la integración con frontend en diferentes dominios. |
| System.IdentityModel.Tokens.Jwt | 8.2.1 | Generación y validación de tokens JWT | Librería especializada para crear, firmar y validar tokens JWT. Proporciona control completo sobre la generación de tokens, claims personalizados y validación de firma, esencial para un sistema de autenticación seguro. |
| BCrypt.Net-Next | 4.0.3 | Hashing de contraseñas y tokens | BCrypt es un algoritmo de hashing criptográfico diseñado específicamente para contraseñas. Ofrece protección contra ataques de fuerza bruta mediante coste computacional configurable, siendo el estándar de la industria para almacenamiento seguro de contraseñas y tokens. |
| AspNetCoreRateLimit | 5.0.0 | Rate limiting para protección contra ataques | Implementa límites de tasa de peticiones para prevenir ataques de fuerza bruta y abuso del sistema. Protege endpoints críticos como login y refresh token, limitando el número de intentos por IP en ventanas de tiempo específicas. |
| **MAPEO Y TRANSFORMACIÓN** ||||
| AutoMapper | 12.0.1 | Mapeo automático entre objetos | AutoMapper simplifica la transformación entre entidades de dominio (Models) y objetos de transferencia de datos (DTOs), reduciendo código repetitivo y mejorando la mantenibilidad. Permite configurar mapeos complejos mediante Profiles, separando la lógica de transformación del código de negocio. |
| AutoMapper.Extensions.Microsoft.DependencyInjection | 12.0.1 | Integración de AutoMapper con Dependency Injection | Facilita la integración de AutoMapper con el sistema de inyección de dependencias de ASP.NET Core, permitiendo registrar automáticamente todos los Profiles y hacer AutoMapper disponible en toda la aplicación mediante DI. |
| **COMUNICACIÓN Y PROTOCOLOS** ||||
| HTTP/HTTPS | - | Protocolo de comunicación web | HTTPS proporciona comunicación encriptada entre cliente y servidor, esencial para proteger datos sensibles como credenciales y tokens. HTTP/2 ofrece mejor rendimiento mediante multiplexación y compresión de headers. |
| REST API | - | Arquitectura de servicios web | REST es un estilo arquitectónico estándar para APIs web que utiliza métodos HTTP estándar (GET, POST, PUT, DELETE) y formatos de datos comunes (JSON). Facilita la integración con frontend y otros sistemas, y es ampliamente adoptado en la industria. |
| JSON | - | Formato de intercambio de datos | JSON es un formato de datos ligero y legible que es el estándar de facto para APIs REST. Es fácil de parsear tanto en servidor como en cliente, y es más eficiente que XML para aplicaciones web modernas. |
| **SERVIDOR WEB** ||||
| Kestrel | 9.0 | Servidor web integrado de ASP.NET Core | Kestrel es el servidor web de alto rendimiento integrado en ASP.NET Core, diseñado para ser rápido y eficiente. Soporta HTTP/2, es multiplataforma y puede funcionar como servidor standalone o detrás de un reverse proxy como IIS o Nginx. |
| **SISTEMA DE ARCHIVOS** ||||
| Sistema de Archivos Local | - | Almacenamiento de archivos subidos | El sistema de archivos local proporciona almacenamiento directo y eficiente de archivos (CVs, imágenes, documentos) sin necesidad de servicios externos. Es simple de implementar y mantener, adecuado para volúmenes moderados de archivos. |
| **LOGGING Y MONITOREO** ||||
| ILogger (ASP.NET Core) | 9.0 | Sistema de logging integrado | El sistema de logging integrado de ASP.NET Core proporciona logging estructurado con múltiples niveles (Information, Warning, Error) y proveedores configurables. Permite registrar eventos, errores y información de auditoría de forma centralizada. |
| **CONFIGURACIÓN Y GESTIÓN** ||||
| appsettings.json | - | Archivo de configuración de la aplicación | Permite separar configuración del código, facilitando el despliegue en diferentes entornos (desarrollo, producción) sin modificar código. Soporta configuración jerárquica y variables de entorno. |
| Dependency Injection | 9.0 | Sistema de inyección de dependencias | El sistema de DI integrado de ASP.NET Core facilita el desacoplamiento de componentes, mejora la testabilidad y permite gestionar el ciclo de vida de objetos (Scoped, Singleton, Transient). Es esencial para arquitecturas en capas y testing. |
| **DESARROLLO Y HERRAMIENTAS** ||||
| Visual Studio / Visual Studio Code | - | Entorno de desarrollo integrado (IDE) | IDEs modernos que ofrecen IntelliSense, debugging integrado, refactoring, y herramientas de desarrollo que aceleran el desarrollo y mejoran la productividad. |
| Git | - | Sistema de control de versiones | Git permite gestionar versiones del código, colaboración en equipo, y mantener historial de cambios. Es esencial para desarrollo colaborativo y despliegue continuo. |
| NuGet | - | Gestor de paquetes para .NET | NuGet es el gestor de paquetes estándar para .NET, permitiendo instalar y gestionar dependencias de terceros de forma sencilla y automatizada. |
| Entity Framework Migrations | 9.0.10 | Sistema de migraciones de base de datos | Permite versionar el esquema de base de datos mediante código, facilitando la sincronización entre entornos y el despliegue automatizado de cambios de esquema. |
| **FRONTEND (INTEGRACIÓN)** ||||
| React.js | - | Framework frontend (proyecto separado) | React es un framework moderno de JavaScript para construir interfaces de usuario interactivas. El frontend desarrollado en React consume la API REST del backend, proporcionando una experiencia de usuario rica y responsiva. |
| Vercel | - | Plataforma de hosting para frontend | Vercel proporciona hosting optimizado para aplicaciones React con CDN global, despliegue automático desde Git, y escalado automático. Facilita el despliegue y mantenimiento del frontend. |
| **SERVICIOS EXTERNOS** ||||
| API Unimagdalena | - | API REST externa para autenticación | API proporcionada por la Universidad del Magdalena para validar credenciales de usuarios contra el Directorio Activo. Permite integrar el sistema con la infraestructura existente de la universidad, reutilizando el sistema de autenticación institucional. |
| HTTP Client | 9.0 | Cliente HTTP para comunicación con APIs externas | El HttpClient integrado de .NET permite realizar peticiones HTTP a servicios externos de forma asíncrona y eficiente. Incluye características como timeouts configurables, reintentos y manejo de errores. |
| **MIDDLEWARE PERSONALIZADO** ||||
| SecurityHeadersMiddleware | Custom | Middleware para headers de seguridad HTTP | Middleware personalizado que agrega headers de seguridad (X-Content-Type-Options, X-Frame-Options, etc.) a todas las respuestas, protegiendo contra ataques comunes como XSS y clickjacking. Centraliza la política de seguridad. |
| AuditLoggingMiddleware | Custom | Middleware para auditoría de accesos | Middleware personalizado que registra todos los accesos al sistema, incluyendo IP, User-Agent, timestamp y endpoint. Proporciona trazabilidad completa de operaciones para seguridad y análisis. |
| **VALIDACIÓN Y SEGURIDAD** ||||
| ModelState Validation | 9.0 | Validación de modelos de datos | Sistema integrado de validación de ASP.NET Core que valida automáticamente los datos recibidos en peticiones basándose en Data Annotations. Proporciona validación del lado del servidor sin código adicional. |
| Data Annotations | 9.0 | Atributos para validación y metadata | Permite definir reglas de validación, restricciones de longitud y metadata directamente en los modelos mediante atributos como [Required], [MaxLength], [EmailAddress], etc. |
| **SERIALIZACIÓN** ||||
| System.Text.Json | 9.0 | Serializador JSON integrado | Serializador JSON de alto rendimiento integrado en .NET Core, utilizado para serializar/deserializar objetos a JSON en las respuestas y peticiones de la API. Más rápido que Newtonsoft.Json y parte del framework. |
| **CORS** ||||
| Cross-Origin Resource Sharing (CORS) | 9.0 | Política de origen cruzado | Permite que el frontend React desplegado en Vercel (diferente dominio) pueda realizar peticiones al backend. Esencial para aplicaciones web modernas donde frontend y backend están en dominios diferentes. |
| **CONFIGURACIÓN DE SEGURIDAD** ||||
| HSTS (HTTP Strict Transport Security) | 9.0 | Política de seguridad de transporte | Fuerza el uso de HTTPS en navegadores, mejorando la seguridad de las comunicaciones. Previene ataques de downgrade de protocolo. |
| HTTPS Redirection | 9.0 | Redirección automática a HTTPS | Redirige automáticamente todas las peticiones HTTP a HTTPS, asegurando que todas las comunicaciones estén encriptadas. |
| **GESTIÓN DE ARCHIVOS** ||||
| IFormFile | 9.0 | Interfaz para manejo de archivos subidos | Interfaz integrada de ASP.NET Core para recibir y procesar archivos subidos mediante multipart/form-data. Simplifica el manejo de uploads de archivos en endpoints de la API. |
| IWebHostEnvironment | 9.0 | Acceso al entorno y rutas de la aplicación | Proporciona acceso a información del entorno (desarrollo, producción) y rutas del sistema de archivos, esencial para determinar dónde almacenar archivos subidos. |
| **CONFIGURACIÓN DE CONEXIÓN** ||||
| Connection Pooling | 9.0 | Pool de conexiones a base de datos | Entity Framework Core gestiona un pool de 128 conexiones reutilizables a SQL Server, mejorando significativamente el rendimiento al evitar la sobrecarga de crear/cerrar conexiones en cada petición. |
| Connection Strings | - | Configuración de cadena de conexión | Permite configurar la conexión a la base de datos de forma centralizada en appsettings.json, facilitando el cambio entre entornos sin modificar código. |
| **SEED DATA** ||||
| SeedData | Custom | Inicialización de datos base | Clase personalizada que inicializa la base de datos con datos esenciales (roles, permisos, usuarios iniciales) al iniciar la aplicación. Facilita el setup inicial del sistema. |

---

## RESUMEN POR CATEGORÍAS

### Lenguajes y Plataformas (3)
- C# 13.0
- .NET 9.0
- ASP.NET Core 9.0

### Bases de Datos y ORM (3)
- Microsoft SQL Server 2019+
- Entity Framework Core 9.0.10
- Entity Framework Core Tools 9.0.10

### Autenticación y Seguridad (4)
- JWT Bearer Authentication 9.0.0
- System.IdentityModel.Tokens.Jwt 8.2.1
- BCrypt.Net-Next 4.0.3
- AspNetCoreRateLimit 5.0.0

### Mapeo y Transformación (2)
- AutoMapper 12.0.1
- AutoMapper.Extensions.Microsoft.DependencyInjection 12.0.1

### Herramientas de Desarrollo (5)
- Visual Studio / VS Code
- Git
- NuGet
- Entity Framework Migrations
- appsettings.json

### Infraestructura y Hosting (2)
- Kestrel Web Server
- Vercel (Frontend)

### Servicios Externos (1)
- API Unimagdalena

### Middleware Personalizado (2)
- SecurityHeadersMiddleware
- AuditLoggingMiddleware

### Componentes Integrados de ASP.NET Core (8)
- Dependency Injection
- ModelState Validation
- Data Annotations
- System.Text.Json
- CORS
- HSTS
- HTTPS Redirection
- IFormFile / IWebHostEnvironment

**Total de herramientas y tecnologías documentadas: ~30**

---

## JUSTIFICACIÓN GENERAL DE LA SELECCIÓN TECNOLÓGICA

### Criterios de Selección

Las herramientas y tecnologías fueron seleccionadas considerando los siguientes criterios:

1. **Compatibilidad y Ecosistema**: Selección de tecnologías del ecosistema .NET que trabajan de forma integrada y ofrecen soporte oficial.

2. **Rendimiento**: Priorización de tecnologías de alto rendimiento como .NET 9.0, Kestrel, y Entity Framework Core con connection pooling.

3. **Seguridad**: Implementación de múltiples capas de seguridad (JWT, BCrypt, Rate Limiting, Security Headers) siguiendo mejores prácticas de la industria.

4. **Mantenibilidad**: Uso de patrones y herramientas que facilitan el mantenimiento (AutoMapper, Dependency Injection, Migrations).

5. **Escalabilidad**: Arquitectura que permite escalar componentes independientemente (separación frontend/backend, connection pooling).

6. **Integración**: Capacidad de integrarse con sistemas existentes (API Unimagdalena) y facilitar integración futura.

7. **Documentación y Comunidad**: Selección de tecnologías con amplia documentación y comunidad activa para soporte.

8. **Costo**: Uso de tecnologías de código abierto y plataformas con planes gratuitos o económicos cuando es posible.

---

## VENTAJAS DE LA STACK TECNOLÓGICA SELECCIONADA

### Rendimiento
- .NET 9.0 ofrece mejoras significativas de rendimiento
- Kestrel es uno de los servidores web más rápidos
- Connection pooling optimiza acceso a base de datos
- Async/await permite alto throughput

### Seguridad
- Múltiples capas de seguridad implementadas
- Autenticación JWT stateless y escalable
- Rate limiting protege contra ataques
- Security headers previenen vulnerabilidades comunes

### Productividad
- Herramientas integradas reducen código boilerplate
- AutoMapper simplifica transformaciones
- Migrations automatizan gestión de esquema
- Dependency Injection facilita testing

### Escalabilidad
- Arquitectura en capas permite escalar componentes
- Stateless authentication facilita load balancing
- Connection pooling optimiza recursos
- Separación frontend/backend permite escalar independientemente

---

## CONCLUSIÓN

La selección de herramientas y tecnologías está alineada con las mejores prácticas de la industria y las necesidades específicas del proyecto. La combinación de .NET 9.0, Entity Framework Core, JWT Authentication y las librerías complementarias proporciona una base sólida, segura y escalable para el sistema DIPPRO Website, facilitando el desarrollo, mantenimiento y evolución futura del sistema.
