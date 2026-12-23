# Respaldo y recuperación de MySQL

Este procedimiento es una guía. No se ha conectado a ninguna base ni ejecutado comandos contra una base real. Antes de usarlo, identifica el entorno, el propietario de los datos, la ventana de mantenimiento, el motor/versión y el destino cifrado del respaldo.

## Antes de migrar

1. Confirma con el propietario si hay datos y archivos que deban conservarse. No infieras que una base vacía existe porque el repositorio solo contenga scripts.
2. Obtén aprobación explícita para el entorno y la operación. No ejecutes `database update`, `EnsureCreated`, importaciones ni `DROP` en producción desde la aplicación.
3. Respalda la base completa usando credenciales fuera de la línea de comandos y almacena el dump cifrado en un destino con acceso restringido. Por ejemplo, usa un archivo de opciones MySQL con permisos privados en una máquina de operación autorizada:

   ```sh
   mysqldump --defaults-extra-file=/secure/path/mysql-client.cnf \
     --single-transaction --routines --triggers --events \
     --databases event_management_db > /secure/path/event_management_db.sql
   ```

   La ruta, el nombre de base y el destino son ejemplos; no guardes el archivo de opciones, el dump ni credenciales en el repositorio.
4. Registra tamaño, fecha, checksum y versión del servidor; revisa que el dump sea legible sin publicar sus contenidos.
5. Restaura primero en una instancia aislada no productiva, valida esquema y conteos de filas esenciales y prueba la aplicación contra esa copia.
6. Para Cloud SQL, configura y verifica backups administrados y recuperación a un punto en el tiempo según las capacidades/coste aprobados del servicio. Un backup no sustituye una prueba de restauración.

## Camino A: base vacía

Crear una base de pruebas aislada, aplicar el script EF generado/revisado o `dotnet ef database update` explícitamente en ese entorno, y verificar historial de migraciones, claves, índices y datos iniciales. `database/schema.sql` es un script de una sola aplicación desde cero, no un script idempotente. El generador idempotente del proveedor Oracle produce bloques `IF ... BEGIN` que no son sintaxis MySQL válida; no uses `--idempotent` con este proveedor hasta que el proveedor genere un script compatible. No ejecutar automáticamente migraciones al arrancar Cloud Run.

## Camino B: base existente

Primero conserva un respaldo restaurable y compara el esquema real con el modelo y `__EFMigrationsHistory`. Si la base fue creada con `EnsureCreated`, no asumas que el historial de migraciones existe. Preparar un plan de adopción o migración incremental con SQL revisado, ensayarlo sobre una copia fiel y validar datos/filas antes de la ventana aprobada. Comprueba duplicados de email/nombre/voto y valores que excedan las nuevas longitudes antes de añadir índices o acotar columnas. La nueva FK del evento usa `CreatedBy` como propietario canónico; compara el antiguo `CreatorId` y resuelve discrepancias con el propietario de datos. Los IDs seed `1/2` para roles solo se usan en una base vacía; en una base existente, mapéalos por nombre. No marques migraciones como aplicadas ni uses `baseline` sin verificar que cada objeto coincide. La migración histórica del repositorio elimina `Products` y `Users`; no debe ejecutarse como método de adopción.

## Restaurar

1. Detén o aísla escritores de la aplicación.
2. Selecciona explícitamente la instancia destino aprobada y restaura desde el respaldo verificado usando credenciales seguras.
3. Comprueba integridad referencial, conteos acordados, historial de migración y acceso de lectura/escritura de la aplicación.
4. Reanuda tráfico solo tras aprobación y validación funcional.

La reversión de una revisión de Cloud Run no revierte datos. La restauración de base de datos es una operación separada, con potencial pérdida de escrituras posteriores al punto restaurado.
