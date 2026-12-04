using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using PruebaTecnica.Api.Converters;
using PruebaTecnica.Api.Handlers;
using PruebaTecnica.Api.Models;
using PruebaTecnica.Application.Interfaces;
using PruebaTecnica.Application.Services;
using PruebaTecnica.Domain.Enums;
using PruebaTecnica.Infrastructure;
using PruebaTecnica.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new MonedaJsonConverter()))
    .ConfigureApiBehaviorOptions(o =>
    {
        // Los errores de formato del JSON o de los parámetros salen con el mismo formato que el resto.
        o.InvalidModelStateResponseFactory = context =>
            new BadRequestObjectResult(new ErrorResponse(ErroresDeValidacion.Resumir(context.ModelState)));
    });

// Manejo centralizado de excepciones (excepciones de negocio -> 400, fuente externa caída -> 503, otras -> 500)
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Gestión Financiera Personal API",
        Version = "v1",
        Description = "Registro y consulta de ingresos, tipo de cambio USD/BOB y balance consolidado por período y moneda."
    });

    // Comentarios XML de la API y de los DTO (descripciones y ejemplos)
    foreach (var archivoXml in Directory.GetFiles(AppContext.BaseDirectory, "PruebaTecnica.*.xml"))
        options.IncludeXmlComments(archivoXml);

    // La moneda se documenta como texto con sus valores permitidos
    options.MapType<Moneda>(() => new OpenApiSchema
    {
        Type = "string",
        Enum = new List<IOpenApiAny> { new OpenApiString("Bolivianos"), new OpenApiString("Dolares") },
        Example = new OpenApiString("Bolivianos"),
        Description = "Moneda. También se aceptan los códigos BOB y USD."
    });
});

builder.Services.AddScoped<IIngresoService, IngresoService>();
builder.Services.AddScoped<ITipoCambioService, TipoCambioService>();
builder.Services.AddScoped<IBalanceService, BalanceService>();
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Default")!);

var app = builder.Build();

app.UseExceptionHandler();

// Crea o actualiza la base de datos al arrancar
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Swagger queda habilitado también en producción para poder probar la API desde la URL pública
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.DocumentTitle = "Gestión Financiera Personal API";
    options.DisplayRequestDuration();
});

// La raíz redirige a Swagger
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

// app.UseHttpsRedirection(); // Fly.io ya maneja HTTPS

app.UseAuthorization();

app.MapControllers();

app.Run();