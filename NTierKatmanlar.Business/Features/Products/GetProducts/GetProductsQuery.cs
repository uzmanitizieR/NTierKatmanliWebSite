using MediatR;
using NTierKatmanlar.Entities.Model;

namespace NTierKatmanlar.Business.Features.Products.GetProducts
{
    public record GetProductsQuery() : IRequest<List<Product>>;
}
