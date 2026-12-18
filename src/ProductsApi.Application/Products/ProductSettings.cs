namespace ProductsApi.Application.Products;

public sealed record ProductSettings(int MinimumStock)
{
    public const string SectionName = "ProductSettings";
    public const int DefaultMinimumStock = 0;
}
