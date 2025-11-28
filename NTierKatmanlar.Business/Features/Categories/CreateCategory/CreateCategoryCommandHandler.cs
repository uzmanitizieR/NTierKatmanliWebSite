using MediatR;
using NTierKatmanlar.Entities.Model;
using NTierKatmanlar.Entities.Repositories;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NTierKatmanlar.Business.Features.Categories.CreateCategory
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Unit>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnıtOfWork _unitOfWork;

        public CreateCategoryCommandHandler(ICategoryRepository categoryRepository, IUnıtOfWork unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var isCategoryExists = await _categoryRepository.AnyAsync(p => p.Name == request.name, cancellationToken);

            if (isCategoryExists)
            {
                throw new InvalidOperationException("Bu kategori zaten mevcut!");
            }

            Category category = new Category
            {
                Id = Guid.NewGuid(),
                Name = request.name
            };

            await _categoryRepository.AddAsync(category, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}

