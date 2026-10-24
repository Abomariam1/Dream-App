using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.CustomerInstallments;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CustomerInstallments.Queries;

public record InstallmentCollectorTodayQuery(int CollectorId) : IRequest<Result<List<CustomerInstallmentsDetailsDto>>>;

public class InstallmentCollectorTodayQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<InstallmentCollectorTodayQuery, Result<List<CustomerInstallmentsDetailsDto>>>
{
    public async Task<Result<List<CustomerInstallmentsDetailsDto>>> Handle(InstallmentCollectorTodayQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<Installment>().Entities
            .Include(x => x.CustomerInstallment)
            .ThenInclude(c => c!.Customer)
            .Include(x => x.Employee)
            .Where(i => i.PayedOn.Date == DateTime.Today &&
            i.EmployeeId == request.CollectorId)
            .Select(x => new CustomerInstallmentsDetailsDto
            {
                InstallmentId = x.Id,
                CustomerInstallmentId = x.CustomerInstallmentId,
                CustomerName = x.CustomerInstallment!.Customer != null ? x.CustomerInstallment.Customer.Name : "لم يتم ايجاد اسم العميل",
                CustomerPhone = x.CustomerInstallment!.Customer != null ? x.CustomerInstallment.Customer.Phone1 ?? "" : "لم يتم ايجاد تليفون العميل",
                PayedOn = x.PayedOn,
                Value = x.Value,
                Balance = x.CustomerInstallment.Balance,
                Notes = x.Notes,
                EmployeeName = x.Employee!.Name,
                VillageId = x.CustomerInstallment != null && x.CustomerInstallment.Customer != null ?
                    x.CustomerInstallment.Customer.VillageId : 0,
                VillageName = x.CustomerInstallment != null &&
                    x.CustomerInstallment.Customer != null &&
                    x.CustomerInstallment.Customer.Village != null ?
                    x.CustomerInstallment.Customer.Village.ArabicName : "",
            })
            .ToListAsync(cancellationToken);

        return await Result<List<CustomerInstallmentsDetailsDto>>.SuccessAsync(list);
    }
}

