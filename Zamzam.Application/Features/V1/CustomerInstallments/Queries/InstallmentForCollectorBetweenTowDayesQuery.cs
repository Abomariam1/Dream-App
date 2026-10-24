using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.CustomerInstallments;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CustomerInstallments.Queries;

public record InstallmentForCollectorBetweenTowDayesQuery(int CollectorId, DateTime FromDate, DateTime ToDate)
    : IRequest<Result<IEnumerable<CustomerInstallmentsDetailsDto>>>;

internal class InstallmentForCollectorBetweenTowDayesQueryHandler(IUnitOfWork unitOfWork) :
    IRequestHandler<InstallmentForCollectorBetweenTowDayesQuery, Result<IEnumerable<CustomerInstallmentsDetailsDto>>>
{
    public async Task<Result<IEnumerable<CustomerInstallmentsDetailsDto>>> Handle(InstallmentForCollectorBetweenTowDayesQuery request, CancellationToken cancellationToken)
    {
        var fromDate = request.FromDate.Date;
        var toDateExclusive = request.ToDate.Date.AddDays(1);

        var query = unitOfWork.Repository<Installment>().Entities
            .Include(x => x.CustomerInstallment)
            .Where(i => i.EmployeeId == request.CollectorId
                        && i.PayedOn >= fromDate
                        && i.PayedOn < toDateExclusive)
            .OrderBy(x => x.CreatedDate)
            .Select(x => new CustomerInstallmentsDetailsDto
            {
                InstallmentId = x.Id,
                CustomerInstallmentId = x.CustomerInstallmentId,
                CustomerName = x.CustomerInstallment != null && x.CustomerInstallment.Customer != null ? x.CustomerInstallment.Customer.Name : "لم يتم ايجاد اسم العميل",
                CustomerPhone = x.CustomerInstallment != null && x.CustomerInstallment.Customer != null ? x.CustomerInstallment.Customer.Phone1 ?? "" : "لم يتم ايجاد تليفون العميل",
                PayedOn = x.PayedOn,
                Value = x.Value,
                Balance = x.CustomerInstallment != null ? x.CustomerInstallment.Balance : 0,
                InstallmentValue = x.CustomerInstallment!.InstalmentValue,
                Notes = x.Notes,
                EmployeeName = x.Employee!.Name,
                VillageId = x.CustomerInstallment != null && x.CustomerInstallment.Customer != null ?
                    x.CustomerInstallment.Customer.VillageId : 0,
                VillageName = x.CustomerInstallment != null &&
                    x.CustomerInstallment.Customer != null &&
                    x.CustomerInstallment.Customer.Village != null ?
                    x.CustomerInstallment.Customer.Village.ArabicName : "",
            });

        var list = await query.ToListAsync(cancellationToken);

        if(list is null)
            return await Result<IEnumerable<CustomerInstallmentsDetailsDto>>.FailureAsync("فشل في احضار البيانات");

        return await Result<IEnumerable<CustomerInstallmentsDetailsDto>>.SuccessAsync(list);
    }
}
