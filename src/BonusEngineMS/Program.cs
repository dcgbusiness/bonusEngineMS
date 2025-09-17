using System.ComponentModel;
using System.Reflection;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Amazon;
using Amazon.Runtime;
using BonusEngineMS.Application;
using BonusEngineMS.Application.Controllers.Filter;
using BonusEngineMS.Application.Controllers.Shared;
using BonusEngineMS.Configuration;
using BonusEngineMS.Infrastructure;
using BonusEngineMS.Middleware;
using BonusEngineMS.Middleware.Logging;
using CorrelationId;
using KafkaFlow;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Formatting.Json;
using StackExchange.Redis;
using Swashbuckle.AspNetCore.SwaggerUI;
using DateTimeConverter = BonusEngineMS.Utils.DateTimeConverter;

var builder = WebApplication.CreateBuilder(args);

ConfigurationManager config = builder.Configuration;

#region CORS

const string corsPolicyName = "CustomCorsPolicy";

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        corsPolicyName,
        builder =>
        {
            var allowedOrigins = config.GetSection("AllowedOrigins").Get<string[]>();
            builder
                .WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .WithExposedHeaders("TotalNumberOfPages", "TotalNumberOfItems")
                .AllowCredentials();
        }
    );
});

#endregion

#region Logger

// Create a serilog logger with correlation Id
Serilog.Core.Logger? logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Console(new JsonFormatter())
    .Enrich.FromLogContext()
    .Enrich.WithCorrelationId()
    .CreateLogger();

builder.Host.ConfigureLogging(logging =>
{
    logging.ClearProviders();
    logging.AddSerilog(logger);
});

#endregion

#region AWS Configuration Provider

//Add AWS Configuration Provider
var accessKey = config.GetSection("AWSParameterStoreCredentials:AccessKey").Value;
var secretKey = config.GetSection("AWSParameterStoreCredentials:SecretKey").Value;
var path = config.GetSection("AWSParameterStoreCredentials:Path").Value;
builder.Configuration.AddSystemsManager(source =>
{
    source.Path = path;
    source.Optional = true;
    source.ReloadAfter = TimeSpan.FromSeconds(5);
    source.AwsOptions = new Amazon.Extensions.NETCore.Setup.AWSOptions()
    {
        Credentials = new BasicAWSCredentials(accessKey, secretKey),
        Region = RegionEndpoint.EUWest1,
    };
});

#endregion

builder.Services.AddConfigurationResolution(config);
builder.Services.AddControllerVisibility(config);
builder.Services.AddControllerFilters(config);
builder.Services.AddMiddlewares(config);
builder.Services.AddCorrelationId(config);
builder.Services.AddInfrastructure(config, logger);
builder.Services.AddApplication(config);

#region Rate Limiter

var rateLimitOptions = new RateLimitOptions();
builder.Configuration.GetSection(RateLimitOptions.Key).Bind(rateLimitOptions);

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;

    options.AddFixedWindowLimiter(
        "GamesRateLimiter",
        opt =>
        {
            opt.PermitLimit = rateLimitOptions.GamesPermitLimit;
            opt.Window = TimeSpan.FromSeconds(rateLimitOptions.GamesWindowInSeconds);
            opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            opt.QueueLimit = rateLimitOptions.GamesQueueLimit;
        }
    );

    options.AddFixedWindowLimiter(
        "SportsRateLimiter",
        opt =>
        {
            opt.PermitLimit = rateLimitOptions.SportsPermitLimit;
            opt.Window = TimeSpan.FromSeconds(rateLimitOptions.SportsWindowInSeconds);
            opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            opt.QueueLimit = rateLimitOptions.SportsQueueLimit;
        }
    );

    options.AddFixedWindowLimiter(
        "BalanceRateLimiter",
        opt =>
        {
            opt.PermitLimit = rateLimitOptions.BalancePermitLimit;
            opt.Window = TimeSpan.FromSeconds(rateLimitOptions.BalanceWindowInSeconds);
            opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            opt.QueueLimit = rateLimitOptions.BalanceQueueLimit;
        }
    );
});

#endregion

#region Handle Json reference cycle

builder
    .Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.Converters.Add(new DateTimeConverter());
    });

#endregion

builder.Services.AddControllers(options =>
{
    options.Filters.Add<PaginationFilter>();
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(swaggerGenOptions =>
{
    SwaggerOptions? settings = config.GetSection("Swagger").Get<SwaggerOptions>();

    if (!settings.Enable)
    {
        return;
    }

    swaggerGenOptions.CustomSchemaIds((type) => type.FullName);
    // Set the comments path for the Swagger JSON and UI.
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    swaggerGenOptions.IncludeXmlComments(xmlPath);
    swaggerGenOptions.SwaggerDoc(
        settings.Version,
        new OpenApiInfo()
        {
            Title = settings.Title,
            Version = settings.Version,
            Contact = new OpenApiContact()
            {
                Email = settings.ContactEmail,
                Name = settings.ContactName,
                Url = new Uri(settings.ContactUrl)
            },
            Description = settings.Description,
            License = new OpenApiLicense()
            {
                Url = new Uri(settings.LicenseUrl),
                Name = settings.LicenseName
            }
        }
    );
    swaggerGenOptions.OperationFilter<AddRequiredHeaderParameter>();
    swaggerGenOptions.DocumentFilter<EndpointVisibilityFilter>();
    swaggerGenOptions.EnableAnnotations();
});

builder.Services.AddHealthChecks();

var app = builder.Build();

// Configure the HTTP request pipeline

app.UseHttpsRedirection();

// Use CORS with the policy name you defined
app.UseCors(corsPolicyName);

#region Health check

// Add health check endpoint
app.MapHealthChecks("/health");

#endregion

app.UseSwaggerBasicAuth();
app.UseSwagger(c =>
{
    c.RouteTemplate = "bem/swagger/{documentname}/swagger.json";
});
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(
        "/bem/swagger/v1/swagger.json",
        "Casino BonusEngineManagement MS API V1"
    );
    options.RoutePrefix = "bem/swagger";
    options.DocExpansion(DocExpansion.None);
    options.DefaultModelExpandDepth(-1);
});

app.UseAuthentication();
app.UseRouting();

app.UseCorrelationId();
app.UseMiddlewares();

app.UseRouting();

app.UseRateLimiter();

app.UseAuthorization();
app.UseEndpoints(x =>
{
    x.MapControllers();
});

// Get Redis connection multiplexer
var redisConnection = app.Services.GetRequiredService<IConnectionMultiplexer>();

// Dispose of resources on application shutdown
var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();

lifetime.ApplicationStopping.Register(() =>
{
    // Dispose of resources like IConnectionMultiplexer
    redisConnection?.Dispose();
});

DebugOptions? debugOptions = config.GetSection("Debug").Get<DebugOptions>();

bool isKafkaBusEnabled = true;

#if DEBUG
isKafkaBusEnabled = debugOptions?.IsKafkaBusEnabled ?? false;
if (!isKafkaBusEnabled)
{
    Console.WriteLine("Running in DEBUG mode with Kafka bus disabled via configuration");
}
#endif

if (isKafkaBusEnabled)
{
    IKafkaBus? kafkaBus = app.Services.CreateKafkaBus();
    await kafkaBus.StartAsync();
}

app.Run();
