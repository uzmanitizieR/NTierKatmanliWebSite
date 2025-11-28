using FluentValidation;

namespace NTierKatmanlar.Business.Features.Auth.Register
{
    public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator()
        {
            RuleFor(x => x.name)
                .NotEmpty()
                .WithMessage("Ad boş olamaz!")
                .MinimumLength(2)
                .WithMessage("Ad en az 2 karakter olmalıdır!")
                .MaximumLength(50)
                .WithMessage("Ad en fazla 50 karakter olabilir!")
                .Matches(@"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$")
                .WithMessage("Ad sadece harf ve boşluk içerebilir!");

            RuleFor(x => x.Lastname)
                .NotEmpty()
                .WithMessage("Soyad boş olamaz!")
                .MinimumLength(2)
                .WithMessage("Soyad en az 2 karakter olmalıdır!")
                .MaximumLength(50)
                .WithMessage("Soyad en fazla 50 karakter olabilir!")
                .Matches(@"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$")
                .WithMessage("Soyad sadece harf ve boşluk içerebilir!");

            RuleFor(x => x.email)
                .NotEmpty()
                .WithMessage("E-posta adresi boş olamaz!")
                .EmailAddress()
                .WithMessage("Geçerli bir e-posta adresi giriniz!")
                .MaximumLength(100)
                .WithMessage("E-posta adresi en fazla 100 karakter olabilir!");

            RuleFor(x => x.username)
                .NotEmpty()
                .WithMessage("Kullanıcı adı boş olamaz!")
                .MinimumLength(3)
                .WithMessage("Kullanıcı adı en az 3 karakter olmalıdır!")
                .MaximumLength(30)
                .WithMessage("Kullanıcı adı en fazla 30 karakter olabilir!")
                .Matches(@"^[a-zA-Z0-9_]+$")
                .WithMessage("Kullanıcı adı sadece harf, rakam ve alt çizgi içerebilir!");

            RuleFor(x => x.password)
                .NotEmpty()
                .WithMessage("Şifre boş olamaz!")
                .MinimumLength(6)
                .WithMessage("Şifre en az 6 karakter olmalıdır!")
                .MaximumLength(100)
                .WithMessage("Şifre en fazla 100 karakter olabilir!")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)")
                .WithMessage("Şifre en az bir küçük harf, bir büyük harf ve bir rakam içermelidir!");
        }
    }
}
