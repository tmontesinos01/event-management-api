using EventManagement.Application.Interfaces;
using EventManagement.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EventManagement.Application;

/// <summary>
/// Extensión para registrar los servicios de la capa de Aplicación en el contenedor de DI.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICategoriaService, CategoriaService>();
        services.AddScoped<IPerfilService, PerfilService>();
        services.AddScoped<IEventoService, EventoService>();
        services.AddScoped<IEventoVoteService, EventoVoteService>();
        services.AddScoped<IUsuarioService, UsuarioService>();

        return services;
    }
}
