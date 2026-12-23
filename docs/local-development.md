# Desarrollo local con Docker

La API usa MySQL mediante Entity Framework Core. Este entorno levanta MySQL 8.0.36 en Docker y crea la base `weetout`; las migraciones actuales generan el esquema al iniciar la API en `Development`.

## Cambios incluidos

- `compose.yaml` levanta MySQL 8.0.36, publica el puerto local 3306 y persiste los datos en el volumen `weetout_mysql_data`.
- Las migraciones EF Core crean el esquema; `database/init.sql` no se usa porque corresponde a un esquema anterior y crea otra base.
- `Database:MigrateOnStartup` está activado solo en `Development`. La aplicación rechaza esa opción en otros entornos.
- La cadena de conexión y la clave JWT se configuran con user-secrets, no se agregan a archivos versionados.

## Requisitos

- Docker Desktop con Docker Compose.
- .NET SDK indicado en `global.json`.

## Iniciar la base

Desde la raíz del repositorio, copia la plantilla de variables locales y levanta el servicio:

```powershell
if (-not (Test-Path .env)) { Copy-Item .env.example .env }
docker compose config --quiet
docker compose up -d db
docker compose ps
```

Espera a que el estado del servicio `db` sea `healthy`. El volumen `weetout_mysql_data` conserva la base cuando el contenedor se detiene con `docker compose down`.

La configuración de ejemplo crea el usuario `weetout_local` con contraseña `local_dev_password`. Son valores solo para desarrollo local; no reutilizarlos en otros entornos. Si cambias `MYSQL_USER` o `MYSQL_PASSWORD` en `.env`, usa los mismos valores en la cadena de conexión de user-secrets.

## Configurar y arrancar la API

Guarda la cadena de conexión y los valores JWT de desarrollo con user-secrets (no en `appsettings*.json`):

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1;Port=3306;Database=weetout;User=weetout_local;Password=local_dev_password;" --project src/EventManagement.API
dotnet user-secrets set "JwtSettings:SecretKey" "local-development-only-key-change-before-use-123456" --project src/EventManagement.API
dotnet user-secrets set "JwtSettings:Issuer" "EventManagementAPI-Local" --project src/EventManagement.API
dotnet user-secrets set "JwtSettings:Audience" "EventManagementClient-Local" --project src/EventManagement.API
dotnet run --project src/EventManagement.API
```

El perfil `http` de `launchSettings.json` establece `ASPNETCORE_ENVIRONMENT=Development`. `appsettings.Development.json` habilita `Database:MigrateOnStartup` y `Program.cs` rechaza esa opción fuera de Development; por eso la API aplicará las migraciones al arrancar localmente.

Comprueba `http://localhost:5111/health/ready` para validar la conexión con MySQL y abre Swagger en `http://localhost:5111/api/swagger`.

## Verificar la instalación

Con la base levantada, comprueba la versión del servidor, el nombre de la base y las migraciones aplicadas:

```powershell
docker compose exec -T db mysql -uweetout_local -plocal_dev_password weetout -e "SELECT DATABASE() AS db_name, VERSION() AS mysql_version; SHOW TABLES; SELECT MigrationId, ProductVersion FROM __EFMigrationsHistory;"
```

El resultado debe incluir `weetout`, MySQL `8.0.36`, las tablas de la API y al menos una fila en `__EFMigrationsHistory`.

Arranca la API con `dotnet run --project src/EventManagement.API` en una terminal y, desde otra, verifica los endpoints y ejecuta las pruebas:

```powershell
Invoke-RestMethod http://localhost:5111/health/ready
curl.exe --fail --silent --show-error -o NUL -w "Swagger HTTP %{http_code}`n" http://localhost:5111/api/swagger/v1/swagger.json
dotnet test EventManagement.sln
```

La respuesta de readiness debe ser `Healthy`, Swagger debe responder HTTP 200 y las pruebas unitarias deben pasar. La prueba MySQL de integración se omite si no se configura `MYSQL_TEST_CONNECTION`.

Para ejecutar también esa prueba sobre una base de datos desechable independiente llamada `weetout_test` (nunca apuntes esta variable a producción), usa las credenciales locales de `.env`:

```powershell
docker compose exec -T db mysql -uroot -plocal_dev_root_password -e "CREATE DATABASE IF NOT EXISTS weetout_test;"
$env:MYSQL_TEST_CONNECTION = "Server=127.0.0.1;Port=3306;Database=weetout_test;User=root;Password=local_dev_root_password;"
dotnet test src/EventManagement.IntegrationTests
Remove-Item Env:MYSQL_TEST_CONNECTION
```

Si cambiaste `MYSQL_ROOT_PASSWORD` en `.env`, actualiza ese valor también en los dos comandos de integración.

## Detener

```powershell
docker compose down
```

Esto detiene y elimina el contenedor, pero conserva el volumen de datos. No uses `docker compose down -v` salvo que quieras borrar explícitamente la base local.

No ejecutes `database/init.sql` para este entorno: es un esquema heredado que crea `event_management_db` y no representa la migración actual. EF Core es la fuente del esquema de `weetout`.
