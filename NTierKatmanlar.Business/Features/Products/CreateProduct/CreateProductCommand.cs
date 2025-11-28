using MediatR;

namespace NTierKatmanlar.Business.Features.Products.CreateProduct
{
    public record CreateProductCommand(
        string name,
        decimal price,
        int quantity,
        Guid categoryId) : IRequest<Unit>;
}
