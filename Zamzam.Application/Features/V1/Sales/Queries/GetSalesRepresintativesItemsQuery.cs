using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Zamzam.Application.DTOs.V1.Sales;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Sales.Queries;

public record GetSalesRepresintativesItemsQuery(int EmployeeId, DateTime FromDate, DateTime ToDate) : IRequest<Result<List<SalesRepresintativesItemsDto>>>;
public class GetSalesRepresintativesItemsQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetSalesRepresintativesItemsQuery, Result<List<SalesRepresintativesItemsDto>>>
{
    public async Task<Result<List<SalesRepresintativesItemsDto>>> Handle(GetSalesRepresintativesItemsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var items = unitOfWork.Repository<OrderDetail>().Entities
                .Include(x => x.Item)
                .Include(x => x.Order)
                .ThenInclude(x => x.Employee)
                .Where(x => x.Order.OrderType == OrderType.Sell && x.Order.EmployeeId == request.EmployeeId)
                .Where(x => x.Order!.OrderDate >= request.FromDate && x.Order.OrderDate <= request.ToDate)
                .GroupBy(g => g.Item.Name)
                .Select(fg => new SalesRepresintativesItemsDto
                {
                    ItemName = fg.Key,
                    ItemCount = fg.Sum(s => s.Quantity)
                })
                .ToList();



            return items is not null ? await Result<List<SalesRepresintativesItemsDto>>.SuccessAsync(items) :
                await Result<List<SalesRepresintativesItemsDto>>.FailureAsync("لم يتم العثور على بيانات");
        } catch(Exception ex)
        {
            return await Result<List<SalesRepresintativesItemsDto>>.FailureAsync(ex.Message);
        }

    }
}

