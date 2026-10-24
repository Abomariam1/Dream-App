using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Sales;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.ReturnSales.Queries;

public record ReturnSalesRepresintativeItemsQuery(int RepresintativeId, DateTime FromDate) : IRequest<Result<List<SalesRepresintativesItemsDto>>>;
internal class ReturnSalesRepresintativeItemsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<ReturnSalesRepresintativeItemsQuery, Result<List<SalesRepresintativesItemsDto>>>
{
    public async Task<Result<List<SalesRepresintativesItemsDto>>> Handle(ReturnSalesRepresintativeItemsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            List<SalesRepresintativesItemsDto>? items = unitOfWork.Repository<OrderDetail>().Entities

                .Include(x => x.Item)
                .Include(x => x.Order)
                .ThenInclude(x => x.Employee)
                .Where(x =>
                x.Order.OrderType == OrderType.SellReturns &&
                x.Order.EmployeeId == request.RepresintativeId &&
                x.Order!.OrderDate >= request.FromDate)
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
