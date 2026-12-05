using Dream.Application.DTOs.V1.CustomerInstallments;
using Dream.Application.DTOs.V1.Installments;
using Dream.Application.DTOs.V1.Lite;
using Dream.Application.Features.V1.CustomerInstallments.Queries;
using Dream.Application.Features.V1.InstallmentPayment.Commands.Create;
using Dream.Application.Features.V1.InstallmentPayment.Commands.Delete;
using Dream.Application.Features.V1.InstallmentPayment.Commands.Update;
using Dream.Application.Features.V1.InstallmentPayment.Queries;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Dream.WebApi.Controllers.v1;

[Authorize]
public class InstallmentController(IMediator mediator) : ApiControllerBase
{
    [HttpGet("GetCustomerById/{custId}")]
    public async Task<Result<CustomerInstallmentLiteDto>> GetCustomerById(Guid custId) =>
    await mediator.Send(new GetCustomerInstallmentByIdQuery(custId));


    [HttpGet("GetCustomerByVillage/{villageId}")]
    public async Task<Result<List<CustomerInstallmentDto>>> GetCustomerByVillage(Guid villageId) =>
        await mediator.Send(new CustmerInstallmentByVillageList(villageId));

    [HttpGet("GetByCustomer/{customerId}")]
    public async Task<Result<List<CustomerInstallmentDto>>> GetByCustomer(Guid customerId) =>
        await mediator.Send(new CustmerInstallmentsByCustomer(customerId));

    [HttpGet("GetByPhone/{str}")]
    public async Task<Result<List<CustomerInstallmentDto>>> GetByPhone(string str) =>
        await mediator.Send(new CustomerInstallmentByPhoneQuery(str));

    [HttpGet("GetPaymentsBetweenTwoDays")]
    public async Task<Result<IEnumerable<InstallmentsDetailsDto>>> GetPaymentToCollectorBetweenTwoDays(InstallmentCollectorBetweenTowDayesQuery query) =>
        await mediator.Send(query);

    [HttpGet("GetPaymentsForCollectorBetweenTwoDays")]
    public async Task<Result<IEnumerable<InstallmentsDetailsDto>>> GetPaymentForCollectorBetweenTwoDays(InstallmentForCollectorBetweenTowDayesQuery query) =>
    await mediator.Send(query);


    [HttpGet("GetPaymentsToDay/{CollectorId}")]
    public async Task<Result<List<InstallmentsDetailsDto>>> GetPaymentsToDay(Guid CollectorId) =>
    await mediator.Send(new InstallmentCollectorTodayQuery(CollectorId));


    [HttpGet("GetCustomerPayments/{customerId}")]
    public async Task<Result<List<InstallmentDto>>> GetCustomerPayments(Guid customerId) =>
        await mediator.Send(new InstallmentsByCustomerQuery(customerId));

    [HttpGet]
    [Route("GetDelayedCustomers/{collectorId}")]
    public async Task<Result<List<InstallmentCollectorDelayQuery>>> GetDelayedCustomers(Guid collectorId) =>
        await mediator.Send(new InstallmentCollectorDelayedQuery(collectorId));

    [HttpGet]
    [Route("GetAllDelayed")]
    public async Task<Result<IEnumerable<InstallmentCollectorDelayQuery>>> GetAllDelayed() =>
        await mediator.Send(new AllDelayedInstallmentsQuery());

    [HttpPost]
    public async Task<Result<InstallmentDto>> AddInstallment(InstallmentPaymentCreateCommand command)
    {
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        command.CreatedBy = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
        return await mediator.Send(command);
    }

    [HttpDelete]
    [Route("{id}")]
    public async Task<Result<int>> DeleteInstallment(Guid id) =>
        await mediator.Send(new InstallmentPaymentDeleteCommand(id));

    [HttpPut]
    public async Task<Result<InstallmentDto>> UpdateInstallment(InstallmentPaymentUpdateCommand command)
    {
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        command.UpdatedBy = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
        return await mediator.Send(command);

    }

    [HttpGet("GetDailyCombien")]
    public async Task<Result<List<InstallmentCombiendDto>>> GetDailyCombien(CollectorDailyCombiendQuery query) =>
        await mediator.Send(query);

    [HttpGet("GetMonthlyCombien")]
    public async Task<Result<List<InstallmentCombiendDto>>> GetMonthlyCombien() =>
        await mediator.Send(new CollectorMonthlyCombiendQuery());


    [HttpGet("GetAddedAndFinished")]
    public async Task<Result<List<CollectorAddedAndFinshedItemsDto>>> GetAddedAndFinished() =>
        await mediator.Send(new CollectorsAddedAndFinshedItemsQuery());

}
