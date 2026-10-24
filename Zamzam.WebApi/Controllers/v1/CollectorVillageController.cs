using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.DTOs.V1.CustomerInstallments;
using Zamzam.Application.DTOs.V1.Customers;
using Zamzam.Application.DTOs.V1.Lite;
using Zamzam.Application.DTOs.V1.Pivots;
using Zamzam.Application.Features.V1.CollectorVillages.Commands.CreateCommand;
using Zamzam.Application.Features.V1.CollectorVillages.Commands.Delete;
using Zamzam.Application.Features.V1.CollectorVillages.Commands.Seeding;
using Zamzam.Application.Features.V1.CollectorVillages.Queries;
using Zamzam.Application.Features.V1.CustomerInstallments.Queries;
using Zamzam.Shared;

namespace Zamzam.WebApi.Controllers.v1;

[Authorize]
public class CollectorVillageController(IMediator mediator) : ApiControllerBase
{
    [HttpGet("getDefaultList")]
    public async Task<Result<List<CollectorVillageResponse>>> GetDefaultList() =>
        await mediator.Send(new GetDafaultCollectorVillages());

    [HttpGet("getbyCollector/{collectorId}")]
    public async Task<Result<List<CollectorVillageResponse>>> GetByCollectorList(int collectorId) =>
    await mediator.Send(new GetVillagesByCollectorQuery(collectorId));

    [HttpGet("GetCollectorByVIllage/{villageId}")]
    public async Task<Result<CollectorVillageResponse>> GetCollectorByVIllage(int villageId) =>
        await mediator.Send(new GetCollectorByVillage(villageId));

    [HttpGet("GetCollectorsByVIllage/{villageId}")]
    public async Task<Result<List<EmployeeLiteDto>>> GetCollectorsByVIllage(int villageId) =>
    await mediator.Send(new GetCollectorsByVIllageQuery(villageId));


    [HttpGet("GetCollectorVillagePivot")]
    public async Task<Result<IEnumerable<VillgaesItemsPivot>>> GetPivot() =>
        await mediator.Send(new GetCollectorVillagesPivot());

    [HttpGet("GetCollectorDistribution")]
    public async Task<Result<IEnumerable<EmployeeLiteDto>>> GetCollectorDistribution() =>
        await mediator.Send(new GetCollectorsDistribution());

    [HttpGet("GetCollectorCustomersDistribution/{collectorId}")]
    public async Task<Result<List<CollectorCustomerDistributionDto>>> GetCollectorCustomersDistribution(int collectorId) =>
    await mediator.Send(new CollectorCustomersDistributionQuert(collectorId));

    [HttpGet("GetCollectorStatistics/{collectorId}")]
    public async Task<Result<List<CollectorStatisticDto>>> GetStatistics(int collectorId) =>
    await mediator.Send(new CollectorStatisticPivot(collectorId));


    [HttpGet("GetCollectorItemsPivot")]
    public async Task<Result<List<CollectorItemsPivot>>> GetCoolectorsItemsPivot() =>
        await mediator.Send(new CollectorItemPivotCommand());

    [HttpGet("GetCollectorsItemsPivot")]
    public async Task<Result<List<CollectorsItemsQuentityDto>>> GetCollectorsItemsPivot() =>
        await mediator.Send(new CollectorsItemsPivotQuery());

    [HttpGet("printVillages")]
    public async Task<Result<List<PrintVillagesCustomersDto>>> ToPrintVillages(List<int> villages)
    {
        var rr = await mediator.Send(new PrintVillagesCustomersQuery(villages));
        return rr;
    }


    [HttpPost]
    public async Task<Result<CollectorVillageDto>> AddCollectorVillage(CollectorVillageCreateCommand command)
    {
        command.CreatedBy = HttpContext.User.Identity?.Name!;
        return await mediator.Send(command);
    }

    [HttpPost("default")]
    public async Task<Result<int>> SeedCollectorVillagesDefault(AddAllVillageToDefaultCollectorCommand command) =>
       await mediator.Send(command);

    [HttpPut]
    public async Task<Result<CollectorVillageDto>> UpdateCollectorVillage(CollectorVillageDeleteCommand command)
    {
        if(command.CollectorId == 0 || command.VillageId == 0)
            return await Result<CollectorVillageDto>.FailureAsync("يجب ادخال البيانات كاملة");
        return await mediator.Send(command);
    }
}
