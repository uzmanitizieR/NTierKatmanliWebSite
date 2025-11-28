using MediatR;

namespace NTierKatmanlar.Business.Features.Categories.UpdateCategory
{
    public record UpdateCategoryCommand(Guid Id, string name) : IRequest<Unit>;
}

