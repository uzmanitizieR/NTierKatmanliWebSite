using FluentValidation;

namespace NTierKatmanlar.Business.Features.Products.CreateProduct
{
    public class CreateProductValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductValidator()
        {
            RuleFor(x => x.name)
                .NotEmpty()
                .WithMessage("Ürün adı boş olamaz!")
                .MinimumLength(2)
                .WithMessage("Ürün adı en az 2 karakter olmalıdır!")
                .MaximumLength(200)
                .WithMessage("Ürün adı en fazla 200 karakter olabilir!");

            RuleFor(x => x.price)
                .GreaterThan(0)
                .WithMessage("Ürün fiyatı 0'dan büyük olmalıdır!")
                .LessThanOrEqualTo(999999.99m)
                .WithMessage("Ürün fiyatı çok yüksek!");

            RuleFor(x => x.quantity)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Ürün miktarı 0 veya daha büyük olmalıdır!")
                .LessThanOrEqualTo(100000)
                .WithMessage("Ürün miktarı çok yüksek!");

            RuleFor(x => x.categoryId)
                .NotEmpty()
                .WithMessage("Kategori ID boş olamaz!");
        }
    }
}
