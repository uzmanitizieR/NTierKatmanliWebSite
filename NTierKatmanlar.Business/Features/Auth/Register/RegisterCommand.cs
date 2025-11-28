using MediatR;

namespace NTierKatmanlar.Business.Features.Auth.Register
{
    public record RegisterCommand(
        string name,
        string email,
        string username,
        string Lastname,
        string password
    ) : IRequest<Unit>;
}
