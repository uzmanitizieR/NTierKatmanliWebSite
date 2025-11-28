using MediatR;
using Microsoft.EntityFrameworkCore;
using NTierKatmanlar.Entities.Model;
using NTierKatmanlar.Entities.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NTierKatmanlar.Business.Features.Categories.GetCategories
{
    public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, List<Category>>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetCategoriesQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<List<Category>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository.GetAll()
                .OrderBy(c => c.Name)
                .ToListAsync(cancellationToken);

            return categories;
        }
    }
}

