using MediatR;
using NTierKatmanlar.Entities.Model;
using NTierKatmanlar.Entities.Repositories;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NTierKatmanlar.Business.Features.Products.CreateProduct
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Unit>
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnıtOfWork _unitOfWork;

        public CreateProductCommandHandler(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            IUnıtOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            // Ürün adı kontrolü
            var isProductExists = await _productRepository.AnyAsync(p => p.Name == request.name, cancellationToken);

            if (isProductExists)
            {
                throw new InvalidOperationException("Bu ürün zaten mevcut!");
            }

            // Kategori var mı kontrolü
            var category = await _categoryRepository.GetByIdAsync(c => c.Id == request.categoryId, cancellationToken);

            if (category == null)
            {
                throw new InvalidOperationException("Kategori bulunamadı!");
            }

            // Yeni ürün oluştur
            Product product = new Product
            {
                Id = Guid.NewGuid(),
                Name = request.name,
                Price = request.price,
                Quantity = request.quantity,
                CategoryId = request.categoryId
            };

            await _productRepository.AddAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
