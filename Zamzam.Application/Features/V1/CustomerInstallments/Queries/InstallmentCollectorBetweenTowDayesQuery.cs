using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.CustomerInstallments;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CustomerInstallments.Queries;

public record InstallmentCollectorBetweenTowDayesQuery(DateTime FromDate, DateTime ToDate) : IRequest<Result<IEnumerable<CustomerInstallmentsDetailsDto>>>;

public class InstallmentCollectorBetweenTowDayesQueryHandler(IUnitOfWork unitOfWork) :
    IRequestHandler<InstallmentCollectorBetweenTowDayesQuery, Result<IEnumerable<CustomerInstallmentsDetailsDto>>>
{
    public async Task<Result<IEnumerable<CustomerInstallmentsDetailsDto>>> Handle(InstallmentCollectorBetweenTowDayesQuery request, CancellationToken cancellationToken)
    {
        IQueryable<CustomerInstallmentsDetailsDto>? list = unitOfWork.Repository<Installment>().Entities
            .Include(u => u.CustomerInstallment)
            .ThenInclude(c => c!.Customer!)
            .ThenInclude(v => v.Village!)
            .Include(e => e.Employee)
            .Where(i => request.FromDate.Date != request.ToDate.Date ?
            (i.PayedOn.Date >= request.FromDate.Date && i.PayedOn.Date <= request.ToDate.Date) :
            i.PayedOn.Date == request.FromDate.Date)
            .Select(x => new CustomerInstallmentsDetailsDto
            {
                InstallmentId = x.Id,
                CustomerInstallmentId = x.CustomerInstallmentId,
                CustomerName = x.CustomerInstallment!.Customer != null ?
                    x.CustomerInstallment.Customer.Name : "لم يتم ايجاد اسم العميل",
                CustomerPhone = x.CustomerInstallment!.Customer != null ?
                    x.CustomerInstallment.Customer.Phone1 ?? "" : "لم يتم ايجاد تليفون العميل",
                PayedOn = x.PayedOn,
                Value = x.Value,
                Balance = x.CustomerInstallment.Balance,
                Notes = x.Notes,
                EmployeeName = x.Employee!.Name,
                VillageId = x.CustomerInstallment!.Customer != null ?
                    x.CustomerInstallment.Customer.VillageId : default,
                VillageName = x.CustomerInstallment.Customer != null &&
                    x.CustomerInstallment.Customer.Village != null ?
                    x.CustomerInstallment.Customer.Village.ArabicName : "",
            });
        if(list is null)
            return await Result<IEnumerable<CustomerInstallmentsDetailsDto>>.FailureAsync("فشل في احضار البيانات");
        return await Result<IEnumerable<CustomerInstallmentsDetailsDto>>.SuccessAsync(list);
    }
}

