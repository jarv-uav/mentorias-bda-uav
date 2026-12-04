# Mentorías BDA - UAV

Repositorio de la solución de gestión y agendamiento de mentorías de la Universidad Anáhuac Veracruz, campus Córdoba-Orizaba. Incluye la API, el modelo de base de datos SQL Server y pruebas automatizadas.

## Contenido

- [Diagrama entidad-relación](#diagrama-entidad-relación)
- [Arquitectura y estructura](#arquitectura-y-estructura)
- [Requisitos](#requisitos)
- [Base de datos y configuración](#base-de-datos-y-configuración)
- [Ejecución local](#ejecución-local)
- [Ejecución con Docker](#ejecución-con-docker)
- [API HTTP](#api-http)
- [Pruebas](#pruebas)

## Diagrama entidad-relación

![Diagrama de bases de datos Mentorias](./Diagram/MentoriasER.jpg?raw=true "Diagrama de bases de datos Mentorias")

## Arquitectura y estructura

La solución Visual Studio está en `Mentorias/Mentorias.sln` y contiene:

| Proyecto | Responsabilidad | Tecnología |
| --- | --- | --- |
| `Mentorias.API` | API REST, controladores, modelos de datos y acceso a SQL Server. | ASP.NET Core y Entity Framework Core, .NET 10 |
| `Mentorias.DB` | Definición del esquema y procedimientos almacenados de SQL Server. | SQL Server Database Project (SSDT), destino Sql160 |
| `Mentorias.Tests` | Pruebas unitarias de controladores. | xUnit y EF Core InMemory |

Estructura principal:

```text
Mentorias/
├── Mentorias.sln
├── Mentorias.API/
│   ├── Controllers/       # Endpoints REST
│   ├── Data/              # Entidades y mapeo de columnas
│   ├── Infrastructure/    # MentoriasDbContext
│   ├── Migrations/        # Migraciones de Entity Framework Core
│   ├── Properties/        # Perfiles de ejecución local
│   ├── Program.cs         # Registro de servicios y pipeline HTTP
│   └── appsettings*.json  # Configuración de la API
├── Mentorias.DB/
│   ├── Tables/            # Definiciones de tablas SQL
│   ├── StoredProcedures/  # Procedimientos almacenados por entidad
│   └── Mentorias.DB.sqlproj
└── Mentorias.Tests/
    ├── ControllersCrudTests.cs
    └── TestDbContextFactory.cs
```

La API registra `MentoriasDbContext` con el proveedor SQL Server. Sus entidades corresponden a coordinación, escuela, carrera, relación carrera-mentor, mentor, horario disponible, mentoría, estado de mentoría y semáforo. El proyecto SQL también contiene scripts de alumno, aunque actualmente la API no tiene un modelo/controlador de alumno.

La API accede a los datos mediante Entity Framework Core; los procedimientos almacenados del proyecto SQL no se invocan desde los controladores actuales. El esquema SSDT y las entidades/migraciones de EF Core son definiciones independientes y deben mantenerse compatibles.

### Base de datos: consideraciones de despliegue

- Se requiere que SQL Server y la base de datos `MentoriasDB` estén disponibles antes de usar los endpoints.
- La API no ejecuta `Database.Migrate()` ni crea el esquema al arrancar.
- La migración actual `InitialCreate` crea únicamente `EstadoMentoria`; no aprovisiona todas las tablas que usan los controladores. No basta con aplicar esa migración para preparar una base de datos completa.
- `Mentorias.DB` es un proyecto SSDT destinado a SQL Server 2022 (Sql160). Para compilar/publicar el DACPAC se requiere Visual Studio con SQL Server Data Tools. El `.sqlproj` incluye scripts de forma explícita: comprueba que las tablas y procedimientos que quieras desplegar estén incluidos en el proyecto, no solo presentes en sus carpetas.

## Requisitos

- .NET SDK 10 para compilar, ejecutar y probar la API.
- SQL Server accesible y una base `MentoriasDB` con el esquema requerido.
- Docker Desktop con Docker Compose para la ejecución en contenedor.
- Visual Studio con SQL Server Data Tools para compilar o publicar `Mentorias.DB`.

## Base de datos y configuración

La cadena de conexión se obtiene de la clave `ConnectionStrings:DefaultConnection`. En local puede configurarse en `Mentorias/Mentorias.API/appsettings.json` o sobrescribirse mediante la variable de entorno `ConnectionStrings__DefaultConnection`.

No guardes contraseñas reales en archivos versionados. Usa variables de entorno o un almacén de secretos para las credenciales.

### SQL Server local o remoto

La cadena necesita el servidor y puerto correctos. Para SQL Server Express con instancia nombrada, `dotnet run` en Windows puede resolver el nombre de instancia; para Docker Desktop se recomienda configurar TCP/IP en SQL Server Configuration Manager, asignar un puerto fijo a la instancia y permitir ese puerto en el firewall.

La autenticación integrada de Windows (`Trusted_Connection=True`) puede funcionar al ejecutar la API localmente en Windows. El contenedor de esta solución es Linux y no hereda esa identidad; para Docker habilita autenticación SQL y usa un login SQL Server con contraseña. Conserva los parámetros de cifrado requeridos por el servidor, por ejemplo `Encrypt=True;TrustServerCertificate=True`.

## Ejecución local

Desde PowerShell, en la raíz del repositorio:

```powershell
dotnet restore .\Mentorias\Mentorias.API\Mentorias.API.csproj
dotnet run --project .\Mentorias\Mentorias.API\Mentorias.API.csproj --launch-profile http
```

La API escucha en `http://localhost:5157`. En entorno `Development`, Swagger UI está en `http://localhost:5157/swagger` y la especificación OpenAPI en `http://localhost:5157/openapi/v1.json`.

Para sobrescribir la conexión de `appsettings.json` durante esa sesión de PowerShell:

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=<servidor>,<puerto>;Database=MentoriasDB;User Id=<usuario>;Password=<contraseña>;Encrypt=True;TrustServerCertificate=True;'
dotnet run --project .\Mentorias\Mentorias.API\Mentorias.API.csproj --launch-profile http
```

La variable de entorno prevalece sobre la configuración JSON y solo permanece en la sesión actual.

## Ejecución con Docker

El archivo `compose.yaml` construye la API con `Mentorias/Mentorias.API/Dockerfile`, publica el puerto del contenedor `8080` como `http://localhost:8080` y configura el entorno `Development` para habilitar Swagger.

### SQL Server en el mismo equipo que Docker Desktop

Dentro del contenedor, `localhost` apunta al propio contenedor. Para acceder a SQL Server instalado en el equipo anfitrión, usa `host.docker.internal`. Si SQL Server Express usa una instancia nombrada, asigna un puerto TCP fijo; no dependas de la resolución de instancias/puertos dinámicos desde Docker:

1. Habilita **TCP/IP** en SQL Server Configuration Manager para la instancia.
2. En **IP Addresses > IPAll**, deja **TCP Dynamic Ports** vacío y configura un puerto fijo, por ejemplo `1433`.
3. Reinicia el servicio SQL Server y permite el puerto TCP en el firewall.
4. Habilita autenticación de SQL Server (modo mixto) y verifica que el login SQL esté habilitado.

En PowerShell, configura la cadena antes de iniciar Compose. No incluyas `Trusted_Connection=True` en la conexión del contenedor:

```powershell
$env:MENTORIAS_CONNECTION_STRING = 'Server=host.docker.internal,1433;Database=MentoriasDB;User Id=<usuario>;Password=<contraseña>;Encrypt=True;TrustServerCertificate=True;'
docker compose up --build
```

### SQL Server remoto

Usa el nombre DNS o la IP del servidor, el puerto TCP configurado y credenciales SQL con permiso para acceder a `MentoriasDB`:

```powershell
$env:MENTORIAS_CONNECTION_STRING = 'Server=<nombre-o-IP-del-servidor>,<puerto>;Database=MentoriasDB;User Id=<usuario>;Password=<contraseña>;Encrypt=True;TrustServerCertificate=True;'
docker compose up --build
```

El servidor remoto debe aceptar conexiones TCP/IP y la red/firewall debe permitir el tráfico al puerto indicado. Ejecuta los comandos en la misma ventana de PowerShell donde definiste la variable.

La API queda disponible en `http://localhost:8080`, Swagger UI en `http://localhost:8080/swagger` y OpenAPI en `http://localhost:8080/openapi/v1.json`. Si cambias la configuración de Compose y el contenedor ya estaba creado, aplícala recreándolo:

```powershell
docker compose up --build --force-recreate
```

Para detener y eliminar el contenedor de Compose:

```powershell
docker compose down
```

## API HTTP

Los controladores usan la ruta base `api/[controller]`. Los endpoints de colección ofrecen `GET` para listar y `POST` para crear; los recursos individuales ofrecen `GET`, `PUT` y `DELETE`.

| Recurso | Ruta | Operaciones |
| --- | --- | --- |
| Carrera | `/api/Carrera` | CRUD |
| Carrera-mentor | `/api/CarreraMentor` | Listar, consultar por clave compuesta, crear y eliminar |
| Coordinación | `/api/Coordinacion` | CRUD |
| Escuela | `/api/Escuela` | CRUD |
| Estado de mentoría | `/api/EstadoMentoria` | CRUD |
| Horario disponible | `/api/HorarioDisponible` | CRUD |
| Mentor | `/api/Mentor` | CRUD |
| Mentoría | `/api/Mentoria` | CRUD |
| Semáforo | `/api/Semaforo` | CRUD |

`CRUD` representa `GET /`, `GET /{id}`, `POST /`, `PUT /{id}` y `DELETE /{id}`. En `CarreraMentor`, la clave se compone de `carreraId` y `mentorId`, por lo que la consulta y eliminación usan `/api/CarreraMentor/{carreraId}/{mentorId}`. Los identificadores de `Coordinacion` y `Mentor` son texto; la mayoría de los otros recursos usa identificadores enteros.

Los controladores devuelven códigos HTTP como `200`, `201`, `204`, `400` y `404`; la creación de una relación carrera-mentor duplicada devuelve `409 Conflict`. Actualmente no se configura autenticación ni se aplican políticas `[Authorize]`: no publiques la API directamente en una red no confiable sin añadir los controles requeridos.

## Pruebas

Las pruebas actuales cubren operaciones de controladores y utilizan EF Core InMemory; no requieren una instancia SQL Server y no sustituyen pruebas de integración contra SQL Server.

Desde la raíz del repositorio:

```powershell
dotnet test .\Mentorias\Mentorias.Tests\Mentorias.Tests.csproj
```

Para compilar solo la API:

```powershell
dotnet build .\Mentorias\Mentorias.API\Mentorias.API.csproj
```

El proyecto SSDT se compila por separado desde Visual Studio con SQL Server Data Tools.
