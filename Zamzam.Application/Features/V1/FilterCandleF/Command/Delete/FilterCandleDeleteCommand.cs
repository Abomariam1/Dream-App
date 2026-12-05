using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Dream.Application.Features.V1.FilterCandleF.Command.Delete;

public record FilterCandleDeleteCommand : IRequest<Result<int>>
{
    [Required]
    public Guid FilterId { get; set; }
    [Required]
    public Guid CandleId { get; set; }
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

