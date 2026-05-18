namespace EventManagement.Application.Exceptions;

/// <summary>
/// Excepción personalizada de la capa de aplicación.
/// Permite distinguir entre errores de negocio y errores del sistema.
/// </summary>
public class AppException : Exception
{
    public int StatusCode { get; }

    public AppException(string message, int statusCode = 400) : base(message)
    {
        StatusCode = statusCode;
    }

    public static AppException NotFound(string entity, Guid id)
        => new($"{entity} con Id '{id}' no fue encontrado.", 404);

    public static AppException Conflict(string message)
        => new(message, 409);

    public static AppException Unauthorized(string message = "Credenciales inválidas.")
        => new(message, 401);
}
