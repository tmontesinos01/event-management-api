using EventManagement.API.Middleware;
using EventManagement.Application;
using EventManagement.Infrastructure;
using Microsoft.OpenApi.Models;
using Microsoft.Extensions.FileProviders;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// --- Registrar servicios de cada capa (Clean Architecture) ---
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// --- Controllers ---
builder.Services.AddControllers();

// --- Swagger / OpenAPI con soporte para JWT ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Event Management API",
        Version = "v1",
        Description = "API REST con Clean Architecture, JWT, MySQL y Entity Framework Core.",
        Contact = new OpenApiContact
        {
            Name = "Event Management Team",
            Email = "contacto@eventmanagement.com"
        }
    });

    // Configurar autenticación JWT en Swagger UI
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese el token JWT. Ejemplo: eyJhbGciOi..."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// --- CORS ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// --- Crear tablas automáticamente si no existen (sin archivos de migración) ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EventManagement.Infrastructure.Data.AppDbContext>();
    db.Database.EnsureCreated();
}

// --- Middleware pipeline ---
app.UseDeveloperExceptionPage();

// Endpoint de diagnóstico: visita /swagger-diag para ver el error exacto de Swashbuckle
app.MapGet("/swagger-diag", (IServiceProvider sp) =>
{
    try
    {
        var generator = sp.GetRequiredService<Swashbuckle.AspNetCore.Swagger.ISwaggerProvider>();
        var doc = generator.GetSwagger("v1");
        return Results.Ok(new { status = "OK", openapi = doc.Info.Version, title = doc.Info.Title, pathCount = doc.Paths.Count });
    }
    catch (Exception ex)
    {
        return Results.Ok(new { status = "ERROR", message = ex.Message, stackTrace = ex.StackTrace, inner = ex.InnerException?.Message });
    }
});

// Swagger habilitado en todos los entornos
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("swagger/v1/swagger.json", "Event Management API v1");
    options.RoutePrefix = string.Empty; // Swagger en la raíz (/)
});

app.UseCors("AllowAll");

// --- Archivos estáticos para uploads ---
var uploadPath = builder.Configuration.GetValue<string>("FileStorage:UploadPath");
if (!string.IsNullOrEmpty(uploadPath))
{
    if (!Directory.Exists(uploadPath))
    {
        Directory.CreateDirectory(uploadPath);
    }
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(uploadPath),
        RequestPath = "/uploads"
    });
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
