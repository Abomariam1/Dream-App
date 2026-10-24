using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Candles;
using Zamzam.Application.DTOs.V1.Maintenances;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Maintainences.Queries.Common;

public record GetMaintenanceItemsQuery(int CustomerId) : IRequest<Result<List<MaintenanceItemDto>>>;

internal class GetMaintenanceItemsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetMaintenanceItemsQuery, Result<List<MaintenanceItemDto>>>
{
    public async Task<Result<List<MaintenanceItemDto>>> Handle(GetMaintenanceItemsQuery request, CancellationToken cancellationToken)
    {
        var items = unitOfWork.Repository<Maintenance>().Entities
            .Include(x => x.Item)
            .ThenInclude(x => x!.ItemCategory)
            .Include(x => x.Item)
            .ThenInclude(x => x!.FilterCandels)
            .Where(x => x.CustomerId == request.CustomerId)
            .Join(unitOfWork.Repository<FilterCandle>().Entities
            .Include(x => x.Candle),
            x => x.ItemId,
            x => x.FilterId,
            (it, fc) => new
            {
                MaintenanceId = it.Id,
                ItemId = it.Item!.Id,
                ItemName = it.Item.Name,
                CategoryId = it.Item.ItemCategoryId,
                it.Item.ItemCategory!.CategoryName,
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
                ItemId = x.Key.ItemId,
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

