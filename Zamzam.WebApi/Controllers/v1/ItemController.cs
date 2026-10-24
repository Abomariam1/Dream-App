using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.DTOs.V1.Lite;
using Zamzam.Application.Features.V1.Category.Query;
using Zamzam.Application.Features.V1.Items.Commands.Create;
using Zamzam.Application.Features.V1.Items.Commands.Delete;
using Zamzam.Application.Features.V1.Items.Commands.Update;
using Zamzam.Application.Features.V1.Items.Queries.GetAllItems;
using Zamzam.Shared;

namespace Zamzam.WebApi.Controllers.v1;

[Authorize]
public class ItemController(IMediator mediator) : ApiControllerBase
{
    [HttpGet]
    public async Task<Result<List<ItemDTO>>> GetAllItems() =>
       await mediator.Send(new GetAllItemsQuery());

    [HttpGet("LiteItems")]
    public async Task<Result<List<ProductLiteDto>>> GetAllLiteItems() =>
   await mediator.Send(new GetAllItemsLiteQuery());

    [HttpGet("GetAllCategories")]
    public async Task<Result<List<ItemCategoryDto>>> GetAllCategories() =>
   await mediator.Send(new GetAllCategories());

    [HttpPost]
    public async Task<Result<ItemDTO>> Create(ItemCreateCommand command)
    {
        if(!ModelState.IsValid)
        {
            return Result<ItemDTO>.Failure("خطاء");
        }
        command.CreatedBy = HttpContext.User.Identity!.Name;
        return await mediator.Send(command);
    }
    [HttpPut]
    public async Task<Result<ItemDTO>> Update(ItemUpdateCommand command)
    {
        if(!ModelState.IsValid)
        {
            return Result<ItemDTO>.Failure("خطاء");
        }
        command.UpdatedBy = HttpContext.User.Identity!.Name;
        return await mediator.Send(command);
    }

    [HttpDelete("{id}")]
    public async Task<Result<int>> Delete(int id)
    {
        ItemDeleteCommand? command = new(id);
        if(!ModelState.IsValid)
        {
            return Result<int>.Failure(0, "خطاء");
        }
        return await mediator.Send(command);
    }
}
