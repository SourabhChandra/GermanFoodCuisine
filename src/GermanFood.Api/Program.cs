using GermanFood.Api.Data;
using GermanFood.Api.Middleware;
using GermanFood.Api.Repositories;
using GermanFood.Api.Repositories.Interfaces;
using GermanFood.Api.Services;
using GermanFood.Api.Services.Interfaces;
using Microsoft.Azure.Cosmos;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// ─── Controllers & API Explorer ─────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ─── Swagger / OpenAPI ───────────────────────────────────────────────────────
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "German Food Cuisine API",
        Version = "v1",
        Description = "ASP.NET Core Web API for the Online German Food Cuisine Website. " +
                      "Provides endpoints for deals, menu dishes, store locations, and customer feedback.",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "German Food Team",
            Email = "api@germanfood.example.com"
        }
    });

    // Include XML documentation comments in Swagger
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});

// ─── CORS for Blazor WASM Client ─────────────────────────────────────────────
var allowedOrigins = builder.Configuration["Cors:AllowedOrigins"]?.Split(';')
    ?? new[] { "https://localhost:7200", "http://localhost:5200" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorClient", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// ─── Azure Cosmos DB ──────────────────────────────────────────────────────────
var cosmosConnectionString = builder.Configuration["CosmosDb:ConnectionString"]
    ?? throw new InvalidOperationException("CosmosDb:ConnectionString is required.");

builder.Services.AddSingleton<CosmosClient>(_ =>
    new CosmosClient(cosmosConnectionString, new CosmosClientOptions
    {
        // Trust the local emulator's self-signed certificate in development
        HttpClientFactory = () => new HttpClient(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
                (_, _, _, _) => builder.Environment.IsDevelopment()
        }),
        ConnectionMode = ConnectionMode.Gateway,
        SerializerOptions = new CosmosSerializationOptions
        {
            PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
        }
    }));

// ─── Repositories (open-generic registration) ────────────────────────────────
builder.Services.AddScoped(typeof(ICosmosRepository<>), typeof(CosmosRepository<>));

// ─── Application Services ─────────────────────────────────────────────────────
builder.Services.AddScoped<IDealService, DealService>();
builder.Services.AddScoped<IDishService, DishService>();
builder.Services.AddScoped<IStoreService, StoreService>();
builder.Services.AddScoped<IFeedbackService, FeedbackService>();
builder.Services.AddScoped<ICouponService, CouponService>();

builder.Services.AddLogging();

var app = builder.Build();

// ─── Seed Cosmos DB on Startup ────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    var cosmosClient = app.Services.GetRequiredService<CosmosClient>();
    var dbName = builder.Configuration["CosmosDb:DatabaseName"]!;
    var containerName = builder.Configuration["CosmosDb:ContainerName"]!;

    try
    {
        await DatabaseSeeder.SeedAsync(cosmosClient, dbName, containerName);
        app.Logger.LogInformation("Cosmos DB seeded successfully with German food data.");
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "Could not seed Cosmos DB. Ensure the emulator is running at https://localhost:8081.");
    }
}

// ─── Middleware Pipeline ───────────────────────────────────────────────────────
app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "German Food API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors("BlazorClient");
app.UseAuthorization();
app.MapControllers();

app.Run();

/// <summary>
/// Partial Program class required for WebApplicationFactory in integration tests.
/// </summary>
public partial class Program { }
