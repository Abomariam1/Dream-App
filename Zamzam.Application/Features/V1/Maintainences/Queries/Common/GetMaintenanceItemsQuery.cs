using Dream.Application.DTOs.V1.Candles;
using Dream.Application.DTOs.V1.Maintenances;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.Maintainences.Queries.Common;

public record GetMaintenanceItemsQuery(Guid CustomerId) : IRequest<Result<List<MaintenanceItemDto>>>;

internal class GetMaintenanceItemsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetMaintenanceItemsQuery, Result<List<MaintenanceItemDto>>>
{
    public async Task<Result<List<MaintenanceItemDto>>> Handle(GetMaintenanceItemsQuery request, CancellationToken cancellationToken)
    {
        var items = unitOfWork.Repository<Maintenance>().Entities
            .Include(x => x.Product)
            .ThenInclude(x => x!.ProductCategory)
            .Include(x => x.Product)
            .ThenInclude(x => x!.FilterCandels)
            .Where(x => x.CustomerId == request.CustomerId)
            .Join(unitOfWork.Repository<FilterCandle>().Entities
            .Include(x => x.Candle),
            x => x.ProductId,
            x => x.FilterId,
            (it, fc) => new
            {
                MaintenanceId = it.Id,
                ItemId = it.Product!.Id,
                ItemName = it.Product!.Name,
                CategoryId = it.Product!.ProductCategoryId,
                it.Product!.ProductCategory!.CategoryName,
                fc
            })
            .GroupBy(x => new
            {
                x.MaintenanceId,
                x.ItemId,
                x.ItemName,
                x.CategoryId,
                x.CategoryName,
            })
            .Select(x => new MaintenanceItemDto
            {
                MaintenanceId = x.Key.MaintenanceId,
                ProductId = x.Key.ItemId,
                ItemName = x.Key.ItemName,
                CategoryId = x.Key.CategoryId,
                CategoryName = x.Key.CategoryName,
                Candles = x.Select(f => new CandleLiteDto
                {
                    CandleId = f.fc.CandleId,
                    CandleName = f.fc.Candle!.CandleName
                }).ToList()
            })
            .ToList();

        return await Result<List<MaintenanceItemDto>>.SuccessAsync(items);

    }
}

