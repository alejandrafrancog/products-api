using ProductsApi.Application.Abstractions.Data;
using ProductsApi.Application.Abstractions.Messaging;

namespace ProductsApi.Application.Products.Queries;

public sealed record GetLowStockProductsQuery(int Threshold) : IQuery<IReadOnlyList<ProductResponse>>;

internal sealed class GetLowStockProductsQueryHandler(IProductsReadStore readStore)
    : IQueryHandler<GetLowStockProductsQuery, IReadOnlyList<ProductResponse>>
{
    public Task<IReadOnlyList<ProductResponse>> Handle(GetLowStockProductsQuery query, CancellationToken ct)
        => readStore.ListLowStockAsync(query.Threshold, ct);
}
