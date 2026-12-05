using Dream.Application.DTOs.V1.CustomerInstallments;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CustomerInstallments.Queries;

public record InstallmentCollectorBetweenTowDayesQuery(DateTime FromDate, DateTime ToDate) : IRequest<Result<IEnumerable<InstallmentsDetailsDto>>>;

public class InstallmentCollectorBetweenTowDayesQueryHandler(IUnitOfWork unitOfWork) :
    IRequestHandler<InstallmentCollectorBetweenTowDayesQuery, Result<IEnumerable<InstallmentsDetailsDto>>>
{
    public async Task<Result<IEnumerable<InstallmentsDetailsDto>>> Handle(InstallmentCollectorBetweenTowDayesQuery request, CancellationToken cancellationToken)
    {
        IQueryable<InstallmentsDetailsDto>? list = unitOfWork.Repository<Installment>().Entities
            .Include(u => u.ProductInstallment)
            .ThenInclude(c => c!.CustomerInstallment!)
            .ThenInclude(c => c.Customer!)
            .ThenInclude(v => v.Village!)
            .Include(e => e.Employee)
            .Where(i => request.FromDate.Date != request.ToDate.Date ?
            (i.PayedOn.Date >= request.FromDate.Date && i.PayedOn.Date <= request.ToDate.Date) :
            i.PayedOn.Date == request.FromDate.Date)
            .Select(x => new InstallmentsDetailsDto
            {
                InstallmentId = x.Id,
                ProductInstalmentId = x.ProductInstallmentId,
                CustomerName = x.ProductInstallment!.CustomerInstallment!.Customer != null ?
                    x.ProductInstallment.CustomerInstallment.Customer.Name : "لم يتم ايجاد اسم العميل",
                CustomerPhone = x.ProductInstallment!.CustomerInstallment!.Customer != null ?
                    x.ProductInstallment.CustomerInstallment.Customer.Phone1 ?? "" : "لم يتم ايجاد تليفون العميل",
                PayedOn = x.PayedOn,
                Value = x.Value,
                Balance = x.ProductInstallment!.CustomerInstallment!.Balance,
                InstallmentValue = x.ProductInstallment.CustomerInstallment.InstalmentValue,
                Notes = x.Notes,
                EmployeeName = x.Employee!.Name,
                VillageId = x.ProductInstallment!.CustomerInstallment!.Customer != null ?
                    x.ProductInstallment.CustomerInstallment.Customer.VillageId : default,
                VillageName = x.ProductInstallment!.CustomerInstallment!.Customer != null &&
                    x.ProductInstallment.CustomerInstallment.Customer.Village != null ?
                    x.ProductInstallment.CustomerInstallment.Customer.Village.ArabicName : "",
            });
        if(list is null)
            return await Result<IEnumerable<InstallmentsDetailsDto>>.FailureAsync("فشل في احضار البيانات");
        return await Result<IEnumerable<InstallmentsDetailsDto>>.SuccessAsync(list);
    }
}

