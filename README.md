# Arrocera.Web — Mini Manual y Guía de Revisión

## ¿Qué hace el proyecto?

**Arrocera.Web** es una aplicación web desarrollada con **Blazor Server**, **Entity Framework Core** y **SignalR** para la gestión operativa y de control de calidad de **Arrocera Duarte SRL**. El sistema organiza el flujo desde la recepción del grano hasta el análisis de laboratorio y la generación de reportes.

### Módulos y funcionalidades principales

1. **Autenticación y roles (`Administrador` y `Analista`):**

   * Control de acceso mediante ASP.NET Core Identity.

   * Los cambios realizados por usuarios con rol `Administrador` se excluyen de las notificaciones en tiempo real para reducir el ruido operativo.

2. **Tickets de pesaje (`TicketsPesaje`):**

   * Registro, consulta, modificación y eliminación de tickets asociados a clientes, variedades de arroz y vehículos (placa y cantidad de sacos).

   * Seguimiento de estados (`Pendiente`, `En análisis`, `Analizado`, `Anulado`).

3. **Pruebas de laboratorio (`PruebasLaboratorio`):**

   * Registro, edición y eliminación de pruebas vinculadas a un ticket de pesaje.

   * Cálculo de porcentaje seco, peso de muestra final, clasificación por categoría según rango de rotura y registro detallado de observaciones con su promedio.

   * Búsqueda combinada por campo (Id, Ticket, Categoría, Analista, Estado) y por rango de fechas (`Desde` / `Hasta`).

4. **Catálogos (`Variedades`, `Clientes`, `CategoriasArroz`, `Observaciones`):**

   * Administración de variedades de arroz, clientes (con RNC y datos de contacto), categorías por rango de rotura y observaciones de laboratorio.

5. **Notificaciones en tiempo real (`NotificacionesService` / SignalR):**

   * Difusión de cambios relevantes en el sistema y actualización de vistas suscritas.

6. **Reportes (`Reportes.razor` / `ClosedXML`):**

   * Filtrado por rango de fechas y criterios específicos por entidad para consulta y exportación.

## Credenciales para revisar el proyecto

| Rol | Correo / Usuario | Contraseña | Notas | 
| ----- | ----- | ----- | ----- | 
| **Analista** | `franshelinacamilo@gmail.com` | `Admin123*` | Gestión operativa; sus cambios generan notificaciones en tiempo real. | 
| **Administrador** | `admin@arrocera.local` | `Admin123*` | Acceso administrativo; sus cambios no generan notificaciones. | 
| **Administrador** | `DSime07@gmail.com` | `Admin123*` | Acceso administrativo; sus cambios no generan notificaciones. | 

## Uso rápido para revisión

1. Inicia sesión en la pantalla principal (`/`) con una de las credenciales anteriores.

2. Revisa el panel principal (`/Home`) y navega a **Tickets de pesaje** o **Pruebas de laboratorio** para probar creación, edición, filtros y eliminación.

3. Verifica en **Reportes** los filtros por fecha y entidad.
