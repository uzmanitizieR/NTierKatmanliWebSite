using MediatR;
using NTierKatmanlar.Entities.Model;
using NTierKatmanlar.Entities.Repositories;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NTierKatmanlar.Business.Features.Products.RemoveProduct
{
    public class RemoveProductCommandHandler : IRequestHandler<RemoveProductCommand, Unit>
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnıtOfWork _unitOfWork;

        public RemoveProductCommandHandler(
            IProductRepository productRepository, 
            ICategoryRepository categoryRepository,
            IUnıtOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(RemoveProductCommand request, CancellationToken cancellationToken)
        {
            Product? product = await _productRepository.GetByIdAsync(p => p.Id == request.Id, cancellationToken);

            if (product == null)
            {
                throw new InvalidOperationException("Boyle bir urun yok");
            }

            _productRepository.Remove(product);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
