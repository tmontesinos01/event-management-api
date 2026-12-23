using System.Text;
using System.Security.Claims;
using EventManagement.Application.Interfaces;
using EventManagement.Domain.Interfaces;
using EventManagement.Infrastructure.Data;
using EventManagement.Infrastructure.Repositories;
using EventManagement.Infrastructure.Services;
using EventManagement.Infrastructure.Settings;
using Google.Cloud.Storage.V1;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace EventManagement.Infrastructure;

/// <summary>
/// Extensión para registrar los servicios de la capa de Infraestructura en el contenedor de DI.
/// Incluye: DbContext, Repositorios, Unit of Work, JWT y Autenticación.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Oracle's Connector/NET provider configures without connecting to MySQL at startup.
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no está configurada.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseMySQL(
                connectionString,
                mySqlOptions =>
                {
                    mySqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                    mySqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorNumbersToAdd: null);
                }
            )
        );

        // --- Repositorios y Unit of Work ---
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IPerfilRepository, PerfilRepository>();
        services.AddScoped<ICategoriaRepository, CategoriaRepository>();
        services.AddScoped<IEventoRepository, EventoRepository>();
        services.AddScoped<IEventoImageRepository, EventoImageRepository>();
        services.AddScoped<IEventoVoteRepository, EventoVoteRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // --- JWT Token Service y Password Hasher ---
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();

        var fileStorage = configuration.GetSection("FileStorage").Get<FileStorageSettings>() ?? new FileStorageSettings();
        services.Configure<FileStorageSettings>(configuration.GetSection("FileStorage"));
        if (string.Equals(fileStorage.Provider, "Gcs", StringComparison.OrdinalIgnoreCase))
        {
            var bucket = configuration["CloudStorage:Bucket"];
            if (string.IsNullOrWhiteSpace(bucket))
                throw new InvalidOperationException("CloudStorage:Bucket es obligatorio para el proveedor GCS.");

            services.Configure<CloudStorageSettings>(configuration.GetSection("CloudStorage"));
            services.AddSingleton(_ => StorageClient.Create());
            services.AddScoped<IFileStorageService, GcsFileStorageService>();
        }
        else if (string.Equals(fileStorage.Provider, "Local", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<IFileStorageService, LocalFileStorageService>();
        }
        else
        {
            throw new InvalidOperationException("FileStorage:Provider debe ser Local o Gcs.");
        }


        // --- Autenticación JWT Bearer ---
        var jwtSettings = configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"];
        var issuer = jwtSettings["Issuer"];
        var audience = jwtSettings["Audience"];
        var expirationHours = jwtSettings.GetValue<int?>("ExpirationHours") ?? 24;
        if (string.IsNullOrWhiteSpace(secretKey) || Encoding.UTF8.GetByteCount(secretKey) < 32)
            throw new InvalidOperationException("JwtSettings:SecretKey debe contener al menos 32 bytes y configurarse externamente.");
        if (string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(audience) || expirationHours <= 0)
            throw new InvalidOperationException("La configuración de issuer, audience y expiración JWT debe ser válida.");

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = issuer,
                ValidAudience = audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ClockSkew = TimeSpan.Zero // Sin tolerancia de reloj
            };
            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async context =>
                {
                    if (!int.TryParse(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
                    {
                        context.Fail("Invalid subject.");
                        return;
                    }

                    var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                    var account = await db.Usuarios
                        .Where(user => user.Id == userId)
                        .Select(user => new { user.Activo, Role = user.Perfil.Nombre })
                        .SingleOrDefaultAsync(context.HttpContext.RequestAborted);

                    if (account == null || !account.Activo)
                    {
                        context.Fail("Account is unavailable.");
                        return;
                    }

                    if (context.Principal?.Identity is ClaimsIdentity identity)
                    {
                        foreach (var roleClaim in identity.FindAll(ClaimTypes.Role).ToArray())
                            identity.RemoveClaim(roleClaim);
                        identity.AddClaim(new Claim(ClaimTypes.Role, account.Role));
                    }
                }
            };
        });

        services.AddAuthorization();

        return services;
    }
}
