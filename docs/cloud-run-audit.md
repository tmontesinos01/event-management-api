# Auditoría de despliegue en Cloud Run

Fecha: 2026-12-25. Proyecto: `weetout-ec162`. Se hizo con comandos de solo lectura y revisión de código: no se desplegó ni se cambió ningún recurso. El estado puede haber cambiado desde entonces.

**Conclusión: todavía no está listo para desplegar**, pero la base de datos ya está en marcha.

## Estado encontrado

| Recurso | Estado |
|---|---|
| Facturación, Cloud SQL `pilipoint` (MySQL 8.4), base `weetout` | Listos; las tablas ya existen y hay 1 evento |
| Backups y protección contra borrado | Activados |
| APIs de Cloud Run y Artifact Registry | Desactivadas (Cloud Build tampoco figura activada) |
| Bucket de archivos | No existe |
| Cuenta de servicio propia | No existe |
| Secretos | Solo el de migración; faltan conexión de runtime y clave JWT |

## Problemas a resolver

1. **Archivos:** en Cloud Run, el almacenamiento `Local` se pierde al reiniciar la instancia. Hay que usar `Gcs`.
2. **Una imagen de la base real está solo en un volumen local:** se subió por el contenedor del puerto 5112 (`compose.cloud.yaml`). Hay que copiarla al bucket.
3. **Límite de peticiones:** según el código (no probado en Cloud Run), todos los usuarios compartirían el mismo cupo, por ejemplo 10 intentos de login por minuto en total. Se corrige con `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`.
4. **Acceso público:** el comando de `cloud-run-deploy.md` no incluye `--allow-unauthenticated`, así que la app no podría llamar a la API. El JWT sigue protegiendo las rutas privadas.
5. **Región:** `firebase.json` apunta a `us-central1`, y la base está en `southamerica-east1`.
6. **Código sin commitear:** los últimos cambios (media, eventos por usuario, fechas en UTC) no están en GitHub ni pasaron por CI.
7. **Costo:** la instancia SQL tiene 8 vCPU y 32 GB. Parece muy grande para este uso; revisarla (achicarla la reinicia).

## Decisiones previas

- **¿Los archivos pueden ser públicos?** Si no, hay que programar URLs firmadas antes de desplegar.
- **¿El front llama directo a Cloud Run o pasa por Firebase Hosting?** Si llama directo desde un navegador, falta `Cors__AllowedOrigins__0`. Si usa Hosting, hay que cambiar la región en `firebase.json`.

## Pasos (PowerShell, desde la raíz del repo)

### 1. Commit y push

Esperar que CI pase.

### 2. APIs, bucket y cuenta de servicio

```powershell
$P="weetout-ec162"; $R="southamerica-east1"; $B="$P-media"
$SA="events-api@$P.iam.gserviceaccount.com"
gcloud services enable run.googleapis.com cloudbuild.googleapis.com artifactregistry.googleapis.com --project $P
gcloud storage buckets create "gs://$B" --project $P --location $R --uniform-bucket-level-access
gcloud iam service-accounts create events-api --project $P
gcloud projects add-iam-policy-binding $P --member "serviceAccount:$SA" --role roles/cloudsql.client
gcloud iam roles create mediaWriter --project $P --permissions "storage.objects.create,storage.objects.delete"
gcloud storage buckets add-iam-policy-binding "gs://$B" --member "serviceAccount:$SA" --role "projects/$P/roles/mediaWriter"
# Hace públicos los archivos: cualquiera con la URL puede verlos
gcloud storage buckets add-iam-policy-binding "gs://$B" --member allUsers --role roles/storage.objectViewer
```

### 3. Usuario de base y secretos

- Crear por SQL un usuario solo para la API, con `SELECT, INSERT, UPDATE, DELETE` sobre `weetout`.
- En la consola de Secret Manager, crear `cloudsql-weetout-runtime-connection`:
  `Protocol=unix;Server=/cloudsql/weetout-ec162:southamerica-east1:pilipoint;Database=weetout;User ID=<usuario>;Password=<clave>;Maximum Pool Size=10;`
- Crear `eventmanagement-jwt-key` con al menos 32 bytes aleatorios.
- Dar a la cuenta de servicio el rol `roles/secretmanager.secretAccessor` solo sobre esos dos secretos.

### 4. Copiar la imagen existente

```powershell
docker cp event-management-cloud-api-1:/app/uploads/. .\tmp-media
gcloud storage cp .\tmp-media\* "gs://$B/"
```

### 5. Desplegar

```powershell
gcloud run deploy event-management-api --source . --project $P --region $R `
  --service-account $SA --allow-unauthenticated --max-instances 3 --memory 512Mi `
  --add-cloudsql-instances "${P}:${R}:pilipoint" `
  --set-secrets "ConnectionStrings__DefaultConnection=cloudsql-weetout-runtime-connection:latest,JwtSettings__SecretKey=eventmanagement-jwt-key:latest" `
  --set-env-vars "JwtSettings__Issuer=EventManagementAPI,JwtSettings__Audience=EventManagementClient,FileStorage__Provider=Gcs,CloudStorage__Bucket=$B,Database__MigrateOnStartup=false,ASPNETCORE_FORWARDEDHEADERS_ENABLED=true"
```

No hace falta migrar: los últimos cambios no tocan el esquema.

### 6. Verificar

- `/health/ready` responde 200.
- Login, subir y quitar una imagen, y ver la imagen anterior.
- Apuntar el front a la nueva URL y dejar de subir archivos por el puerto 5112.
