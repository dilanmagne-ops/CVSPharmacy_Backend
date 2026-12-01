# CVSPharmacy_Backend

API RESTful desarrollada en **.NET 10 (ASP.NET Core)** para la gestión integral de inventario farmacéutico, trazabilidad por lotes, control de vencimientos y abastecimiento, correspondiente al proyecto de **Tecnologías Web I**[cite: 128].

## Arquitectura del Proyecto

La solución sigue una arquitectura en 4 capas con separación de responsabilidades, combinando **Entity Framework Core** para operaciones transaccionales y **Dapper** para consultas de reportería y lectura optimizada:

* **`CVSPharmacy_Backend.Api`**: Controladores REST, middleware global de manejo de excepciones (`ExceptionHandlingMiddleware`), configuración de JWT Bearer y documentación OpenAPI/Swagger.
* **`CVSPharmacy_Backend.Services`**: Lógica de negocio, asignación automática de salidas mediante criterio **FEFO** (*First Expired, First Out*) y validaciones con **FluentValidation**.
* **`CVSPharmacy_Backend.Core`**: Entidades de dominio, DTOs, filtros de consulta (`QueryFilters`), interfaces de repositorios y excepciones personalizadas (`BusinessException`).
* **`CVSPharmacy_Backend.Infrastructure`**: Contexto de datos MySQL (`FarmaciaDbContext`), configuraciones Fluent API, repositorios genéricos y específicos, patrón *Unit of Work*, perfiles de **AutoMapper** y consultas SQL con **Dapper**.

## Módulos Implementados (CU-01 a CU-08)

* **CU-01 — Autenticación:** Inicio de sesión con generación de tokens JWT y consulta de perfil autenticado (`/api/auth`).
* **CU-02 — Usuarios:** Administración de cuentas y control de acceso basado en roles (`Administrador`, `Operador`).
* **CU-03 — Productos:** Gestión de catálogo farmacéutico, control de stock mínimo y consulta de lotes vigentes.
* **CU-04 — Proveedores:** Registro, edición y activación/desactivación de proveedores con validación de NIT.
* **CU-05 — Órdenes de Compra:** Creación en borrador, edición, emisión y cancelación de órdenes de abastecimiento.
* **CU-06 — Recepciones y Reportería:** Registro de recepciones parciales o totales con generación de lotes y reporte Top 3 productos recibidos por proveedor (Dapper).
* **CU-07 — Salidas de Inventario (FEFO):** Descuento automático de stock priorizando los lotes próximos a vencer.
* **CU-08 — Bajas por Vencimiento:** Consulta de lotes vencidos, solicitud de baja por operadores y aprobación/rechazo por administradores.

## Entorno y Despliegue

* **Runtime:** .NET 10.0
* **Base de Datos:** MySQL 8.0 (`bdd_farmacia_tecweb1`)
* **Entorno Cloud (Azure App Service):** `https://cvspharmacybackend-api.azurewebsites.net`
* **Documentación Interactiva:** `https://cvspharmacybackend-api.azurewebsites.net/swagger`

## Ejecución Local

1. Restaurar la base de datos ejecutando el script `BDyPOSTMAN/bdd_farmacia_tecweb1.sql` en una instancia local de MySQL 8.0.
2. Configurar la cadena de conexión `ConnectionMySql` y los parámetros de `Authentication` en `CVSPharmacy_Backend.Api/appsettings.json` (o mediante *User Secrets* / variables de entorno).
3. Compilar y ejecutar la solución desde Visual Studio o mediante CLI:
   ```bash
   dotnet run --project CVSPharmacy_Backend.Api
