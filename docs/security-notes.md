# Configuración segura

No se guardan credenciales, claves JWT ni nombres de bucket reales en Git. Para desarrollo, configura `ConnectionStrings:DefaultConnection` y `JwtSettings:SecretKey` con `dotnet user-secrets` o variables de entorno (`ConnectionStrings__DefaultConnection`, `JwtSettings__SecretKey`). En Cloud Run, usa Secret Manager y la identidad de servicio; no añadas secretos a la imagen ni a Firebase Hosting.

La plantilla `src/EventManagement.API/appsettings.Template.json` enumera las claves esperadas. `appsettings.json` y `appsettings.Development.json` solo deben contener valores no sensibles.

## Valores que requieren evaluación y rotación antes de publicar

- Credenciales de MySQL que estuvieron en archivos de configuración versionados.
- Claves JWT de desarrollo/producción que estuvieron en archivos de configuración versionados.
- Revisa además si el valor de `FileStorage:BaseUrl` apuntaba a un endpoint controlado y si debe cambiarse al publicar.

No se muestran aquí los valores. Retirar secretos del árbol actual no elimina copias del historial de Git. No se ha reescrito el historial ni se ha intentado rotar credenciales; la rotación requiere autorización y coordinación del servicio que las consume.

La migración inicial crea los perfiles `Usuario` y `Admin`, pero no un usuario administrador con credenciales predeterminadas. Provisiona el primer administrador mediante un procedimiento operativo aprobado después del registro, asignando el perfil por ID consultado en la base y conservando una auditoría; no habilites una ruta pública de autoasignación de roles.

La validación JWT comprueba en MySQL que la cuenta siga activa y refresca su rol en cada petición autenticada. Esto invalida accesos tras desactivar cuentas o cambiar roles, a cambio de una lectura adicional por petición; monitoriza la carga y el pool al dimensionar Cloud Run.
