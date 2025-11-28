using MediatR;

namespace NTierKatmanlar.Business.Features.Categories.RemoveCategory
{
    public record RemoveCategoryCommand(Guid Id) : IRequest<Unit>;
}
