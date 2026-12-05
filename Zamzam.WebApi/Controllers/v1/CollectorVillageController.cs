using Dream.Application.DTOs.V1;
using Dream.Application.DTOs.V1.CustomerInstallments;
using Dream.Application.DTOs.V1.Customers;
using Dream.Application.DTOs.V1.Lite;
using Dream.Application.DTOs.V1.Pivots;
using Dream.Application.Features.V1.CollectorVillages.Commands.CreateCommand;
using Dream.Application.Features.V1.CollectorVillages.Commands.Delete;
using Dream.Application.Features.V1.CollectorVillages.Commands.Seeding;
using Dream.Application.Features.V1.CollectorVillages.Queries;
using Dream.Application.Features.V1.CustomerInstallments.Queries;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Dream.WebApi.Controllers.v1;

[Authorize]
public class CollectorVillageController(IMediator mediator) : ApiControllerBase
{
    [HttpGet("getDefaultList")]
    public async Task<Result<List<CollectorVillageResponse>>> GetDefaultList() =>
        await mediator.Send(new GetDafaultCollectorVillages());

    [HttpGet("getbyCollector/{collectorId}")]
    public async Task<Result<List<CollectorVillageResponse>>> GetByCollectorList(Guid collectorId) =>
    await mediator.Send(new GetVillagesByCollectorQuery(collectorId));

    [HttpGet("GetCollectorByVIllage/{villageId}")]
    public async Task<Result<CollectorVillageResponse>> GetCollectorByVIllage(Guid villageId) =>
        await mediator.Send(new GetCollectorByVillage(villageId));

    [HttpGet("GetCollectorsByVIllage/{villageId}")]
    public async Task<Result<List<EmployeeLiteDto>>> GetCollectorsByVIllage(Guid villageId) =>
    await mediator.Send(new GetCollectorsByVIllageQuery(villageId));


    [HttpGet("GetCollectorVillagePivot")]
    public async Task<Result<IEnumerable<VillgaesItemsPivot>>> GetPivot() =>
        await mediator.Send(new GetCollectorVillagesPivot());

    [HttpGet("GetCollectorDistribution")]
    public async Task<Result<IEnumerable<EmployeeLiteDto>>> GetCollectorDistribution() =>
        await mediator.Send(new GetCollectorsDistribution());

    [HttpGet("GetCollectorCustomersDistribution/{collectorId}")]
    public async Task<Result<List<CollectorCustomerDistributionDto>>> GetCollectorCustomersDistribution(Guid collectorId) =>
    await mediator.Send(new CollectorCustomersDistributionQuert(collectorId));

    [HttpGet("GetCollectorStatistics/{collectorId}")]
    public async Task<Result<List<CollectorStatisticDto>>> GetStatistics(Guid collectorId) =>
    await mediator.Send(new CollectorStatisticPivot(collectorId));


    [HttpGet("GetCollectorItemsPivot")]
    public async Task<Result<List<CollectorItemsPivot>>> GetCoolectorsItemsPivot() =>
        await mediator.Send(new CollectorItemPivotCommand());

    [HttpGet("GetCollectorsItemsPivot")]
    public async Task<Result<List<CollectorsItemsQuentityDto>>> GetCollectorsItemsPivot() =>
        await mediator.Send(new CollectorsItemsPivotQuery());

    [HttpGet("printVillages")]
    public async Task<Result<List<PrintVillagesCustomersDto>>> ToPrintVillages(List<Guid> villages)
    {
        var rr = await mediator.Send(new PrintVillagesCustomersQuery(villages));
        return rr;
    }


    [HttpPost]
    public async Task<Result<CollectorVillageDto>> AddCollectorVillage(CollectorVillageCreateCommand command)
    {
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        command.CreatedBy = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
        return await mediator.Send(command);
    }

    [HttpPost("default")]
    public async Task<Result<int>> SeedCollectorVillagesDefault(AddAllVillageToDefaultCollectorCommand command) =>
       await mediator.Send(command);

    [HttpPut]
    public async Task<Result<CollectorVillageDto>> UpdateCollectorVillage(CollectorVillageDeleteCommand command)
    {
        if(command.CollectorId == Guid.Empty || command.VillageId == Guid.Empty)
            return await Result<CollectorVillageDto>.FailureAsync("يجب ادخال البيانات كاملة");
        return await mediator.Send(command);
    }
}
