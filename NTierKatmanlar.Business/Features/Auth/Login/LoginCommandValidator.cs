using FluentValidation;
using System.Text.RegularExpressions;

namespace NTierKatmanlar.Business.Features.Auth.Login
{
    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(x => x.UserNameorEmail)
                .NotEmpty()
                .WithMessage("Kullanıcı adı veya e-posta boş olamaz!")
                .MinimumLength(3)
                .WithMessage("Kullanıcı adı veya e-posta en az 3 karakter olmalıdır!")
                .MaximumLength(100)
                .WithMessage("Kullanıcı adı veya e-posta en fazla 100 karakter olabilir!")
                .Must(BeValidUsernameOrEmail)
                .WithMessage("Geçerli bir kullanıcı adı veya e-posta adresi giriniz!");

            RuleFor(x => x.password)
                .NotEmpty()
                .WithMessage("Şifre boş olamaz!")
                .MinimumLength(6)
                .WithMessage("Şifre en az 6 karakter olmalıdır!")
                .MaximumLength(100)
                .WithMessage("Şifre en fazla 100 karakter olabilir!");
        }

        private bool BeValidUsernameOrEmail(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            // Eğer @ içeriyorsa email formatı kontrolü yap
            if (value.Contains("@"))
            {
                return Regex.IsMatch(
                    value,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                    RegexOptions.IgnoreCase);
            }

            // Username formatı kontrolü (sadece harf, rakam, alt çizgi, nokta, tire)
            return Regex.IsMatch(
                value,
                @"^[a-zA-Z0-9_.-]+$");
        }
    }
}
