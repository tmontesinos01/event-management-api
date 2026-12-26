# Desarrollo local con Docker

La API usa MySQL mediante Entity Framework Core. Este entorno levanta MySQL 8.0.36 en Docker y crea la base `weetout`; las migraciones actuales generan el esquema al iniciar la API en `Development`.

## Cambios incluidos

- `compose.yaml` levanta MySQL 8.0.36, publica el puerto local 3306 y persiste los datos en el volumen `weetout_mysql_data`.
- Las migraciones EF Core crean el esquema; `database/init.sql` no se usa porque corresponde a un esquema anterior y crea otra base.
- `Database:MigrateOnStartup` está activado solo en `Development`. La aplicación rechaza esa opción en otros entornos.
- La API en Compose usa variables de entorno; fuera de Docker usa user-secrets.

## API y MySQL en Docker

Desde la raíz, conserva el `.env` existente (si no existe, copia `.env.example`). Configura allí o exporta `JwtSettings__SecretKey` con un secreto aleatorio de al menos 32 bytes. No cambies las credenciales MySQL de un volumen inicializado: las variables de la imagen MySQL solo crean usuarios en una base nueva.

```powershell
docker compose config --quiet
docker compose up -d --build
docker compose ps
Invoke-RestMethod http://localhost:5111/health/ready
docker compose exec api id
```

La API espera a que `db` esté sano y conecta a `db:3306`; `MYSQL_PORT` es el puerto del host. `API_PORT` cambia el puerto local de la API (5111 por defecto). Para aislar una prueba, usa otro `COMPOSE_PROJECT_NAME` y puertos libres para ambos servicios. No apuntes las migraciones de desarrollo a un esquema heredado sin revisar.

`FileStorage__Provider=Local` es el valor por defecto. El volumen `weetout_uploads` se monta en `/app/uploads`, escribible por el UID no root de la imagen. `FileStorage__MaxFileSizeBytes` limita cada archivo (5242880 por defecto). Las URLs siguen siendo `/uploads/<nombre>`. El volumen nuevo empieza vacío: no importa archivos del host ni modifica otros volúmenes. Si reutilizas almacenamiento con permisos incompatibles, revisa propietario, permisos y backup antes de corregirlos; no lo reinicialices.

Para probar con un evento de prueba propio y su JWT (o uno de administrador):

```powershell
$api = "http://localhost:5111"
curl.exe --fail -H "Authorization: Bearer $token" -F "File=@foto.png;type=image/png" "$api/api/eventos/$id/upload-media"
curl.exe --fail -H "Authorization: Bearer $token" -F "File=@voz.wav;type=audio/wav" "$api/api/eventos/$id/upload-media"
Invoke-RestMethod "$api/api/eventos/obtener/$id"
```

Comprueba `url`, `mediaType` (`image` o `audio`) y las mismas URLs en `imageUrls` y `audioUrls`. Descarga ambas desde `$api` y compara los bytes antes y después de reiniciar la API. El endpoint admite JPEG, PNG, WebP, GIF, MP3, MP4 de audio, WAV y Ogg según MIME y cabecera; `upload-image` sigue siendo un alias. Para GCS y el ciclo de vida de los archivos consulta [la guía de almacenamiento cloud](cloud-run-deploy.md#identidad-y-permisos).

## Docker Desktop con Cloud SQL (IAM)

Usa `compose.cloud.yaml` **por separado**, no como override de `compose.yaml`. Este proyecto levanta la API en `127.0.0.1:5112` y conecta a la base real `weetout` de `pilipoint`. No levanta MySQL local ni requiere el proxy de Windows. Docker resuelve `cloud-sql-proxy:3308` dentro del proyecto y no publica ese puerto en el host.

Necesitas Docker Desktop con contenedores Linux, la clave JWT local de al menos 32 bytes y credenciales ADC de la cuenta IAM correspondiente a `montesinost81`. Si ya completaste `gcloud auth application-default login` con esa cuenta, reutiliza las credenciales. Solo el proxy monta el archivo ADC externo en modo lectura: no lo copies al repositorio ni a la imagen. La identidad necesita permiso de conexión e inicio de sesión en Cloud SQL; la red debe permitir salida TCP a 443 y 3307.

En PowerShell, desde la raíz:

```powershell
$env:CLOUDSQL_ADC_PATH = (Resolve-Path "$env:APPDATA\gcloud\application_default_credentials.json" -ErrorAction Stop).Path
docker compose -f compose.cloud.yaml config --quiet
docker compose -f compose.cloud.yaml up -d --build
Invoke-RestMethod http://127.0.0.1:5112/health/ready
```

Espera `Healthy`. Si la API todavía está iniciando, repite la consulta. Un contenedor en ejecución no confirma autenticación: `/health/ready` comprueba la conexión del proveedor .NET, no las tablas ni los permisos de escritura. Si falla, consulta `docker compose -f compose.cloud.yaml logs --tail=60 api cloud-sql-proxy`. Ante errores de credenciales, revisa que Docker pueda montar el archivo y que el usuario del proxy pueda leerlo; ante errores IAM, verifica la identidad ADC. No muestres el contenido del archivo.

**No es una base de pruebas.** Las migraciones al inicio están desactivadas, pero los endpoints normales sí pueden modificar datos remotos. Evita las pruebas de subida de la sección local: guardarían referencias en Cloud SQL a archivos que solo existen en este volumen de Docker Desktop. Para detener únicamente el proyecto cloud, conservando el volumen:

```powershell
docker compose -f compose.cloud.yaml down
```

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

## Alternativa: ejecutar la API fuera de Docker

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
