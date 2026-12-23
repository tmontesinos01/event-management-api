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
- `roles/storage.objectCreator` en el bucket para subir archivos; concede `roles/storage.objectDeleter` solo si la compensación de fallos debe borrar objetos. No concedas lectura al servicio si solo devuelve URLs públicas; añade lectura únicamente si una operación futura la necesita.

Las URLs nuevas de media se construyen como `https://storage.googleapis.com/<bucket>/<object>`. Para mantener ese contrato, el operador del bucket debe aprobar una política de lectura pública. Si la política organizativa impide acceso público, no despliegues con este contrato: habrá que diseñar URLs firmadas/mediación y una migración de clientes por separado. La aplicación no cambia IAM ni ACL.

Las URLs históricas `/uploads/<nombre>` se conservan mediante el rewrite adicional de Hosting y un redirect temporal desde la API al objeto de igual nombre en GCS. Antes del cambio de tráfico, copia los archivos existentes al bucket preservando exactamente su basename. Si los clientes usan un dominio anterior, mantenlo disponible o coordina su redirect/DNS por separado; no se ha modificado DNS. Retira el rewrite/redirect solo cuando los datos y clientes hayan migrado.

## MySQL administrado

Cloud Run admite adjuntar Cloud SQL y exponer `/cloudsql/INSTANCE_CONNECTION_NAME`. Con el proveedor Oracle Connector/NET, configura `Protocol=unix` y el socket como `Server`; alternativamente usa IP privada con Direct VPC egress/conector y TLS según la política de red. La cadena de conexión y la contraseña solo se inyectan desde Secret Manager.

`EnableRetryOnFailure` se combina con transacciones explícitas mediante execution strategy. Dimensiona el pool de conexiones por instancia (`MaximumPoolSize`) junto con `max-instances`, conexiones reservadas de Cloud SQL y escalado concurrente. Fórmula conservadora: `max-instances × pool máximo` debe quedar bajo el límite de conexiones de MySQL, reservando margen para operación y migraciones.

Las migraciones se ejecutan como paso operacional controlado antes de enviar tráfico, con backup y aprobación. No actives migraciones al iniciar réplicas de Cloud Run.

## Cloud Run

- Despliega la imagen con el puerto configurado por `PORT`; el proceso escucha en `0.0.0.0`.
- El servicio acepta invocaciones de Hosting y conserva JWT/roles propios también en la URL directa de Cloud Run. No uses el acceso por URL directa como sustituto de autenticación/autorización.
- Define `max-instances`, CPU/memoria, concurrencia y timeout junto al pool MySQL; Hosting impone su límite de duración de solicitudes.
- Mantén `/health/live` para liveness y `/health/ready` para readiness de base de datos.
- La configuración de CORS vacía no autoriza otros orígenes. Los límites de tasa actuales son por instancia y no son cuotas globales.

## Firebase Hosting

`firebase.json` enruta `/api/**` a `event-management-api` en `us-central1`. Ajusta servicio/región al entorno real aprobado antes de desplegar. Copia `.firebaserc.example` a `.firebaserc` local y asigna el proyecto correcto; el archivo local está ignorado.
