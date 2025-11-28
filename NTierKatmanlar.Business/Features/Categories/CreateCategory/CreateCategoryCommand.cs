using MediatR;

namespace NTierKatmanlar.Business.Features.Categories.CreateCategory
{
    public record CreateCategoryCommand(string name) : IRequest<Unit>;
}
