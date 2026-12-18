using ProductsApi.Application.Abstractions.Messaging;
using ProductsApi.Application.Common;
using ProductsApi.Domain.Products;
using FluentValidation;

namespace ProductsApi.Application.Products.Commands.UpdateProductStock;

public sealed record UpdateProductStockCommand(int Id, int Stock) : ICommand<ProductResponse>;

internal sealed class UpdateProductStockCommandValidator : AbstractValidator<UpdateProductStockCommand>
{
    public UpdateProductStockCommandValidator(ProductSettings settings)
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Stock).ValidStock(settings.MinimumStock);
    }
}

internal sealed class UpdateProductStockCommandHandler(
    IProductRepository repository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : ICommandHandler<UpdateProductStockCommand, ProductResponse>
{
    public async Task<ProductResponse> Handle(UpdateProductStockCommand command, CancellationToken ct)
    {
        var product = await repository.GetByIdAsync(command.Id, ct) ?? throw NotFoundException.Product(command.Id);

        product.Update(
            product.Name,
            product.Description,
            product.Price,
            command.Stock,
            timeProvider.GetUtcNow().UtcDateTime);

        await unitOfWork.SaveChangesAsync(ct);

        return product.ToResponse();
    }
}
