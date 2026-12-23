using System.Net;
using System.Text.Json;
using EventManagement.Application.Exceptions;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace EventManagement.API.Middleware;

/// <summary>
/// Middleware global de manejo de excepciones.
/// Captura AppException y excepciones no controladas, retornando respuestas JSON consistentes.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (AppException ex)
        {
            _logger.LogWarning("Request rejected with status {StatusCode}; trace {TraceId}",
                ex.StatusCode, context.TraceIdentifier);
            await HandleExceptionAsync(context, ex.StatusCode, ex.Message);
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { Number: 1062 })
        {
            _logger.LogWarning("Unique constraint rejected a write; trace {TraceId}", context.TraceIdentifier);
            await HandleExceptionAsync(context, (int)HttpStatusCode.Conflict,
                "Ya existe un registro con los mismos datos únicos.");
        }
        catch (Exception ex)
        {
            _logger.LogError("Unhandled exception type {ExceptionType}; trace {TraceId}",
                ex.GetType().Name, context.TraceIdentifier);
            await HandleExceptionAsync(context, (int)HttpStatusCode.InternalServerError,
                "Ocurrió un error interno en el servidor.");
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, int statusCode, string message)
    {
        if (context.Response.HasStarted)
            return;

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var response = new
        {
            status = statusCode,
            message,
            timestamp = DateTime.UtcNow
        };

        var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(jsonResponse);
    }
}
