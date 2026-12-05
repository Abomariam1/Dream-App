using MediatR;
using Microsoft.AspNetCore.Mvc;
using Dream.Application.DTOs.V1.DashBoard;
using Dream.Application.Features.V1.DashBoard;
using Dream.Shared;

namespace Dream.WebApi.Controllers.v1;

public class DashBoardController(ILogger<DashBoardController> logger, IMediator mediator) : ApiControllerBase
{
    [HttpGet("GetTop10Products")]
    public async Task<Result<List<Top10ProductsDto>>> GetTop10Products()
    {
        logger.LogInformation("Fetching top 10 products for the dashboard.");
        return await mediator.Send(new GetTop10ProductsQuery());
    }
}
