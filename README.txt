# TestApp – API .NET 8 + Blazor WebAssembly

---

## Requisitos

- .NET 8 SDK  
- SQL Server (local)  
- SQL Server Management Studio 22  

---

## Base de Datos

### Nombre
`test`

### Tabla
`dbo.Task`

### Script SQL completo

```sql
IF DB_ID('test') IS NULL
BEGIN
    CREATE DATABASE test;
END
GO

USE test;
GO

IF OBJECT_ID('dbo.Task', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Task (
        Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        Description NVARCHAR(2000) NULL,
        Priority INT NOT NULL,
        Status INT NOT NULL,
        PdfFileName NVARCHAR(260) NULL,
        PdfContentType NVARCHAR(100) NULL,
        PdfData VARBINARY(MAX) NULL,
        CreatedAt DATETIME2 NOT NULL,
        UpdatedAt DATETIME2 NULL
    );

    CREATE INDEX IX_Task_Status ON dbo.Task(Status);
END
GO

## URL API
- API: https://localhost:7049
- Swagger: https://localhost:7049/swagger/index.html

## Endpoints
- GET /api/tasks?status=ToDo|InProgress|Done
- GET /api/tasks/{id}
- POST /api/tasks
- PUT /api/tasks/{id}
- DELETE /api/tasks/{id}
- GET /api/tasks/stats
- POST /api/tasks/{id}/pdf
- GET /api/tasks/{id}/pdf

## URL UI – Blazor WebAssembly
- UI: https://localhost:7068/

## Estados de las tareas
0 = ToDo
1 = InProgress
2 = Done

## Ejecutar API y UI
- cd TaskApp.Api
dotnet run

- cd TaskApp.Ui
dotnet run

## Funcionalidades - API
- Crear tareas
- Listar tareas
- Editar tareas
- Eliminar tareas
- Filtrar por estado
- Ver estadísticas
- Subir PDF por tarea
- Descargar PDF por tarea

## Subida de PDF desde el Swagger
- Crear tarea
- Copiar Id (Guii)
- Ir a POST /api/tasks/{id}/pdf
- form-data
- key: file
- value: seleccionar PDF

## Desde UI - WebAssembly
- Seleccionar tarea
- Panel detalle | sección PDF
- Subir archivo
- Ver o descargar PDF