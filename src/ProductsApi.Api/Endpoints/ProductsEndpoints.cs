using Asp.Versioning;
using ProductsApi.Application.Abstractions.Messaging;
using ProductsApi.Application.Products;
using ProductsApi.Application.Products.Commands.CreateProduct;
using ProductsApi.Application.Products.Commands.DeleteProduct;
using ProductsApi.Application.Products.Commands.PatchProduct;
using ProductsApi.Application.Products.Commands.UpdateProduct;
using ProductsApi.Application.Products.Commands.UpdateProductStock;
using ProductsApi.Application.Products.Queries;

namespace ProductsApi.Api.Endpoints;

/// <summary>Cuerpo del PUT (el id viaja en la ruta).</summary>
public sealed record UpdateProductRequest(string Name, string? Description, decimal Price, int Stock);

/// <summary>Cuerpo del PATCH: solo se modifican los campos enviados.</summary>
public sealed record PatchProductRequest(string? Name, string? Description, decimal? Price, int? Stock);

public sealed record UpdateProductStockRequest(int Stock);

/// <summary>
/// La presentacion solo conoce ISender: GET -> Query; POST/PUT/PATCH/DELETE -> Command.
/// No sabe que handler se ejecuta, que behaviors lo envuelven ni que hay PostgreSQL detras.
/// </summary>
public static class ProductsEndpoints
{
    public static IEndpointRouteBuilder MapProductsEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.NewVersionedApi();
        var group = api.MapGroup("/v{version:apiVersion}/api/products")
            .HasApiVersion(1.0)
            .WithTags("Products");

        // ---------- Queries ----------
        group.MapGet("/", async (string? search, ISender sender, CancellationToken ct)
                => TypedResults.Ok(await sender.Send(new GetProductsQuery(search), ct)))
            .WithName("GetProducts")
            .WithSummary("Lista los productos (filtro opcional por nombre).")
            .Produces<IReadOnlyList<ProductResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        group.MapGet("/low-stock", async (int? threshold, ISender sender, ProductSettings settings, CancellationToken ct)
                => TypedResults.Ok(await sender.Send(
                    new GetLowStockProductsQuery(threshold ?? settings.MinimumStock), ct)))
            .WithName("GetLowStockProducts")
            .WithSummary("Lista los productos con stock menor o igual al umbral configurado.")
            .Produces<IReadOnlyList<ProductResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        group.MapGet("/count", async (ISender sender, CancellationToken ct)
                => TypedResults.Ok(await sender.Send(new CountAllProductsQuery(), ct)))
            .WithName("CountProducts")
            .WithSummary("Cuenta la cantidad total de productos.")
            .Produces<ProductCountResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        group.MapGet("/{id:int}", async (int id, ISender sender, CancellationToken ct)
                => TypedResults.Ok(await sender.Send(new GetProductByIdQuery(id), ct)))
            .WithName("GetProductById")
            .WithSummary("Obtiene un producto por id.")
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        // ---------- Commands ----------
        group.MapPost("/", async (CreateProductCommand command, ISender sender, CancellationToken ct) =>
            {
                var product = await sender.Send(command, ct);
                return TypedResults.CreatedAtRoute(product, "GetProductById", new { id = product.Id, version = "1" });
            })
            .WithName("CreateProduct")
            .WithSummary("Crea un producto.")
            .Produces<ProductResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        group.MapPut("/{id:int}", async (int id, UpdateProductRequest body, ISender sender, CancellationToken ct)
                => TypedResults.Ok(await sender.Send(
                    new UpdateProductCommand(id, body.Name, body.Description, body.Price, body.Stock), ct)))
            .WithName("UpdateProduct")
            .WithSummary("Reemplaza todos los datos de un producto.")
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        group.MapPatch("/{id:int}", async (int id, PatchProductRequest body, ISender sender, CancellationToken ct)
                => TypedResults.Ok(await sender.Send(
                    new PatchProductCommand(id, body.Name, body.Description, body.Price, body.Stock), ct)))
            .WithName("PatchProduct")
            .WithSummary("Modifica solo los campos enviados.")
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        group.MapPatch("/{id:int}/stock", async (int id, UpdateProductStockRequest body, ISender sender, CancellationToken ct)
                => TypedResults.Ok(await sender.Send(new UpdateProductStockCommand(id, body.Stock), ct)))
            .WithName("UpdateProductStock")
            .WithSummary("Actualiza el stock de un producto.")
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        group.MapDelete("/{id:int}", async (int id, ISender sender, CancellationToken ct) =>
            {
                await sender.Send(new DeleteProductCommand(id), ct);
                return TypedResults.NoContent();
            })
            .WithName("DeleteProduct")
            .WithSummary("Elimina un producto.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        return app;
    }
}
