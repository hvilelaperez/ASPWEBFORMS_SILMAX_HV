**SILMAX (Sistema Integral de Legal y Marcaje de Expedientes)** es una plataforma de gestión jurídica y financiera diseñada específicamente para **Telefónica del Perú**. Su función principal es la **automatización y control del ciclo de vida de expedientes legales**, así como la gestión económica asociada a los litigios.

El sistema resuelve la problemática empresarial de centralizar procesos legales complejos, involucrando las siguientes áreas y procesos:
*   **Gestión Jurídica:** Administración de expedientes en materias Civil, Laboral, Penal, Administrativo, Coactivo, Arbitraje y Telecomunicaciones.
*   **Control de Litigantes y Asesores:** Seguimiento de los actores involucrados (asesores externos y contrapartes) y evaluación de su desempeño.
*   **Gestión Financiera Legal:** Automatización de provisiones contables por pretensiones, control de egresos (gastos judiciales), pago de tasas y un flujo de pre-facturación de honorarios legales.
*   **Reportabilidad Gerencial:** Generación de tableros de mando e indicadores para la toma de decisiones basada en carga procesal y costos.

---

### 2. TECNOLOGÍAS DETECTADAS

A diferencia de un sistema legacy en Visual FoxPro puro, el análisis revela que este proyecto es una **aplicación web empresarial basada en la plataforma .NET**, probablemente en una fase de migración o coexistencia con lógica de negocio registrada como componentes COM+.

| Categoría | Tecnología |
| :--- | :--- |
| **Lenguajes Principales** | C# (Capas de Negocio/Datos) y VB.NET (Capa Web/ASPX). |
| **Framework** | .NET Framework v2.0.50727. |
| **Base de Datos** | SQL Server (Detectado por archivos `.bak` y proveedor `SqlClient`). |
| **Arquitectura de Componentes** | **COM+ / Enterprise Services** (Uso intensivo de `ServicedComponent` y `regsvcs`). |
| **Herramientas de Reportes** | **Microsoft Report Viewer (RDLC)** y SQL Server Reporting Services. |
| **Seguridad** | **Web Services (SOAP)** para autenticación centralizada y criptografía simétrica. |
| **Librerías Externas** | AjaxControlToolkit, eWorld.UI, skmMenu, WebDateControl. |
| **Automatización/Scripts** | Scripts de Windows (BAT) para registro de DLLs en el sistema. |

---

### 3. ARQUITECTURA Y DISEÑO

El sistema presenta una arquitectura **N-Tier (Multicapa)** distribuida, diseñada para escalabilidad empresarial y transaccionalidad robusta:

*   **Capa de Presentación (`SILMAX.WebSecretaria`):** Desarrollada en ASP.NET con VB.NET. Utiliza **User Controls (ASCX)** de forma extensiva para modularizar la interfaz (datos comunes, actos procesales, garantías, etc.).
*   **Capa de Negocio (`SILMAX.BusinessLayer`):** Implementada en C#. Las clases heredan de `ServicedComponent`, lo que indica que el sistema utiliza **servicios de componentes COM+** para el manejo de transacciones distribuidas y seguridad a nivel de objeto.
*   **Capa de Acceso a Datos (`SILMAX.SQLDataLayer`):** Utiliza el patrón **DAO (Data Access Object)** con `SqlHelper` para ejecutar comandos hacia SQL Server. También está registrada en COM+.
*   **Entidades de Negocio (`SILMAX.Entity`):** Clases serializables que actúan como contenedores de datos (POCOs) para el transporte entre capas.
*   **Common (`SILMAX.Common`):** Contiene utilitarios transversales como encriptación, enumeradores y helpers.

**Tipo de Sistema:** Es un sistema **Híbrido Cliente-Servidor Web** con fuerte dependencia de servicios del sistema operativo Windows (Servicios de Componentes).

---

### 4. MÓDULOS FUNCIONALES

1.  **Administración de Expedientes:** El núcleo del sistema. Permite el registro detallado, seguimiento (actos procesales), instancias judiciales y resoluciones.
2.  **Evaluaciones:** Módulo para calificar el desempeño de los evaluadores y asesores por periodo.
3.  **Indicadores y Tablero de Mando:** Configuración y visualización de KPIs de gestión jurídica.
4.  **Finanzas y Pre-facturación:** Gestión de pagos a asesores, provisiones de montos en litigio y liquidación de egresos.
5.  **Mantenimiento (Tablas Maestras):** Configuración de catálogos como Ubigeo, Asuntos, Entidades Administrativas y "Tabla de Tablas" (configuración genérica).

---

### 5. ARQUITECTURA DE DATOS

Aunque no se dispone del diagrama ER completo, las entidades sugieren un modelo altamente relacional:

*   **Tablas Maestras:** `Asesor`, `PersonaEmpresa`, `Ubigeo`, `EntidadAdministrativa`, `Tabla_Tablas`.
*   **Tablas Transaccionales:** `Expediente`, `Expediente_Seguimiento`, `Expediente_Litigante`, `PreFacturada`, `Provisiones`.
*   **Relaciones Complejas:** Se infiere una relación de muchos a muchos entre expedientes y litigantes/asesores, mediada por áreas de gestión y tipos de expediente.

---

### 6. SEGURIDAD E INTEGRACIONES

*   **Autenticación:** Integración con un servicio centralizado de Telefónica (`XMLSevicioAcceso.wsdl`) que valida cuentas, CIP y opciones por sistema.
*   **Criptografía:** Uso de la clase `Encript` con una **clave privada hardcodeada** en el código: `$SilmaxWebTelefonicaXY2009%`.
*   **Integración de Datos:** Uso de archivos XML y servicios SOAP para la comunicación con sistemas externos de la corporación.
*   **Auditoría:** Registro de eventos y accesos a opciones críticas mediante el log del servicio web.

---

### 7. RIESGOS Y DEUDA TÉCNICA

*   **Obsolescencia Tecnológica:** El uso de .NET 2.0 y Visual Studio 2005 representa un riesgo crítico de seguridad y compatibilidad.
*   **Componentes COM+:** El registro de DLLs mediante `regsvcs` dificulta el despliegue moderno (CI/CD) y el escalamiento en la nube.
*   **Hardcode:** Claves de cifrado en el código fuente.
*   **Acoplamiento:** Fuerte dependencia de librerías de terceros antiguas (eWorld, skmMenu) cuyas vulnerabilidades podrían no estar parchadas.

---

### 8. ESTRATEGIA DE MODERNIZACIÓN RECOMENDADA

Para transformar este sistema legacy en una plataforma moderna, se sugiere:

1.  **Migración de UI:** Reemplazar ASP.NET WebForms por **Angular o React**, consumiendo una nueva capa de servicios.
2.  **Refactorización de Lógica:** Desacoplar los componentes `ServicedComponent` (COM+) hacia **Microservicios en .NET 8**.
3.  **Persistencia:** Mantener **SQL Server** como motor, pero migrar la lógica de acceso a datos a un ORM moderno como **Entity Framework Core**.
4.  **Reporting:** Migrar los RDLC a una solución de BI como **Power BI** para mejorar el "Tablero de Mando".
5.  **Infraestructura:** Contenerizar la aplicación en **Docker** para su despliegue en la nube (Azure/AWS), eliminando la dependencia de servidores Windows específicos para COM+.

**Complejidad:** Alta.
**Prioridad:** Crítica (debido al fin de soporte del framework base).
< 2023-11-13T19:38:00 --> 
< 2022-07-15T07:19:00 --> 
< 2019-10-13T14:35:00 --> 
< 2016-04-10T13:44:00 --> 
< 2017-05-17T10:39:00 --> 
< 2025-05-24T06:49:00 --> 
< 2020-08-05T05:02:00 --> 
< 2017-08-17T19:42:00 --> 
< 2015-10-23T08:54:00 --> 
< 2022-11-02T00:58:00 --> 
< 2016-01-10T12:18:00 --> 
< 2023-04-25T01:05:00 --> 
< 2023-08-10T16:34:00 --> 
< 2022-02-16T01:40:00 --> 
< 2023-08-24T14:41:00 --> 
