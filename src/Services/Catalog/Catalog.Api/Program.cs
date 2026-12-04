var builder = WebApplication.CreateBuilder(args);

//Add or Register services to the container for DI
builder.Services.AddCarter();

//builder.Services.AddCarter(new DependencyContextAssemblyCatalog(typeof(Program).Assembly)); //

builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssembly(typeof(Program).Assembly); // this will register all the handlers in the assembly where Program.cs is located
    config.AddOpenBehavior(typeof(ValidationBehaviour<,>)); // this will add the validation behavior to the pipeline
    config.AddOpenBehavior(typeof(LoggingBehaviour<,>)); // this will add the logging behavior to the pipeline
});

builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly); // this will register all the validators in the assembly where Program.cs is located

builder.Services.AddMarten(options =>
{
    options.Connection(builder.Configuration.GetConnectionString("Database")!);
    //options.AutoCreateSchemaObjects = AutoCreate.All;
}).UseLightweightSessions();


if(builder.Environment.IsDevelopment()) // this will check if the environment is development, if it is, it will initialize the database with the initial data
    builder.Services.InitializeMartenWith<CatalogInitialData>();

builder.Services.AddExceptionHandler<CustomExceptionHandler>(); // Add or register custom exception handler to the DI container

builder.Services.AddHealthChecks()  // Add health checks to the DI container
    .AddNpgSql(builder.Configuration.GetConnectionString("Database")!); //name: "PostgreSQL", tags: new[] { "db", "sql", "postgresql" });

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapCarter();

app.UseExceptionHandler(options => { }); // Use the custom exception handler middleware to handle exceptions globally

app.UseHealthChecks("/health", 
    new HealthCheckOptions
    {
        ResponseWriter = async (httpContext, report) =>
        {
            httpContext.Response.ContentType = "application/json";
            await httpContext.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(report));
        }
    }); // Use the health checks middleware to expose the health check endpoint

app.MapGet("/", () => "Application is running!!!");
app.Run();
