using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Dream.Application.Features.V1.FilterCandleF.Command.Create;

public record FilterCandleCreateCommand : IRequest<Result<int>>
{
    [Required]
    public Guid FilterId { get; set; }
    [Required]
    public Guid CandleId { get; set; }

    public Guid UserName { get; set; }
}
internal class FilterCandleCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<FilterCandleCreateCommand, Result<int>>
{
    public async Task<Result<int>> Handle(FilterCandleCreateCommand request, CancellationToken cancellationToken)
    {
        var chk = unitOfWork.Repository<FilterCandle>()
            .GetByName(x => x.CandleId == request.CandleId && x.FilterId == request.FilterId);


        if(chk == null || chk.CandleId == Guid.Empty)
        {
            var item = unitOfWork.Repository<Product>().Entities
                .Include(x => x.ProductCategory)
                .FirstOrDefault(x => x.Id == request.FilterId);

            var candle = unitOfWork.Repository<Candle>().GetById(request.CandleId);


            FilterCandle? toadd = new()
            {
                Id = Guid.CreateVersion7(),
                CandleId = request.CandleId,
                FilterType = item!.ProductCategory!.FilterType,
                FilterId = request.FilterId,
                CreatedBy = request.UserName,
                CreatedDate = DateTime.UtcNow,
                Candle = candle,
                Filter = item,
            };

            var added = await unitOfWork.Repository<FilterCandle>().AddAsync(toadd);
            toadd.AddDomainEvent(new FilterCandleCreatedEvent(toadd));
        } else if(chk.Id != Guid.Empty && chk.IsDeleted)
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

