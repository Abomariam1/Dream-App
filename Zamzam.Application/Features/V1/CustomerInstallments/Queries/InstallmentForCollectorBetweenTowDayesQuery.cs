using Dream.Application.DTOs.V1.CustomerInstallments;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CustomerInstallments.Queries;

public record InstallmentForCollectorBetweenTowDayesQuery(Guid CollectorId, DateTime FromDate, DateTime ToDate)
    : IRequest<Result<IEnumerable<InstallmentsDetailsDto>>>;

internal class InstallmentForCollectorBetweenTowDayesQueryHandler(IUnitOfWork unitOfWork) :
    IRequestHandler<InstallmentForCollectorBetweenTowDayesQuery, Result<IEnumerable<InstallmentsDetailsDto>>>
{
    public async Task<Result<IEnumerable<InstallmentsDetailsDto>>> Handle(InstallmentForCollectorBetweenTowDayesQuery request, CancellationToken cancellationToken)
    {
        var fromDate = request.FromDate.Date;
        var toDateExclusive = request.ToDate.Date.AddDays(1);

        var query = unitOfWork.Repository<Installment>().Entities
            .Include(x => x.ProductInstallment)
            .ThenInclude(c => c!.CustomerInstallment!)
            .ThenInclude(c => c.Customer!)
            .Where(i => i.EmployeeId == request.CollectorId
                        && i.PayedOn >= fromDate
                        && i.PayedOn < toDateExclusive)
            .OrderBy(x => x.CreatedDate)
            .Select(x => new InstallmentsDetailsDto
            {
                InstallmentId = x.Id,
                ProductInstalmentId = x.ProductInstallmentId,
                CustomerName = x.ProductInstallment!.CustomerInstallment!.Customer != null ? x.ProductInstallment.CustomerInstallment.Customer.Name : "لم يتم ايجاد اسم العميل",
                CustomerPhone = x.ProductInstallment!.CustomerInstallment!.Customer != null ? x.ProductInstallment.CustomerInstallment.Customer.Phone1 ?? "" : "لم يتم ايجاد تليفون العميل",
                PayedOn = x.PayedOn,
                Value = x.Value,
                Balance = x.ProductInstallment!.CustomerInstallment!.Balance,
                InstallmentValue = x.ProductInstallment!.CustomerInstallment!.InstalmentValue,
                Notes = x.Notes,
                EmployeeName = x.Employee!.Name,
                VillageId = x.ProductInstallment!.CustomerInstallment!.Customer != null ?
                    x.ProductInstallment.CustomerInstallment.Customer.VillageId : Guid.Empty,
                VillageName = x.ProductInstallment!.CustomerInstallment!.Customer != null &&
                    x.ProductInstallment.CustomerInstallment.Customer.Village != null &&
                    x.ProductInstallment.CustomerInstallment.Customer.Village != null ?
                    x.ProductInstallment.CustomerInstallment.Customer.Village.ArabicName : "",
            });

        var list = await query.ToListAsync(cancellationToken);

        if(list is null)
            return await Result<IEnumerable<InstallmentsDetailsDto>>.FailureAsync("فشل في احضار البيانات");

        return await Result<IEnumerable<InstallmentsDetailsDto>>.SuccessAsync(list);
    }
}
