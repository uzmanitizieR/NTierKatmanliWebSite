using MediatR;
using NTierKatmanlar.Entities.Model;
using NTierKatmanlar.Entities.Repositories;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NTierKatmanlar.Business.Features.Categories.UpdateCategory
{
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, Unit>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnıtOfWork _unitOfWork;

        public UpdateCategoryCommandHandler(ICategoryRepository categoryRepository, IUnıtOfWork unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            Category? category = await _categoryRepository.GetByIdAsync(p => p.Id == request.Id, cancellationToken);

            if (category == null)
            {
                throw new InvalidOperationException("Kategori bulunamadı!");
            }

            var isCategoryNameExists = await _categoryRepository.AnyAsync(p => p.Name == request.name && p.Id != request.Id, cancellationToken);

            if (isCategoryNameExists)
            {
                throw new InvalidOperationException("Bu kategori adı zaten kullanılıyor!");
            }

            category.Name = request.name;

            _categoryRepository.Update(category);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
