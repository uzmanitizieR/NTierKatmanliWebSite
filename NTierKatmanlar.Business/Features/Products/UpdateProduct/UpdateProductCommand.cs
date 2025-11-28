using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NTierKatmanlar.Business.Features.Products.UpdateProduct
{
    public record  UpdateProductCommand(Guid Id):IRequest<Unit>;
    
}
