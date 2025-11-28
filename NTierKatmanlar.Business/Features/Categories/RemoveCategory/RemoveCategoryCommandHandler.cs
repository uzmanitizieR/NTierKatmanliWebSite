using MediatR;
using NTierKatmanlar.Entities.Model;
using NTierKatmanlar.Entities.Repositories;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NTierKatmanlar.Business.Features.Categories.RemoveCategory
{
    public class RemoveCategoryCommandHandler : IRequestHandler<RemoveCategoryCommand, Unit>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnıtOfWork _unitOfWork;

        public RemoveCategoryCommandHandler(ICategoryRepository categoryRepository, IUnıtOfWork unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(RemoveCategoryCommand request, CancellationToken cancellationToken)
        {
            Category? category = await _categoryRepository.GetByIdAsync(p => p.Id == request.Id, cancellationToken);

            if (category == null)
            {
                throw new InvalidOperationException("Kategori bulunamadı!");
            }

            // Kategoriye bağlı ürün var mı kontrol et
            if (category.Products != null && category.Products.Any())
            {
                throw new InvalidOperationException("Bu kategoriye bağlı ürünler bulunduğu için silinemez!");
            }

            _categoryRepository.Remove(category);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
