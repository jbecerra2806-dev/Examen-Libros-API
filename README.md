Readme.

Biblioteca Virtual
------------------

API RESTful para la gestión de una biblioteca virtual. 
Construido con .NET 8 y PostgreSQL.

Tecnologías Utilizadas
----------------------
- .NET 8 (ASP.NET Core API)
- Entity Framework Core (ORM)
- PostgreSQL (Base de datos)
- AutoMapper (Mapeo de DTOs)
- Repository Pattern & Unit of Work (Arquitectura)

Requisitos Previos
------------------
1. Instalar SDK de .NET 8.0
2. Instalar PostgreSQL 
3. Tener una base de datos creada (ejemplo: libros)

Configuración
-------------
1. Base de Datos: 
   - Ejecutar el archivo script_database.sql que se encuentra en la carpeta raiz, en la ventana SQL de PostgreSQL.
   - Actualizar la cadena de conexión en appsettings.json.
   - Ejemplo: "DefaultConnection": "Host=localhost;Port=5432;Database=libros;Username=postgres;Password=tu_clave;"

2. Ejecución:
   - Abrir terminal en la carpeta raiz del backend.
   - Ejecutar el comando: dotnet run
   - La API estará lista en: http://localhost:5169/api/Libros

Endpoints Principales
--------------------
- GET /api/Libros: Para listar y buscar libros.
- GET /api/Libros/{id}: Ver detalle de un libro.
- POST /api/Libros: Registrar un libro nuevo.
- PUT /api/Libros/{id}: Editar datos de un libro.
- DELETE /api/Libros/{id}: Eliminar un registro.

Arquitectura
------------
El proyecto está organizado de forma modular para que sea fácil de mantener:
- Controllers: Reciben las peticiones del navegador.
- Services: Donde está toda la logica de negocio.
- Repositories: Se encargan de hablar con la base de datos.
- Wrappers: Estandarizan las respuestas (ApiResponse) para el frontend.



Imagenes
	Se crea una carpeta iumagenbes con screenshot de la ejecucion