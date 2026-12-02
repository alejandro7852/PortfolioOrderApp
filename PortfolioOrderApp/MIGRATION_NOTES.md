\# Prueba técnica — Migración .NET Framework 4.7 a .NET 8

1\. Contexto

`PortfolioOrderApp` es una pequeña aplicación ASP.NET MVC 5 sobre \*\*.NET

Framework 4.7\*\* que forma parte de un sistema de gestión de portafolios de

inversión. Es representativa (a escala reducida) de los problemas reales

que nos vamos a encontrar en la migración del sistema completo a

\*\*.NET 8\*\*.

La app permite:

\- Ver un catálogo de instrumentos (acciones, bonos, ETFs) con su precio.

\- Armar una orden (ticket) de compra/venta agregando líneas antes de

&#x20; confirmarla — la orden en curso se guarda por sesión de usuario.

\- Confirmar la orden, lo que genera un registro de auditoría.

\- Solicitar un depósito a la cuenta de inversión, adjuntando el

&#x20; comprobante de la transferencia (imagen o PDF).



2\. Principales cambios realizados

Se mantuvo el enfoque MVC para conservar la estructura general de la aplicación y para facilitar la migración de sus funcionalidades originales.

2.1. Configuración e inyección de dependencias

Se reemplazó la configuración anterior por Program.cs, donde se registran las rutas, sesiones, middleware y servicios de la aplicación. Se utilizó la inyección de dependencias de ASP.NET Core para administrar los servicios.

2.2. Manejo de sesiones y órdenes

Se adaptó el uso de Session a ASP.NET Core, utilizando serialización JSON para almacenar el ticket. Además, se incorporó un archivo JSON para conservar las órdenes entre reinicios de la aplicación.

2.3. Auditoría de órdenes

Se adaptó ComplianceAuditLogger para utilizar IWebHostEnvironment y guardar los registros en `App\_Data/compliance\_audit.log`, ya que cambió la forma de obtener las rutas físicas en ASP.NET Core.



2.4. Solicitudes de depósitos y carga de archivos

Se reemplazó `HttpPostedFileBase` por `IFormFile`, que es el mecanismo utilizado en ASP.NET Core para recibir archivos. También se agregaron las validaciones de formato y tamaño máximo de 5 MB, y se incorporó almacenamiento JSON para conservar las solicitudes entre reinicios de la aplicación.



2.5. Medición de solicitudes HTTP

Se reemplazó `ComplianceTraceModule` (`IHttpModule`) por `ComplianceTraceMiddleware`, ya que los módulos anteriores no están disponibles en ASP.NET Core. Se mantuvo la medición del tiempo de cada solicitud utilizando `Stopwatch` y el registro mediante `Trace.WriteLine`.



3\. Funcionalidades

La versión migrada mantiene las funcionalidades principales de la aplicación original:

Visualización del catálogo de instrumentos.

Creación de órdenes de compra y venta.

Cálculo del total estimado del ticket.

Almacenamiento del ticket asociado a la sesión del usuario.

Confirmación de órdenes y registro de auditoría.

Solicitudes de depósitos y carga de comprobantes.

Consulta de solicitudes de depósitos.

Medición de la duración de las solicitudes HTTP.

4\. Observaciones sobre el código original

Almacenamiento: se utilizan estructuras en memoria para mantener algunos datos. Para un sistema productivo sería recomendable utilizar una base de datos.

Manejo de archivos: los comprobantes y registros se almacenan directamente en el sistema de archivos. En un entorno productivo sería conveniente complementar este enfoque con controles de acceso, respaldos y una gestión adecuada de los archivos.

Validación de archivos: además de validar la extensión y el tamaño, en un entorno productivo sería recomendable verificar el contenido real del archivo recibido.

Seguridad de sesiones: se recomienda configurar adecuadamente las cookies de sesión, utilizando opciones como HttpOnly, Secure y SameSite, para reducir riesgos de acceso indebido.

Protección de formularios: es importante mantener la protección antiforgery en las operaciones que modifican información, para prevenir ataques CSRF.

Auditoría: se deberían restringir los permisos de acceso y modificación de los archivos de auditoría para proteger la integridad de los registros.

Manejo de errores: en producción se deberían evitar mensajes de error que expongan detalles internos de la aplicación.

5\. Ejecución del proyecto

Requisito: .NET 8 SDK.

Desde la carpeta raíz del proyecto, ejecutar:

dotnet build

dotnet run


La aplicación inicia y muestra en consola las direcciones locales disponibles para acceder desde el navegador.


