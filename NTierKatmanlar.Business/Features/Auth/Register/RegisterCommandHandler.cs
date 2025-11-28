using MediatR;
using Microsoft.AspNetCore.Identity;
using NTierKatmanlar.Entities.Model;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NTierKatmanlar.Business.Features.Auth.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Unit>
    {
        private readonly UserManager<AppUser> _usermanager;

        public RegisterCommandHandler(UserManager<AppUser> usermanager)
        {
            _usermanager = usermanager;
        }
        public async Task<Unit> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var checkexistname = await _usermanager.FindByNameAsync(request.username);

            if (checkexistname != null)
            {
                throw new ArgumentException("Bu kullanıcı adı kullanılmış!");
            }

            var checkexistemail = await _usermanager.FindByEmailAsync(request.email);

            if (checkexistemail != null)
            {
                throw new ArgumentException("Bu email kullanılmış!");
            }

            AppUser appUser = new AppUser()
            {
                Id = Guid.NewGuid(),
                Name = request.name,
                Lastname = request.Lastname,
                Email = request.email,
                UserName = request.username,
                Username = request.username
            };

            var result = await _usermanager.CreateAsync(appUser, request.password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Kullanıcı oluşturulamadı: {errors}");
            }

            return Unit.Value;
        }
    }
}
