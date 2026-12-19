using ProductsApi.Domain;
using ProductsApi.Domain.Products;
using Xunit;

namespace ProductsApi.Domain.Tests;

public sealed class ProductTests
{
    [Fact]
    public void Create_WithValidData_ReturnsProduct()
    {
        var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var product = Product.Create("Teclado", "Mecanico", 99.90m, 10, now);

        Assert.Equal("Teclado", product.Name);
        Assert.Equal("Mecanico", product.Description);
        Assert.Equal(99.90m, product.Price);
        Assert.Equal(10, product.Stock);
        Assert.Equal(now, product.CreatedAt);
        Assert.Null(product.UpdatedAt);
    }

    [Fact]
    public void Create_WithNegativeStock_ThrowsDomainException()
    {
        var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var exception = Assert.Throws<DomainException>(() =>
            Product.Create("Teclado", "Mecanico", 99.90m, -1, now));

        Assert.Equal("El stock no puede ser negativo.", exception.Message);
    }
}
