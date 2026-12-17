# 🚗 Sistema de Gestión de Parqueos

[![.NET](https://img.shields.io/badge/.NET-9.0_Web_API-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-EF_Core_9-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![SQL Server](https://img.shields.io/badge/SQL_Server-T--SQL-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![Ionic](https://img.shields.io/badge/Ionic-7%2B-3880FF?style=for-the-badge&logo=ionic&logoColor=white)](https://ionicframework.com/)
[![Angular](https://img.shields.io/badge/Angular-TypeScript-DD0031?style=for-the-badge&logo=angular&logoColor=white)](https://angular.dev/)
[![License](https://img.shields.io/badge/License-MIT-blue?style=for-the-badge)](LICENSE)

Solución integral y empresarial para la administración eficiente de estacionamientos, control de ingresos y salidas de vehículos, gestión de tarifas y facturación digital en tiempo real.

El proyecto está diseñado bajo una arquitectura robusta de software en N-Capas, garantizando desacoplamiento, mantenibilidad y escalabilidad tanto en el servidor (Back-end Web API .NET 9) como en el cliente (Front-end Híbrido Ionic Angular).

---

## 🏛️ Arquitectura del Sistema

La solución se divide en tres componentes principales:

```
┌─────────────────────────────────────────────────────────────┐
│               Front-end Híbrido (Ionic Angular)             │
│   Dashboard KPI | Clientes | Vehículos | Espacios | Factura  │
└──────────────────────────────┬──────────────────────────────┘
                               │ REST API (JSON / HTTP)
┌──────────────────────────────▼──────────────────────────────┐
│                Back-end Web API .NET 9 (N-Capa)            │
│  [API] -> [LogicaNegocio] -> [AccesoDatos] -> [Dominio]      │
└──────────────────────────────┬──────────────────────────────┘
                               │ EF Core 9 (T-SQL)
┌──────────────────────────────▼──────────────────────────────┐
│             Base de Datos Relacional (SQL Server)           │
│                         ParqueosDB                          │
└─────────────────────────────────────────────────────────────┘
```

### Capas del Back-end (.NET 9):
1. **`SistemaParqueos.Dominio`**: Entidades del modelo relacional, Data Annotations, Data Transfer Objects (DTOs) e interfaces de contrato (`IRepositories`, `IServices`).
2. **`SistemaParqueos.Utilitarios`**: Componentes comunes y clase genérica estandarizada `Respuesta<T>` para el manejo de respuestas API HTTP.
3. **`SistemaParqueos.AccesoDatos`**: Contexto `ParqueosDbContext` e implementación asíncrona de repositorios con Entity Framework Core 9.
4. **`SistemaParqueos.LogicaNegocio`**: Servicios de negocio con validaciones de unicidad de cédulas/placas, control de capacidad, asignación dinámica de espacios y cálculo automático de cobro.
5. **`SistemaParqueos.API`**: Controladores RESTful, middleware de excepciones globales, configuración CORS y documentación interactiva con Swagger UI.

---

## 🚀 Tecnologías Utilizadas

### Back-end & Base de Datos:
* **Framework**: .NET 9.0 Web API
* **ORM**: Entity Framework Core 9.0
* **Base de Datos**: Microsoft SQL Server (`ParqueosDB`)
* **Documentación**: Swagger UI / OpenAPI

### Front-end:
* **Framework Híbrido**: Ionic Framework 7+ (Angular)
* **Lenguaje**: TypeScript / HTML5 / SCSS
* **Almacenamiento Local**: `@capacitor/preferences`
* **Gráficos e Indicadores**: Chart.js
* **Alertas y Notificaciones**: SweetAlert2 (Toast System)
* **Generación de Recursos**: `@capacitor/assets`

---

## 📋 Requisitos Previos

Antes de ejecutar la aplicación, asegúrese de contar con lo siguiente instalado en su entorno:

* [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
* [Node.js (v18.0 o superior)](https://nodejs.org/)
* [SQL Server (LocalDB o Express)](https://www.microsoft.com/sql-server/)
* Ionic CLI: `npm install -g @ionic/cli`

---

## ⚙️ Instrucciones de Instalación y Ejecución

### 1. Configuración de la Base de Datos (SQL Server)

1. Abra **SQL Server Management Studio (SSMS)** o ejecute la herramienta `sqlcmd`.
2. Ejecute el script de creación ubicado en la raíz del proyecto:
   ```bash
   sqlcmd -S "(localdb)\MSSQLLocalDB" -i setup_database.sql
   ```
   *Nota: El script creará la base de datos `ParqueosDB`, sus 8 tablas relacionales, llaves primarias, llaves foráneas, restricciones de unicidad (`UNIQUE`), restricciones `CHECK` y datos iniciales (Seed Data).*

---

### 2. Ejecución del Back-end (.NET Web API)

1. Abra una terminal en la raíz de la solución.
2. Restaure los paquetes NuGet y ejecute el proyecto Web API:
   ```bash
   dotnet build SistemaParqueos.slnx
   dotnet run --project SistemaParqueos.API --urls "http://localhost:5000"
   ```
3. La Web API quedará activa en `http://localhost:5000`.
4. Puede acceder a la documentación interactiva en Swagger ingresando a:
   [http://localhost:5000/swagger](http://localhost:5000/swagger)

---

### 3. Ejecución del Front-end (Ionic Angular)

1. Abra una terminal en la carpeta del cliente móvil/web:
   ```bash
   cd sistema-parqueos-app
   ```
2. Instale las dependencias de Node:
   ```bash
   npm install
   ```
3. Inicie el servidor de desarrollo de Ionic:
   ```bash
   npx ionic serve --port 8100
   ```
4. La aplicación web se abrirá automáticamente en su navegador en:
   [http://localhost:8100](http://localhost:8100)

---

## 🔑 Credenciales de Acceso por Defecto

Para iniciar sesión en la aplicación utilice las siguientes credenciales de prueba:

* **Usuario**: `admin`
* **Contraseña**: `admin123`

---

## 💻 Módulos Principales de la Aplicación

* **🔐 Autenticación**: Inicio de sesión seguro con persistencia de token a través de `@capacitor/preferences`.
* **📊 Dashboard**: Tarjetas de indicadores clave (KPIs) en tiempo real (*Vehículos Ingresados Hoy, Espacios Libres, Facturación Diaria, Facturación Mensual*) y gráfico de dona dinámico de ocupación.
* **👥 Gestión de Clientes**: Registro, consulta, edición y eliminación de clientes con validación estricta de cédula de identidad.
* **🚗 Gestión de Vehículos**: Registro de automóviles, motocicletas y camionetas/SUVs asociados a su respectivo cliente propietario.
* **🏢 Parqueos y Espacios**: Administración de sedes de parqueo y mapa visual de rejilla interactiva de espacios (*Estado: LIBRE / OCUPADO*).
* **⏱️ Ingreso y Salida**: Registro de entrada de vehículos con bloqueo por capacidad llena y facturación instantánea al registrar la salida.
* **📄 Facturación**: Registro de comprobantes digitales emitidos con cálculo exacto de horas cobradas y monto total.

---

## 📁 Estructura del Proyecto

```
SistemaGestionParqueos/
│
├── setup_database.sql               # Script DDL de Base de Datos SQL Server
├── SistemaParqueos.slnx            # Solución .NET Multicapa
│
├── SistemaParqueos.Dominio/         # Entidades, DTOs e Interfaces
├── SistemaParqueos.Utilitarios/      # Estandarización de respuestas (Respuesta<T>)
├── SistemaParqueos.AccesoDatos/      # DbContext y Repositorios EF Core
├── SistemaParqueos.LogicaNegocio/    # Servicios con Reglas de Negocio
├── SistemaParqueos.API/             # Controllers RESTful y Middleware Global
│
└── sistema-parqueos-app/           # Aplicación Ionic Angular
    ├── resources/                   # Iconos y Splash Screens
    ├── src/app/models/              # Modelos TypeScript
    ├── src/app/services/            # Servicios HTTP y Storage
    └── src/app/pages/               # Páginas Ionic (Login, Dashboard, CRUDs)
```

---

## 👤 Autor

**Alexander Freckleton** ([@jeyfreck](https://github.com/jeyfreck))

## 📄 Licencia

Distribuido bajo la licencia [MIT](LICENSE).
