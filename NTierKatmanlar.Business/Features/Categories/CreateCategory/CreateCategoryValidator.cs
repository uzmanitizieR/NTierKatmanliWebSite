using FluentValidation;

namespace NTierKatmanlar.Business.Features.Categories.CreateCategory
{
    public class CreateCategoryValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryValidator()
        {
            RuleFor(x => x.name)
                .NotEmpty()
                .WithMessage("Kategori adı boş olamaz!")
                .MinimumLength(2)
                .WithMessage("Kategori adı en az 2 karakter olmalıdır!")
                .MaximumLength(100)
                .WithMessage("Kategori adı en fazla 100 karakter olabilir!")
                .Matches(@"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$")
                .WithMessage("Kategori adı sadece harf ve boşluk içerebilir!");
        }
    }
}
