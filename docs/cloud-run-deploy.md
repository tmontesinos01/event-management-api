# Cloud Run, Cloud SQL y Cloud Storage

Este documento prepara la configuración; no crea recursos ni aplica IAM, DNS, cambios de facturación o despliegues.

## Configuración de runtime

Proporciona valores por entorno, nunca en la imagen:

- `ConnectionStrings__DefaultConnection`: cadena para MySQL gestionado. Cloud SQL para MySQL 8+ es la ruta recomendada.
- `JwtSettings__SecretKey`, `JwtSettings__Issuer`, `JwtSettings__Audience`, `JwtSettings__ExpirationHours`: Secret Manager para la clave; las propiedades restantes se configuran como valores de entorno.
- `FileStorage__Provider=Gcs`, `CloudStorage__Bucket=<bucket>` y `FileStorage__MaxFileSizeBytes=5242880`.
- `Cors__AllowedOrigins__0` y siguientes solo si clientes de navegador llaman directamente a la URL de Cloud Run. Firebase Hosting en el mismo origen no necesita CORS.
- `Database__MigrateOnStartup=false` en todos los entornos desplegados.

Monta los secretos desde Secret Manager usando la identidad de ejecución. No guardes service-account keys en variables planas, Firebase, GitHub Actions, Docker build args ni archivos de configuración.

## Identidad y permisos

Usa una cuenta de servicio dedicada a Cloud Run con mínimo privilegio:

- `roles/cloudsql.client` para conectividad gestionada con Cloud SQL.
- `roles/secretmanager.secretAccessor` únicamente sobre las versiones necesarias.
- En el bucket elegido: `storage.objects.create` para subir y `storage.objects.delete` para compensar un fallo de MySQL. Un rol personalizado con esos permisos evita conceder listado, lectura o administración. Con solo creación, la subida puede funcionar pero los fallos de registro pueden dejar huérfanos.

`StorageClient.Create()` usa Application Default Credentials (ADC): en Cloud Run usa la identidad de ejecución, sin claves descargadas. Para una prueba local autorizada, monta un archivo ADC externo al repositorio en modo solo lectura mediante un override local de Compose y configura `GOOGLE_APPLICATION_CREDENTIALS` dentro del servicio `api` con la ruta montada, legible por el UID no root. No incluyas credenciales en el contexto de build.

Las URLs nuevas son `https://storage.googleapis.com/<bucket>/<object>`: no son URLs firmadas. Una descarga anónima necesita lectura de objetos ya autorizada para ese público; los permisos de la API no se transfieren al cliente. Un bucket privado bloquea este flujo. No cambies IAM para sortearlo. Antes de activar GCS en ese caso, implementa una URL estable de la API en los mismos campos que, según la autorización de lectura acordada, entregue los bytes o redirija a una URL firmada breve. No persistas enlaces caducables; mantén las rutas históricas y prueba los clientes antes de cambiar de proveedor.

Las URLs históricas `/uploads/<nombre>` se conservan mediante el rewrite adicional de Hosting y un redirect temporal desde la API al objeto de igual nombre en GCS. Antes del cambio de tráfico, copia los archivos existentes al bucket preservando exactamente su basename. Si los clientes usan un dominio anterior, mantenlo disponible o coordina su redirect/DNS por separado; no se ha modificado DNS. Retira el rewrite/redirect solo cuando los datos y clientes hayan migrado.

### Borrado y reconciliación (ambos proveedores)

El borrado de evento es lógico: se oculta y no acepta nuevas subidas, pero se conservan `EventoImages` y los archivos. Una URL ya conocida sigue siendo legible si el almacenamiento lo permite. El borrado físico de una fila tampoco elimina bytes en storage.

Si falla el registro en MySQL, la API intenta eliminar solo el objeto recién creado, incluso si el cliente ya se desconectó. No hay transacción distribuida: una interrupción o un fallo de compensación puede dejar archivos sin fila; un commit de resultado incierto también puede dejar una URL sin archivo. Compara en modo lectura `EventoImages.Url` (incluidos eventos desactivados) con el inventario del volumen o bucket, excluye subidas recientes, revisa backups y registra discrepancias. No borres objetos ni volúmenes automáticamente; cualquier reparación requiere revisión y autorización.

## MySQL administrado

Cloud Run admite adjuntar Cloud SQL y exponer `/cloudsql/INSTANCE_CONNECTION_NAME`. Con el proveedor Oracle Connector/NET, configura `Protocol=unix` y el socket como `Server`; alternativamente usa IP privada con Direct VPC egress/conector y TLS según la política de red. La cadena de conexión y la contraseña solo se inyectan desde Secret Manager.

`EnableRetryOnFailure` se combina con transacciones explícitas mediante execution strategy. Dimensiona el pool de conexiones por instancia (`MaximumPoolSize`) junto con `max-instances`, conexiones reservadas de Cloud SQL y escalado concurrente. Fórmula conservadora: `max-instances × pool máximo` debe quedar bajo el límite de conexiones de MySQL, reservando margen para operación y migraciones.

Las migraciones se ejecutan como paso operacional controlado antes de enviar tráfico, con backup y aprobación. No actives migraciones al iniciar réplicas de Cloud Run.

### Verificar y preparar la instancia `pilipoint`

Para este entorno, el proyecto es `weetout-ec162`, la instancia Cloud SQL es `weetout-ec162:southamerica-east1:pilipoint`, la región de Cloud Run es `southamerica-east1` y la base de datos MySQL es `weetout`. El nombre de la instancia no es el nombre de la base.

Antes de conectar, confirma que la instancia esté disponible, que la base `weetout` exista y que el usuario MySQL tenga permisos sobre ella. Habilitar APIs o cambiar IAM afecta al proyecto y puede requerir facturación y aprobación:

```powershell
$PROJECT_ID = "weetout-ec162"
$REGION = "southamerica-east1"
$INSTANCE_CONNECTION_NAME = "${PROJECT_ID}:${REGION}:pilipoint"

gcloud services enable run.googleapis.com cloudbuild.googleapis.com artifactregistry.googleapis.com sqladmin.googleapis.com secretmanager.googleapis.com --project $PROJECT_ID
```

La cuenta de servicio de Cloud Run necesita `roles/cloudsql.client` en el proyecto y acceso `roles/secretmanager.secretAccessor` limitado a los secretos que usa. No concedas esos roles a una cuenta personal ni incluyas contraseñas en comandos, archivos o Git.

La cadena `ConnectionStrings__DefaultConnection` que se inyecta al runtime debe apuntar al socket que Cloud Run monta para la instancia. Guarda la cadena completa como secreto; este es solo un ejemplo de formato, no un valor para copiar con credenciales reales:

```text
Protocol=unix;Server=/cloudsql/weetout-ec162:southamerica-east1:pilipoint;Database=weetout;User ID=<DB_USER>;Password=<DB_PASSWORD>;
```

En Secret Manager crea `cloudsql-weetout-runtime-connection` con esa cadena y `eventmanagement-jwt-key` con una clave aleatoria de al menos 32 bytes. Crea los secretos desde la consola de Secret Manager o un canal seguro aprobado; no pases valores secretos como argumentos de comandos. Concede a la cuenta de Cloud Run acceso únicamente a estos secretos.

El servicio también necesita los secretos/configuración JWT indicados arriba. Un despliegue de prueba puede usar el proveedor `Local` de archivos; no activa Cloud Storage. Mantén las migraciones de inicio desactivadas:

```powershell
$SERVICE = "event-management-api"
$RUN_SERVICE_ACCOUNT = "<CUENTA_DE_SERVICIO_CLOUD_RUN>"

gcloud run deploy $SERVICE `
  --source . `
  --project $PROJECT_ID `
  --region $REGION `
  --add-cloudsql-instances $INSTANCE_CONNECTION_NAME `
  --service-account $RUN_SERVICE_ACCOUNT `
  --set-secrets "ConnectionStrings__DefaultConnection=cloudsql-weetout-runtime-connection:latest,JwtSettings__SecretKey=eventmanagement-jwt-key:latest" `
  --set-env-vars "JwtSettings__Issuer=EventManagementAPI,JwtSettings__Audience=EventManagementClient,Database__MigrateOnStartup=false,FileStorage__Provider=Local"
```

Reemplaza el nombre de la cuenta de servicio y los nombres de secretos si son distintos; crea primero esos secretos en Secret Manager. No habilites invocaciones anónimas solo para probar. Con permisos `run.invoker`, abre un proxy autenticado:

```powershell
gcloud run services proxy $SERVICE --project $PROJECT_ID --region $REGION
```

En otra terminal:

```powershell
Invoke-RestMethod http://localhost:8080/health/ready
```

La respuesta esperada es HTTP 200 y `Healthy`. Este endpoint comprueba que MySQL acepta la conexión, no que existan las tablas. Si falla, revisa región/nombre de instancia, el socket en la cadena, permisos Cloud SQL/Secret Manager y los logs de la revisión antes de cambiar configuración.

### Aplicar la migración inicial a `weetout`

La base remota se reporta vacía. Vuelve a comprobarlo justo antes de escribir. No ejecutes la migración si hay tablas o datos inesperados; compara y respalda primero. La migración `InitialCreate` crea las tablas de la API y agrega los perfiles `Usuario` y `Admin`. Su método `Down` elimina esas tablas y no debe usarse como rollback automatizado.

Para aplicar la migración por conexión directa desde la raíz del repositorio, agrega en Cloud SQL > `pilipoint` > Connections > Networking la IP pública de salida de este equipo con máscara `/32` en Authorized networks. `35.198.27.81` es la IP pública de la instancia, no la IP del equipo que debes autorizar. Usa una red confiable y quita la autorización cuando termines. La instancia exige TLS.

Comprueba primero la base. `--password` solicita la clave sin ponerla en el historial de comandos:

```powershell
$DB_USER = "<USUARIO_MYSQL>"
mysql --host 35.198.27.81 --port 3306 --user $DB_USER --password --ssl-mode=REQUIRED --database weetout --execute "SELECT DATABASE() AS db_name; SHOW TABLES;"
```

`SHOW TABLES` debe estar vacío antes de continuar. En Secret Manager, crea `cloudsql-weetout-migration-connection` con la cadena TCP directa (incluye usuario y contraseña asignados en Cloud SQL); limita el acceso al operador de migración. Esta cadena es solo para la migración local y no reemplaza la conexión por socket de Cloud Run:

```text
Server=35.198.27.81;Port=3306;Database=weetout;User ID=<DB_USER>;Password=<DB_PASSWORD>;SslMode=Required;
```

Cárgala solo en la variable de entorno del proceso y bórrala al terminar:

```powershell
$PROJECT_ID = "weetout-ec162"
dotnet tool restore
$migrationConnection = gcloud secrets versions access latest --secret="cloudsql-weetout-migration-connection" --project=$PROJECT_ID
if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($migrationConnection)) {
  throw "No se pudo obtener la cadena de conexión de migración."
}
$env:ConnectionStrings__DefaultConnection = $migrationConnection
Remove-Variable migrationConnection
try {
  dotnet ef database update --project src/EventManagement.Infrastructure/EventManagement.Infrastructure.csproj --startup-project src/EventManagement.API/EventManagement.API.csproj
  if ($LASTEXITCODE -ne 0) { throw "La migración EF Core falló." }
}
finally {
  Remove-Item Env:ConnectionStrings__DefaultConnection -ErrorAction SilentlyContinue
}
```

La identidad que obtiene el secreto necesita acceso a ese secreto; el usuario de base necesita permisos DDL para aplicar la migración. Después, verifica por conexión directa con TLS:

```powershell
mysql --host 35.198.27.81 --port 3306 --user $DB_USER --password --ssl-mode=REQUIRED --database weetout --execute "SELECT DATABASE() AS db_name; SHOW TABLES; SELECT MigrationId, ProductVersion FROM __EFMigrationsHistory; SELECT Id, Nombre FROM Perfiles ORDER BY Id;"
```

Confirma las seis tablas de la API, la fila `InitialCreate` en `__EFMigrationsHistory` y los perfiles iniciales. Luego vuelve a comprobar `/health/ready` en Cloud Run. No configures `Database__MigrateOnStartup=true` en Cloud Run ni ejecutes migraciones concurrentemente desde cada instancia.

## Cloud Run

- Despliega la imagen con el puerto configurado por `PORT`; el proceso escucha en `0.0.0.0`.
- El servicio acepta invocaciones de Hosting y conserva JWT/roles propios también en la URL directa de Cloud Run. No uses el acceso por URL directa como sustituto de autenticación/autorización.
- Define `max-instances`, CPU/memoria, concurrencia y timeout junto al pool MySQL; Hosting impone su límite de duración de solicitudes.
- Mantén `/health/live` para liveness y `/health/ready` para readiness de base de datos.
- La configuración de CORS vacía no autoriza otros orígenes. Los límites de tasa actuales son por instancia y no son cuotas globales.

## Firebase Hosting

`firebase.json` enruta `/api/**` a `event-management-api` en `us-central1`. Ajusta servicio/región al entorno real aprobado antes de desplegar. Copia `.firebaserc.example` a `.firebaserc` local y asigna el proyecto correcto; el archivo local está ignorado.
