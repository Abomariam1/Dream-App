using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Installments;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.InstallmentPayment.Queries;

public record CollectorMonthlyCombiendQuery : IRequest<Result<List<InstallmentCombiendDto>>>;
public class CollectorMonthlyCombiendQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<CollectorMonthlyCombiendQuery, Result<List<InstallmentCombiendDto>>>
{
    public async Task<Result<List<InstallmentCombiendDto>>> Handle(CollectorMonthlyCombiendQuery request, CancellationToken cancellationToken)
    {
        DateTime curent = DateTime.UtcNow;

        var all = unitOfWork.Repository<Installment>().Entities
             .Include(e => e.Employee)
             .Where(d => d.PayedOn >= new DateTime(curent.Year, curent.Month, 1))
             .GroupBy(e => e.Employee!.Name)
             .Select(s => new InstallmentCombiendDto
             {
                 CollectorName = s.Key,
                 Total = s.Sum(c => c.Value)
             }).ToList();


        return all != null ? await Result<List<InstallmentCombiendDto>>.SuccessAsync(all)
            : await Result<List<InstallmentCombiendDto>>.FailureAsync("فشل في جلب البيانات");

    }
}

