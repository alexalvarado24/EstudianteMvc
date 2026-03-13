# ExamEstudianteMvc

Aplicación web desarrollada con **ASP.NET Core MVC** para la gestión de estudiantes.
Permite registrar, consultar, editar y eliminar estudiantes utilizando conexión directa a **SQL Server**.

---

## Descripción

Este sistema permite administrar la información de estudiantes mediante operaciones CRUD:

* Crear estudiantes
* Visualizar lista de estudiantes
* Ver detalles de un estudiante
* Editar información
* Eliminar estudiantes mediante **Soft Delete** (cambio de estado Activo)

Los registros eliminados no se borran de la base de datos, solo se marcan como **inactivos**.

---

## Tecnologías utilizadas

* ASP.NET Core MVC
* C#
* SQL Server
* ADO.NET
* Bootstrap
* Razor Views

---

## Estructura del proyecto

```
ExamEstudianteMvc
│
├── Controllers
│   └── EstudianteController.cs
│
├── Models
│   └── Estudiante.cs
|   └── ProgramacionCurso.cs
│
├── Data
│   └── Conexion.cs
│
├── Views
│   ├── Estudiante
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   ├── Details.cshtml
│   │   └── Delete.cshtml
│   ├── ProgramarCurso
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   ├── Details.cshtml
│   │   └── Delete.cshtml
│   └── Home
│       └── Index.cshtml
│
└── wwwroot
```

---

## Funcionalidades

### Gestión de Estudiantes

El sistema permite:

* Listar estudiantes activos
* Crear nuevos estudiantes
* Editar información básica
* Ver detalles
* Eliminar estudiantes (Soft Delete)

### Soft Delete

Cuando se elimina un estudiante:

```
Activo = 0
```

Esto significa que el registro **no se borra**, solo se oculta del listado principal.

---

## Base de Datos

Tabla principal utilizada:

```
Estuduiante
```

Campos principales:

* Idestudiante
* Carnet
* Nombre
* Email
* Telefono
* Fecha_nacimiento
* Carrera_estudiante
* Direccion
* Ciudad
* Departamento
* Activo
* Cuota_asignada
* Materias_ganadas

---

## Instalación

1. Clonar el repositorio o descargar el proyecto.

2. Configurar la cadena de conexión en:

```
appsettings.json
```

Ejemplo:

```csharp
Server=TU_SERVIDOR;
Database=TU_BASE;
Trusted_Connection=True;
```

3. Ejecutar el proyecto en **Visual Studio**.

4. Abrir en el navegador:

```
https://localhost:xxxx
```

---

## Autor

Proyecto desarrollado como práctica de **ASP.NET Core MVC** para gestión de estudiantes.

---
