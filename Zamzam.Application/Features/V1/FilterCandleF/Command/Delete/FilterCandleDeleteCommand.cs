using MediatR;
using System.ComponentModel.DataAnnotations;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.FilterCandleF.Command.Delete;

public record FilterCandleDeleteCommand : IRequest<Result<int>>
{
    [Required]
    public int FilterId { get; set; }
    [Required]
    public int CandleId { get; set; }
}

internal class FilterCandleDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<FilterCandleDeleteCommand, Result<int>>
{
    public async Task<Result<int>> Handle(FilterCandleDeleteCommand request, CancellationToken cancellationToken)
    {
        FilterCandle? toDelete = unitOfWork.Repository<FilterCandle>().Entities
            .Where(x => x.FilterId == request.FilterId)
            .FirstOrDefault(x => x.CandleId == request.CandleId);

        if(toDelete == null)
            return await Result<int>.FailureAsync("لم يتم ايجاد الشمعة المرتبطة بالفلتر");
        var deleted = unitOfWork.Repository<FilterCandle>().HardDelete(toDelete);
        toDelete.AddDomainEvent(new FilterCandleDeletedEvent(toDelete));
        int count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<int>.SuccessAsync(count) :
            await Result<int>.FailureAsync(count);
    }
}

