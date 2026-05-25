using EventManagement.API.Middleware;
using EventManagement.Application;
using EventManagement.Infrastructure;
using Microsoft.OpenApi.Models;
using Microsoft.Extensions.FileProviders;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- Servicios Clean Architecture ---
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// --- Controllers ---
builder.Services.AddControllers();


// --- Routing en minúsculas ---
builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true;
});
// --- Swagger / OpenAPI ---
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

    // JWT en Swagger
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

// --- DEV ONLY middleware ---
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// --- DB auto create (ojo en producción real esto no es ideal) ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EventManagement.Infrastructure.Data.AppDbContext>();
    db.Database.EnsureCreated();
}

// --- Swagger (ACTIVO EN TODOS LOS ENTORNOS) ---
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Event Management API v1");

    // Swagger en la raíz del sitio:
    // http://tu-ip:5000/
    options.RoutePrefix = "swagger";
});

// --- Middleware pipeline ---
app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

// --- Archivos estáticos (uploads) ---
var uploadPath = builder.Configuration.GetValue<string>("FileStorage:UploadPath");

if (!string.IsNullOrEmpty(uploadPath))
{
    if (!Directory.Exists(uploadPath))
        Directory.CreateDirectory(uploadPath);

    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(uploadPath),
        RequestPath = "/uploads"
    });
}

app.MapControllers();

app.Run();