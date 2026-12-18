using Microsoft.EntityFrameworkCore;
using ProductsApi.Infrastructure.Persistence;

namespace ProductsApi.Api.Endpoints;

public static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }))
            .WithTags("Health")
            .WithName("Health");

        app.MapGet("/health/ready", async (AppDbContext db, CancellationToken ct) =>
            {
                var canConnect = await db.Database.CanConnectAsync(ct);
                return canConnect
                    ? Results.Ok(new { status = "Healthy" })
                    : Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            })
            .WithTags("Health")
            .WithName("HealthReady");

        return app;
    }
}
