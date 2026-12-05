using Dream.Application.DTOs.V1.CustomerInstallments;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CustomerInstallments.Queries;

public record InstallmentCollectorTodayQuery(Guid CollectorId) : IRequest<Result<List<InstallmentsDetailsDto>>>;

public class InstallmentCollectorTodayQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<InstallmentCollectorTodayQuery, Result<List<InstallmentsDetailsDto>>>
{
    public async Task<Result<List<InstallmentsDetailsDto>>> Handle(InstallmentCollectorTodayQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<Installment>().Entities
            .Include(x => x.ProductInstallment)
            .ThenInclude(c => c!.CustomerInstallment!)
            .ThenInclude(c => c.Customer!)
            .Include(x => x.Employee)
            .Where(i => i.PayedOn.Date == DateTime.Today &&
            i.EmployeeId == request.CollectorId)
            .Select(x => new InstallmentsDetailsDto
            {
                InstallmentId = x.Id,
                ProductInstalmentId = x.ProductInstallmentId,
                CustomerName = x.ProductInstallment!.CustomerInstallment!.Customer != null ? x.ProductInstallment.CustomerInstallment.Customer.Name : "لم يتم ايجاد اسم العميل",
                CustomerPhone = x.ProductInstallment!.CustomerInstallment!.Customer != null ? x.ProductInstallment.CustomerInstallment.Customer.Phone1 ?? "" : "لم يتم ايجاد تليفون العميل",
                PayedOn = x.PayedOn,
                Value = x.Value,
                Balance = x.ProductInstallment!.CustomerInstallment!.Balance,
                Notes = x.Notes,
                EmployeeName = x.Employee!.Name,
                VillageId = x.ProductInstallment!.CustomerInstallment!.Customer != null ?
                    x.ProductInstallment.CustomerInstallment.Customer.VillageId : Guid.Empty,
                VillageName = x.ProductInstallment!.CustomerInstallment!.Customer != null &&
                    x.ProductInstallment.CustomerInstallment.Customer.Village != null ?
                    x.ProductInstallment.CustomerInstallment.Customer.Village.ArabicName : "",
            })
            .ToListAsync(cancellationToken);

        return await Result<List<InstallmentsDetailsDto>>.SuccessAsync(list);
    }
}

