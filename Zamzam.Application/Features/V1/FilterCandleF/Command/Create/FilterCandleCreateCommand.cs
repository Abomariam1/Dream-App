using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.FilterCandleF.Command.Create;

public record FilterCandleCreateCommand : IRequest<Result<int>>
{
    [Required]
    public int FilterId { get; set; }
    [Required]
    public int CandleId { get; set; }

    public string UserName { get; set; }
}
internal class FilterCandleCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<FilterCandleCreateCommand, Result<int>>
{
    public async Task<Result<int>> Handle(FilterCandleCreateCommand request, CancellationToken cancellationToken)
    {
        var chk = unitOfWork.Repository<FilterCandle>()
            .GetByName(x => x.CandleId == request.CandleId && x.FilterId == request.FilterId);


        if(chk == null || chk.CandleId == 0)
        {
            var item = unitOfWork.Repository<Item>().Entities
                .Include(x => x.ItemCategory)
                .FirstOrDefault(x => x.Id == request.FilterId);

            var candle = unitOfWork.Repository<Candle>().GetById(request.CandleId);


            FilterCandle? toadd = new()
            {
                EntityId = Guid.CreateVersion7(),
                CandleId = request.CandleId,
                CandleGuid = candle.EntityId,
                FilterType = item!.ItemCategory!.FilterType,
                FilterId = request.FilterId,
                FilterGuid = item.EntityId,
                CreatedBy = request.UserName,
                CreatedDate = DateTime.UtcNow,
                Candle = candle,
                Filter = item,
            };

            var added = await unitOfWork.Repository<FilterCandle>().AddAsync(toadd);
            toadd.AddDomainEvent(new FilterCandleCreatedEvent(toadd));
        } else if(chk.Id > 0 && chk.IsDeleted)
        {
            chk.IsDeleted = false;
            await unitOfWork.Repository<FilterCandle>().UpdateAsync(chk);
        } else
        {
            return await Result<int>.FailureAsync("تم تسجيل الشمعة للفتلر من قبل");
        }

        var count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<int>.SuccessAsync(count) :
            await Result<int>.FailureAsync("فشل في تسجيل الشمعة للفلتر");
    }
}

