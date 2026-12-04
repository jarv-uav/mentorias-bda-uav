# mentorias-bda-uav
Módulo de persistencia y base de datos relacional en Microsoft SQL Server (Transact-SQL) para el Sistema de Gestión y Agendamiento de Mentorías de la Universidad Anáhuac Veracruz campus Córdoba-Orizaba.

## Diagrama de base de datos
El presente diagrama es una representación relacional de las entidades que conforman el sistema de la base de datos SQL.
![Diagrama de bases de datos "Mentorias"](./Diagram/MentoriasER.jpg?raw=true "Diagrama de bases de datos Mentorias")

## Ejecutar Mentorias.API

### Requisitos

- .NET SDK 10 para ejecutar la API localmente.
- Docker y Docker Compose para ejecutarla en un contenedor.
- Una instancia de SQL Server accesible y la base de datos `MentoriasDB` con su esquema creado. La API no crea la base de datos ni aplica las migraciones automáticamente.

En local, la API lee `ConnectionStrings__DefaultConnection` desde `Mentorias/Mentorias.API/appsettings.json`. No guardes contraseñas reales en el repositorio.

### Conexión a SQL Server

La cadena actual usa una instancia local nombrada y `Trusted_Connection=True`. Esa autenticación integrada de Windows puede funcionar desde `dotnet run`, pero no se hereda dentro de la imagen Linux de Docker. Tampoco se debe usar el nombre de la instancia como si fuera el host desde el contenedor.

Para conectar Docker Desktop a una instancia SQL Server Express en el mismo equipo:

1. En SQL Server Configuration Manager, habilita **TCP/IP** para la instancia.
2. En las propiedades de TCP/IP, pestaña **IP Addresses**, sección **IPAll**, deja **TCP Dynamic Ports** vacío y configura un puerto fijo en **TCP Port** (por ejemplo, `1433`).
3. Reinicia el servicio de SQL Server.
4. Permite conexiones entrantes al puerto TCP elegido en el firewall de Windows.
5. Habilita autenticación de SQL Server (modo mixto) y usa un login de SQL Server habilitado. Para Docker, la cadena debe usar `User Id` y `Password` y omitir `Trusted_Connection=True`.

Para un SQL Server en otro equipo, habilita conexiones TCP/IP y permite el acceso al puerto TCP configurado en el firewall/red.

### Ejecutar localmente

Desde PowerShell, en la raíz del repositorio, inicia la API con el perfil HTTP de desarrollo. Se usará la cadena `DefaultConnection` configurada en `appsettings.json`:

```powershell
dotnet run --project .\Mentorias\Mentorias.API\Mentorias.API.csproj --launch-profile http
```

La API estará disponible en `http://localhost:5157` y Swagger UI en `http://localhost:5157/swagger`. Si necesitas apuntar a otro SQL Server sin editar el archivo, define `ConnectionStrings__DefaultConnection` en esa misma sesión de PowerShell antes de ejecutar `dotnet run`. La autenticación integrada de Windows (`Trusted_Connection=True`) es para la ejecución local.

### Ejecutar con Docker Compose

Compose ejecuta la API en entorno `Development` para habilitar Swagger, publica el puerto `8080` y pasa `MENTORIAS_CONNECTION_STRING` al contenedor como `ConnectionStrings__DefaultConnection`.

Si SQL Server está instalado en el mismo equipo que Docker Desktop, usa `host.docker.internal` y el puerto TCP fijo configurado arriba. La cadena mantiene la base de datos y los parámetros de cifrado de `DefaultConnection`, pero utiliza autenticación SQL (sin `Trusted_Connection=True`):

```powershell
$env:MENTORIAS_CONNECTION_STRING = 'Server=host.docker.internal,1433;Database=MentoriasDB;User Id=sa;Password=<contraseña-de-SQL-Server>;Encrypt=True;TrustServerCertificate=True;'
docker compose up --build
```

Si SQL Server está en otro servidor, reemplaza `host.docker.internal` y el puerto por el host/IP y puerto TCP de ese servidor:

```powershell
$env:MENTORIAS_CONNECTION_STRING = 'Server=<nombre-o-IP-del-servidor>,<puerto>;Database=MentoriasDB;User Id=<usuario>;Password=<contraseña>;Encrypt=True;TrustServerCertificate=True;'
docker compose up --build
```

Ejecuta `docker compose up` en la misma ventana de PowerShell donde definiste la variable. La API quedará disponible en `http://localhost:8080` y Swagger UI en `http://localhost:8080/swagger`. Si el contenedor ya existía, vuelve a crearlo para aplicar el entorno actualizado:

```powershell
docker compose up --build --force-recreate
```

Para detenerla, presiona `Ctrl+C` y ejecuta:

```powershell
docker compose down
```
