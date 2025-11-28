using MediatR;
using Microsoft.EntityFrameworkCore;
using NTierKatmanlar.Entities.Model;
using NTierKatmanlar.Entities.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NTierKatmanlar.Business.Features.Products.GetProducts
{
    public class GetProductQueryHandler : IRequestHandler<GetProductsQuery, List<Product>>
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categorytRepository;

        public GetProductQueryHandler(IProductRepository productRepository, ICategoryRepository categorytRepository)
        {
            _categorytRepository = categorytRepository;
            _productRepository = productRepository;
        }

        public async Task<List<Product>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            var products = await _productRepository.GetAll()
                .OrderBy(c => c.Name)
                .ToListAsync(cancellationToken);

            return products;
        }
    }
}
