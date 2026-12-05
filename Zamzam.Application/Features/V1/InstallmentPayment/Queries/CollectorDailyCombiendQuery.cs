using MediatR;
using Microsoft.EntityFrameworkCore;
using Dream.Application.DTOs.V1.Installments;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V1.InstallmentPayment.Queries;

public record CollectorDailyCombiendQuery(DateTime From, DateTime To) : IRequest<Result<List<InstallmentCombiendDto>>>;

internal class CollectorDailyCombiendQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<CollectorDailyCombiendQuery, Result<List<InstallmentCombiendDto>>>
{
    public async Task<Result<List<InstallmentCombiendDto>>> Handle(CollectorDailyCombiendQuery request, CancellationToken cancellationToken)
    {
        List<InstallmentCombiendDto>? all = [.. unitOfWork.Repository<Installment>().Entities
             .Include(e => e.Employee)
             .Where(d => d.PayedOn.Date >= request.From.Date && d.PayedOn.Date <= request.To.Date)
             .GroupBy(e => e.Employee!.Name)
             .Select(s => new InstallmentCombiendDto
             {
                 CollectorName = s.Key,
                 Total = s.Sum(c => c.Value)
             })];


        return all != null ? await Result<List<InstallmentCombiendDto>>.SuccessAsync(all)
            : await Result<List<InstallmentCombiendDto>>.FailureAsync("فشل في جلب البيانات");
    }
}

