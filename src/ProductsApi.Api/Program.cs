using System.Text.Json.Serialization;
using Asp.Versioning;
using ProductsApi.Api.Endpoints;
using ProductsApi.Api.ExceptionHandling;
using ProductsApi.Api.Logging;
using ProductsApi.Api.Middleware;
using ProductsApi.Application;
using ProductsApi.Application.Products;
using ProductsApi.Infrastructure;
using Scalar.AspNetCore;
using Serilog;

Log.Logger = SerilogConfiguration.CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, _, logger) =>
        SerilogConfiguration.Configure(logger, context.Configuration, context.HostingEnvironment));

    builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
    builder.Services
        .AddApiVersioning(options => options.ReportApiVersions = true)
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        })
        .AddOpenApi();
    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

    // Composition Root: Application (mediator, handlers, validadores) + Infrastructure (EF Core + PostgreSQL)
    var minimumStock = builder.Configuration.GetValue<int?>(
        $"{ProductSettings.SectionName}:{nameof(ProductSettings.MinimumStock)}")
        ?? ProductSettings.DefaultMinimumStock;

    builder.Services.AddApplication(new ProductSettings(minimumStock));
    builder.Services.AddInfrastructure(builder.Configuration);

    var app = builder.Build();

    app.UseMiddleware<RequestLoggingMiddleware>();
    app.UseExceptionHandler();

    app.MapHealthEndpoints();
    app.MapProductsEndpoints();

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi().WithDocumentPerVersion();
        app.MapScalarApiReference(options =>
        {
            var descriptions = app.DescribeApiVersions();
            for (var i = 0; i < descriptions.Count; i++)
            {
                var description = descriptions[i];
                var isDefault = i == descriptions.Count - 1;
                options.AddDocument(description.GroupName, description.GroupName, isDefault: isDefault);
            }
        });
    }

    Log.Information("Iniciando {Application} en entorno {Environment}",
        SerilogConfiguration.ApplicationName, app.Environment.EnvironmentName);
    app.Run();
    return 0;
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "La aplicacion termino inesperadamente durante el arranque");
    return 1;
}
finally
{
    Log.CloseAndFlush();
}
