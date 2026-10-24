using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamzam.Application.DTOs.V1.CustomerInstallments;
using Zamzam.Application.DTOs.V1.Installments;
using Zamzam.Application.DTOs.V1.Lite;
using Zamzam.Application.Features.V1.CustomerInstallments.Queries;
using Zamzam.Application.Features.V1.InstallmentPayment.Commands.Create;
using Zamzam.Application.Features.V1.InstallmentPayment.Commands.Delete;
using Zamzam.Application.Features.V1.InstallmentPayment.Commands.Update;
using Zamzam.Application.Features.V1.InstallmentPayment.Queries;
using Zamzam.Shared;

namespace Zamzam.WebApi.Controllers.v1;

[Authorize]
public class InstallmentController(IMediator mediator) : ApiControllerBase
{
    [HttpGet("GetCustomerById/{custId}")]
    public async Task<Result<CustomerInstallmentLiteDto>> GetCustomerById(int custId) =>
    await mediator.Send(new GetCustomerInstallmentByIdQuery(custId));


    [HttpGet("GetCustomerByVillage/{villageId}")]
    public async Task<Result<List<CustomerInstallmentDto>>> GetCustomerByVillage(int villageId) =>
        await mediator.Send(new CustmerInstallmentByVillageList(villageId));

    [HttpGet("GetByCustomer/{customerId}")]
    public async Task<Result<List<CustomerInstallmentDto>>> GetByCustomer(int customerId) =>
        await mediator.Send(new CustmerInstallmentsByCustomer(customerId));

    [HttpGet("GetByPhone/{str}")]
    public async Task<Result<List<CustomerInstallmentDto>>> GetByPhone(string str) =>
        await mediator.Send(new CustomerInstallmentByPhoneQuery(str));

    [HttpGet("GetPaymentsBetweenTwoDays")]
    public async Task<Result<IEnumerable<CustomerInstallmentsDetailsDto>>> GetPaymentToCollectorBetweenTwoDays(InstallmentCollectorBetweenTowDayesQuery query) =>
        await mediator.Send(query);

    [HttpGet("GetPaymentsForCollectorBetweenTwoDays")]
    public async Task<Result<IEnumerable<CustomerInstallmentsDetailsDto>>> GetPaymentForCollectorBetweenTwoDays(InstallmentForCollectorBetweenTowDayesQuery query) =>
    await mediator.Send(query);


    [HttpGet("GetPaymentsToDay/{CollectorId}")]
    public async Task<Result<List<CustomerInstallmentsDetailsDto>>> GetPaymentsToDay(int CollectorId) =>
    await mediator.Send(new InstallmentCollectorTodayQuery(CollectorId));


    [HttpGet("GetCustomerPayments/{customerId}")]
    public async Task<Result<List<InstallmentDto>>> GetCustomerPayments(int customerId) =>
        await mediator.Send(new InstallmentsByCustomerQuery(customerId));

    [HttpGet]
    [Route("GetDelayedCustomers/{collectorId}")]
    public async Task<Result<List<InstallmentCollectorDelayQuery>>> GetDelayedCustomers(int collectorId) =>
        await mediator.Send(new InstallmentCollectorDelayedQuery(collectorId));

    [HttpGet]
    [Route("GetAllDelayed")]
    public async Task<Result<IEnumerable<InstallmentCollectorDelayQuery>>> GetAllDelayed() =>
        await mediator.Send(new AllDelayedInstallmentsQuery());

    [HttpPost]
    public async Task<Result<InstallmentDto>> AddInstallment(InstallmentPaymentCreateCommand command)
    {
        command.CreatedBy = HttpContext.User.Identity?.Name ?? "Anonymous";
        return await mediator.Send(command);
    }

    [HttpDelete]
    [Route("{id}")]
    public async Task<Result<int>> DeleteInstallment(int id) =>
        await mediator.Send(new InstallmentPaymentDeleteCommand(id));

    [HttpPut]
    public async Task<Result<InstallmentDto>> UpdateInstallment(InstallmentPaymentUpdateCommand command)
    {
        command.UpdatedBy = HttpContext.User.Identity?.Name ?? "anonymouse";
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
