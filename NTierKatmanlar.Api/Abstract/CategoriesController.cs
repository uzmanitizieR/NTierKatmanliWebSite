using Microsoft.AspNetCore.Mvc;
using NTierKatmanlar.Business.Features.Categories.CreateCategory;
using NTierKatmanlar.Business.Features.Categories.GetCategories;
using NTierKatmanlar.Business.Features.Categories.UpdateCategory;
using NTierKatmanlar.Business.Features.Categories.RemoveCategory;
using MediatR;

namespace NTierKatmanlar.Api.Abstract
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ApiController
    {
        public CategoriesController(IMediator mediator) : base(mediator)
        {
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetCategoriesQuery(), cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            await _mediator.Send(request, cancellationToken);
            return StatusCode(201);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            await _mediator.Send(request, cancellationToken);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(Guid id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new RemoveCategoryCommand(id), cancellationToken);
            return NoContent();
        }
    }
}
