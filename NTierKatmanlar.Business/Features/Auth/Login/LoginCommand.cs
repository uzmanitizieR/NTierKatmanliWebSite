using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NTierKatmanlar.Business.Features.Auth.Login
{
     public record  LoginCommand(string UserNameorEmail , string password) : IRequest<Unit>;
   
}
