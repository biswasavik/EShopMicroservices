using BuildingBlocks.Exceptions.Handler;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// Add or Register services to the container for DI
builder.Services.AddCarter(); //Add Carter to the DI container

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly); //Register all the handlers in the assembly where Program.cs is located
    cfg.AddOpenBehavior(typeof(LoggingBehaviour<,>)); //Add LoggingBehaviour to the MediatR pipeline
    cfg.AddOpenBehavior(typeof(ValidationBehaviour<,>)); //Add ValidationBehaviour to the MediatR pipeline
}); //Add MediatR to the DI container

builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly); //Add or Register all the validators in the assembly where Program.cs is located

builder.Services.AddMarten(options =>
{
    options.Connection(builder.Configuration.GetConnectionString("Database")!); //Configure Marten to use the connection string from appsettings.json
    //options.AutoCreateSchemaObjects = AutoCreate.All; //Automatically create schema objects in the database
    options.Schema.For<ShoppingCart>().Identity(x => x.UserName); //Configure Marten to use UserName as the identity for ShoppingCart
})
.UseLightweightSessions(); //Add Marten to the DI container

builder.Services.AddScoped<IBasketRepository, BasketRepository>(); //Add or Register BasketRepository to the DI container

builder.Services.AddExceptionHandler<CustomExceptionHandler>(); // Add or register custom exception handler to the DI container

builder.Services.Decorate<IBasketRepository,CachedBasketRepository>(); // Decorate the BasketRepository with CachedBasketRepository to add caching functionality

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis"); //Configure Redis cache to use the connection string from appsettings.json
    options.InstanceName = "Basket_"; //Set the instance name for Redis cache
}); //Add Redis cache to the DI container

builder.Services.AddHealthChecks() //Add health checks to the DI container
    .AddNpgSql(builder.Configuration.GetConnectionString("Database")!, name: "PostgreSQL", tags: new[] { "db", "sql", "postgres" }) //Add PostgreSQL health check
    .AddRedis(builder.Configuration.GetConnectionString("Redis")!, name: "Redis", tags: new[] { "db", "cache", "redis" }); //Add Redis health check



var app = builder.Build();


// Configure the HTTP request pipeline. 
app.MapCarter(); // Use Carter middleware to handle the requests

app.UseExceptionHandler(options => { }); // Use the custom exception handler middleware to handle exceptions globally

app.UseHealthChecks("/health",
    new HealthCheckOptions
    {
        ResponseWriter = async (context, report) =>
        {
            context.Response.ContentType = "application/json";
            var response = new
            {
                status = report.Status.ToString(),
                checks = report.Entries.Select(entry => new
                {
                    name = entry.Key,
                    status = entry.Value.Status.ToString(),
                    exception = entry.Value.Exception?.Message,
                    duration = entry.Value.Duration.ToString()
                })
            };
            await context.Response.WriteAsJsonAsync(response);
        }
    });  // Use health checks middleware to expose the health check endpoint at /health
    

app.MapGet("/", () => "Basket Service is working!");

app.Run();
