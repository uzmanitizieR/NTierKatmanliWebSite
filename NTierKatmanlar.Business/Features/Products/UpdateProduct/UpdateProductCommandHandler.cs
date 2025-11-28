using MediatR;
using NTierKatmanlar.Entities.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NTierKatmanlar.Business.Features.Products.UpdateProduct
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Unit>
    {

        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;


        public UpdateProductCommandHandler(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {

            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            
        }
        public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            // TODO: Implementasyon buraya gelecek
            return Unit.Value;
        }
    }
}
