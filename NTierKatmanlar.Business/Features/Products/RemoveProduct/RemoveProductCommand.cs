using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NTierKatmanlar.Business.Features.Products.RemoveProduct
{
   public record  RemoveProductCommand(Guid Id) : IRequest<Unit>;
    
}
