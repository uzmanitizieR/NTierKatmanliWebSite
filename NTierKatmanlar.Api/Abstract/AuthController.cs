using MediatR;
using Microsoft.AspNetCore.Mvc;
using NTierKatmanlar.Business.Features.Auth.Login;
using NTierKatmanlar.Business.Features.Auth.Register;

namespace NTierKatmanlar.Api.Abstract
{
    [ApiController]
    public class AuthController : ApiController
    {
        public AuthController(IMediator mediator) : base(mediator)
        {
        }

        [HttpPost]

        public async Task<IActionResult> Register(RegisterCommand command,CancellationToken cancellationToken)
        {
            await _mediator.Send(command, cancellationToken);
            return NoContent();
        }

        [HttpPost]

        public async Task<IActionResult> Login(LoginCommand command, CancellationToken cancellationToken)
        {
            await _mediator.Send(command, cancellationToken);
            return NoContent();
        }
    }
}
