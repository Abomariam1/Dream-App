using Dream.Application.DTOs.V1;
using Dream.Application.DTOs.V1.Lite;
using Dream.Application.Features.V1.Category.Query;
using Dream.Application.Features.V1.Products.Commands.Create;
using Dream.Application.Features.V1.Products.Commands.Delete;
using Dream.Application.Features.V1.Products.Commands.Update;
using Dream.Application.Features.V1.Products.Queries.GetAllProducts;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Dream.WebApi.Controllers.v1;

[Authorize]
public class ProductController(IMediator mediator) : ApiControllerBase
{
    [HttpGet]
    public async Task<Result<List<ProductDTO>>> GetAllItems() =>
        await mediator.Send(new GetAllProductsQuery());

    [HttpGet("LiteProducts")]
    public async Task<Result<List<ProductLiteDto>>> GetAllLiteItems() =>
   await mediator.Send(new GetAllProductsLiteQuery());

    [HttpGet("GetAllCategories")]
    public async Task<Result<List<ProductCategoryDto>>> GetAllCategories() =>
   await mediator.Send(new GetAllCategories());

    [HttpPost]
    public async Task<Result<ProductDTO>> Create(ProductCreateCommand command)
    {
        if(!ModelState.IsValid)
        {
            return Result<ProductDTO>.Failure("خطاء");
        }
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        command.CreatedBy = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
        return await mediator.Send(command);
    }
    [HttpPut]
    public async Task<Result<ProductDTO>> Update(ProductUpdateCommand command)
    {
        if(!ModelState.IsValid)
        {
            return Result<ProductDTO>.Failure("خطاء");
        }
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        command.UpdatedBy = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
        return await mediator.Send(command);
    }

    [HttpDelete("{id}")]
    public async Task<Result<int>> Delete(Guid id)
    {
        ProductDeleteCommand? command = new(id);
        if(!ModelState.IsValid)
        {
            return Result<int>.Failure(0, "خطاء");
        }
        return await mediator.Send(command);
    }
}
