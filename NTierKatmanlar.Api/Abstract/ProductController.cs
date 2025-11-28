using Microsoft.AspNetCore.Mvc;
using NTierKatmanlar.Business.Features.Products.CreateProduct;
using NTierKatmanlar.Business.Features.Products.GetProducts;
using NTierKatmanlar.Business.Features.Products.RemoveProduct;
using NTierKatmanlar.Business.Features.Products.UpdateProduct;
using MediatR;

namespace NTierKatmanlar.Api.Abstract
{

    [ApiController]
    [Route("/api/[Controller]")]

    public class ProductController : ApiController
    {
        public ProductController(IMediator mediator) : base(mediator)
        {
            
        }

        [HttpGet]

        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetProductsQuery(), cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreateProductCommand request, CancellationToken cancellationToken)
        {
            await _mediator.Send(request, cancellationToken);
            return StatusCode(201);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            await _mediator.Send(request, cancellationToken);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(Guid id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new RemoveProductCommand(id), cancellationToken);
            return NoContent();
        }
    }
}
