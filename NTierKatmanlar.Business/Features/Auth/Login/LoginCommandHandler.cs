using MediatR;
using Microsoft.AspNetCore.Identity;
using NTierKatmanlar.Entities.Model;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NTierKatmanlar.Business.Features.Auth.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, Unit>
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public LoginCommandHandler(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<Unit> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.UserNameorEmail) || string.IsNullOrWhiteSpace(request.password))
            {
                throw new ArgumentException("Kullanıcı adı/email ve şifre boş olamaz!");
            }

            // Kullanıcıyı username veya email ile bul
            AppUser? user = null;

            if (request.UserNameorEmail.Contains("@"))
            {
                // Email ile arama
                user = await _userManager.FindByEmailAsync(request.UserNameorEmail);
            }
            else
            {
                // Username ile arama
                user = await _userManager.FindByNameAsync(request.UserNameorEmail);
            }

            if (user == null)
            {
                throw new UnauthorizedAccessException("Kullanıcı adı/email veya şifre hatalı!");
            }

            // Şifre kontrolü
            var passwordCheck = await _userManager.CheckPasswordAsync(user, request.password);

            if (!passwordCheck)
            {
                throw new UnauthorizedAccessException("Kullanıcı adı/email veya şifre hatalı!");
            }

            // Kullanıcı hesabı kilitli mi kontrol et
            if (await _userManager.IsLockedOutAsync(user))
            {
                throw new InvalidOperationException("Hesabınız geçici olarak kilitlenmiştir. Lütfen daha sonra tekrar deneyin.");
            }

            // Başarılı giriş - SignInManager ile oturum aç
            var signInResult = await _signInManager.CheckPasswordSignInAsync(user, request.password, lockoutOnFailure: true);

            if (!signInResult.Succeeded)
            {
                if (signInResult.IsLockedOut)
                {
                    throw new InvalidOperationException("Hesabınız çok fazla başarısız giriş denemesi nedeniyle kilitlenmiştir.");
                }
                else if (signInResult.IsNotAllowed)
                {
                    throw new InvalidOperationException("Giriş yapmanıza izin verilmiyor. Lütfen email adresinizi doğrulayın.");
                }
                else
                {
                    throw new UnauthorizedAccessException("Giriş başarısız!");
                }
            }

            return Unit.Value;
        }
    }
}
