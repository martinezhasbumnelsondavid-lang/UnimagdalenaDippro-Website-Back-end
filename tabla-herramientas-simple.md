# Tabla 2. Herramientas Tecnológicas

| Herramienta Utilizada | Para qué la utilizó |
|----------------------|---------------------|
| **C# 13.0** | Lenguaje de programación principal del backend. C# es un lenguaje moderno, tipado y orientado a objetos que ofrece excelente rendimiento, seguridad de tipos y amplio ecosistema de librerías, siendo el estándar para desarrollo en .NET. |
| **.NET 9.0** | Plataforma de desarrollo y runtime. Proporciona un runtime multiplataforma, alto rendimiento, nuevas características de lenguaje y optimizaciones, esencial para aplicaciones web modernas y escalables. |
| **ASP.NET Core 9.0** | Framework web para construcción de APIs REST. Diseñado específicamente para construir APIs REST de alto rendimiento, ofrece middleware pipeline, dependency injection integrado y soporte nativo para async/await. |
| **Microsoft SQL Server 2019+** | Sistema de gestión de bases de datos relacional. Ofrece transaccionalidad ACID, integridad referencial, índices optimizados y excelente rendimiento, ampliamente utilizado en entornos empresariales. |
| **Entity Framework Core 9.0.10** | Object-Relational Mapping (ORM). Simplifica el acceso a datos mediante mapeo objeto-relacional, eliminando la necesidad de escribir SQL manual. Ofrece LINQ to SQL, migraciones automáticas y connection pooling. |
| **Entity Framework Core Tools 9.0.10** | Herramientas para migraciones de base de datos. Permite crear y gestionar migraciones de esquema de forma automática, facilitando el control de versiones del esquema y la sincronización entre entornos. |
| **JWT Bearer Authentication 9.0.0** | Autenticación basada en tokens JWT. Permite autenticación stateless y escalable, ideal para APIs REST ya que no requiere almacenamiento de sesión en el servidor, facilitando la escalabilidad horizontal. |
| **System.IdentityModel.Tokens.Jwt 8.2.1** | Generación y validación de tokens JWT. Librería especializada para crear, firmar y validar tokens JWT, proporcionando control completo sobre la generación de tokens y claims personalizados. |
| **BCrypt.Net-Next 4.0.3** | Hashing de contraseñas y tokens. Algoritmo de hashing criptográfico diseñado específicamente para contraseñas, ofreciendo protección contra ataques de fuerza bruta mediante coste computacional configurable. |
| **AspNetCoreRateLimit 5.0.0** | Rate limiting para protección contra ataques. Implementa límites de tasa de peticiones para prevenir ataques de fuerza bruta y abuso del sistema, protegiendo endpoints críticos como login. |
| **AutoMapper 12.0.1** | Mapeo automático entre objetos. Simplifica la transformación entre entidades de dominio (Models) y objetos de transferencia de datos (DTOs), reduciendo código repetitivo y mejorando la mantenibilidad. |
| **AutoMapper.Extensions.Microsoft.DependencyInjection 12.0.1** | Integración de AutoMapper con Dependency Injection. Facilita la integración de AutoMapper con el sistema de inyección de dependencias de ASP.NET Core, permitiendo registrar automáticamente todos los Profiles. |
| **Kestrel** | Servidor web integrado de ASP.NET Core. Servidor web de alto rendimiento diseñado para ser rápido y eficiente, soporta HTTP/2, es multiplataforma y puede funcionar como servidor standalone. |
| **Sistema de Archivos Local** | Almacenamiento de archivos subidos. Proporciona almacenamiento directo y eficiente de archivos (CVs, imágenes, documentos) sin necesidad de servicios externos, adecuado para volúmenes moderados. |
| **ILogger (ASP.NET Core)** | Sistema de logging integrado. Proporciona logging estructurado con múltiples niveles y proveedores configurables, permitiendo registrar eventos, errores e información de auditoría de forma centralizada. |
| **Dependency Injection** | Sistema de inyección de dependencias. Facilita el desacoplamiento de componentes, mejora la testabilidad y permite gestionar el ciclo de vida de objetos, esencial para arquitecturas en capas. |
| **ModelState Validation** | Validación de modelos de datos. Sistema integrado que valida automáticamente los datos recibidos en peticiones basándose en Data Annotations, proporcionando validación del lado del servidor. |
| **Data Annotations** | Atributos para validación y metadata. Permite definir reglas de validación, restricciones de longitud y metadata directamente en los modelos mediante atributos como [Required], [MaxLength], etc. |
| **System.Text.Json** | Serializador JSON integrado. Serializador JSON de alto rendimiento integrado en .NET Core, utilizado para serializar/deserializar objetos a JSON en las respuestas y peticiones de la API. |
| **CORS (Cross-Origin Resource Sharing)** | Política de origen cruzado. Permite que el frontend React desplegado en Vercel (diferente dominio) pueda realizar peticiones al backend, esencial para aplicaciones web modernas. |
| **HSTS (HTTP Strict Transport Security)** | Política de seguridad de transporte. Fuerza el uso de HTTPS en navegadores, mejorando la seguridad de las comunicaciones y previniendo ataques de downgrade de protocolo. |
| **HTTPS Redirection** | Redirección automática a HTTPS. Redirige automáticamente todas las peticiones HTTP a HTTPS, asegurando que todas las comunicaciones estén encriptadas. |
| **IFormFile** | Interfaz para manejo de archivos subidos. Interfaz integrada de ASP.NET Core para recibir y procesar archivos subidos mediante multipart/form-data, simplificando el manejo de uploads. |
| **Connection Pooling** | Pool de conexiones a base de datos. Entity Framework Core gestiona un pool de 128 conexiones reutilizables a SQL Server, mejorando significativamente el rendimiento al evitar la sobrecarga de crear/cerrar conexiones. |
| **SecurityHeadersMiddleware** | Middleware para headers de seguridad HTTP. Middleware personalizado que agrega headers de seguridad (X-Content-Type-Options, X-Frame-Options, etc.) a todas las respuestas, protegiendo contra ataques comunes. |
| **AuditLoggingMiddleware** | Middleware para auditoría de accesos. Middleware personalizado que registra todos los accesos al sistema, incluyendo IP, User-Agent, timestamp y endpoint, proporcionando trazabilidad completa. |
| **Git** | Sistema de control de versiones. Permite gestionar versiones del código, colaboración en equipo y mantener historial de cambios, esencial para desarrollo colaborativo y despliegue continuo. |
| **NuGet** | Gestor de paquetes para .NET. Gestor de paquetes estándar para .NET, permitiendo instalar y gestionar dependencias de terceros de forma sencilla y automatizada. |
| **Visual Studio / Visual Studio Code** | Entorno de desarrollo integrado (IDE). IDEs modernos que ofrecen IntelliSense, debugging integrado, refactoring y herramientas de desarrollo que aceleran el desarrollo y mejoran la productividad. |
| **HTTP Client** | Cliente HTTP para comunicación con APIs externas. El HttpClient integrado de .NET permite realizar peticiones HTTP a servicios externos de forma asíncrona y eficiente, con timeouts configurables y reintentos. |
| **API Unimagdalena** | API REST externa para autenticación. API proporcionada por la Universidad del Magdalena para validar credenciales de usuarios contra el Directorio Activo, permitiendo integrar el sistema con la infraestructura existente. |
| **React.js** | Framework frontend (proyecto separado). Framework moderno de JavaScript para construir interfaces de usuario interactivas. El frontend desarrollado en React consume la API REST del backend. |
| **Vercel** | Plataforma de hosting para frontend. Proporciona hosting optimizado para aplicaciones React con CDN global, despliegue automático desde Git y escalado automático, facilitando el despliegue del frontend. |
| **SeedData** | Inicialización de datos base. Clase personalizada que inicializa la base de datos con datos esenciales (roles, permisos, usuarios iniciales) al iniciar la aplicación, facilitando el setup inicial. |

---

## Notas para el Informe

Esta tabla puede ser copiada directamente a tu documento de informe. La tabla incluye:

- **30 herramientas y tecnologías** organizadas por categoría
- **Justificación clara** del uso de cada herramienta
- **Versiones específicas** cuando aplica
- **Explicación del propósito** de cada tecnología

Puedes organizar la tabla en el informe agrupando por categorías si lo prefieres, o mantenerla como una lista única. Cada justificación explica el "para qué" y el "por qué" de la selección de cada herramienta.
