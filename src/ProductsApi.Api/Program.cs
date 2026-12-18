using System.Text.Json.Serialization;
using ProductsApi.Api.Endpoints;
using ProductsApi.Api.ExceptionHandling;
using ProductsApi.Application;
using ProductsApi.Application.Products;
using ProductsApi.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Composition Root: Application (mediator, handlers, validadores) + Infrastructure (EF Core + PostgreSQL)
var minimumStock = builder.Configuration.GetValue<int?>(
    $"{ProductSettings.SectionName}:{nameof(ProductSettings.MinimumStock)}")
    ?? ProductSettings.DefaultMinimumStock;

builder.Services.AddApplication(new ProductSettings(minimumStock));
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapHealthEndpoints();
app.MapProductsEndpoints();

app.Run();
