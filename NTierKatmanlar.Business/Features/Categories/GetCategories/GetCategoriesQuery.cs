using MediatR;
using NTierKatmanlar.Entities.Model;
using System.Collections.Generic;

namespace NTierKatmanlar.Business.Features.Categories.GetCategories
{
    public record GetCategoriesQuery() : IRequest<List<Category>>;
}

