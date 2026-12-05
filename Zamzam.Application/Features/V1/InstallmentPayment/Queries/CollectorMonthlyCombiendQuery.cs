using MediatR;
using Microsoft.EntityFrameworkCore;
using Dream.Application.DTOs.V1.Installments;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V1.InstallmentPayment.Queries;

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

