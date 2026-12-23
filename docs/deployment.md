# Guía de staging, publicación y recuperación

Los pasos cloud son una guía y requieren autorización específica antes de ejecutarse. CI no despliega ni crea recursos.

## Staging

1. Confirma un proyecto Firebase/GCP, región, presupuesto y servicios gestionados ya aprobados.
2. Provisiona Cloud SQL MySQL, bucket, identidad de servicio, Secret Manager y conectividad según `cloud-run-deploy.md`; no reutilices secretos de producción.
3. Restaura una copia de staging y ensaya por separado el camino de base vacía o el plan de adopción de esquema existente. Genera/revisa `database/schema.sql`; no ejecutes las migraciones históricas destructivas.
4. Crea una primera cuenta, asigna el rol Admin con un proceso operacional aprobado, y prueba login y autorización.
5. Ejecuta tests unitarios y de integración contra MySQL de pruebas; construye la imagen reproducible y verifica `/health/live`, `/health/ready`, JWT, límites y CORS.
6. Verifica subida de imagen y audio, URLs, lectura del bucket y limpieza al fallar la escritura en MySQL.
7. Copia al bucket los archivos antiguos conservando el nombre de objeto y valida redirects `/uploads/**` antes de mover tráfico. Mantén el hostname antiguo o su redirect durante la transición.
8. Prueba Hosting `/api/**` y la URL directa de Cloud Run: ambos deben respetar autenticación/autorización. Confirma persistencia al desplegar una revisión nueva y con múltiples instancias.

## Publicación

- Requiere aprobación explícita separada para cambios de IAM, recursos facturables, DNS, rotación y despliegue.
- Haz backup y restaura en staging antes de cambios de esquema. Ejecuta la migración aprobada una sola vez como operación controlada, nunca desde cada instancia HTTP.
- Publica primero una revisión de Cloud Run sin cambiar tráfico; verifica salud, auth, DB y Storage; después cambia tráfico de forma gradual.
- Firebase Hosting se publica después de verificar la revisión destino, el rewrites y los tiempos de respuesta.

## Rollback y recuperación

- **Aplicación:** devuelve el tráfico a una revisión compatible con el esquema vigente. El rollback de Hosting/Cloud Run no revierte escrituras ni esquema.
- **Base de datos:** no ejecutes `Down` automáticamente. Si hace falta recuperar datos, detén escritores, elige un backup/PITR aprobado, restaura en instancia objetivo, valida integridad y coordina pérdida/replay de escrituras.
- **Archivos:** registra objetos huérfanos para reconciliación; la compensación de subida elimina objetos si falla el registro DB, pero una interrupción durante compensación requiere limpieza operativa.
- Nunca confundas rollback binario con restauración de base. Sigue `backup-restore.md` y registra punto de recuperación, responsables y validaciones.
