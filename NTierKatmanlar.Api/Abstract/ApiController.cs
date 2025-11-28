using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace NTierKatmanlar.Api.Abstract
{
    public class ApiController : Controller
    {
       protected readonly IMediator _mediator;

        public ApiController(IMediator mediator)
        {
            _mediator = mediator;
        }
    }
}
