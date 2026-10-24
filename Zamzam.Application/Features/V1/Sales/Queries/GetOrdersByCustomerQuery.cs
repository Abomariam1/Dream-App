using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Sales.Queries;

public record GetOrdersByCustomerQuery(int CustomerId) : IRequest<Result<List<SaleResponse>>>;

internal class GetOrdersByCustomerQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetOrdersByCustomerQuery, Result<List<SaleResponse>>>
{
    public async Task<Result<List<SaleResponse>>> Handle(GetOrdersByCustomerQuery query, CancellationToken cancellationToken)
    {
        List<SaleOrder>? order = [.. unitOfWork.Repository<SaleOrder>().Entities
            .Include(o => o.OrderDetails)
            .Where(x => x.CustomerId == query.CustomerId && !x.IsReturned)];
        List<SaleResponse> result = [];

        if(order.Count > 0)
        {
            foreach(var or in order)
            {
                if(or.InvoiceType == InvoiceType.Installment)
                {

                }
            }

        }

        List<OrderDetailsDto> orderDetails = [];
        Item? product = new();

        //if(cashResult.Count > 0)
        //    cashResult.ForEach(x => x._orderDetails.ToList()
        //        .ForEach(o => orderDetails.Add((OrderDetailsDto)o)));

        order.ForEach(x => x.OrderDetails.ToList()
            .ForEach(o => orderDetails.Add((OrderDetailsDto)o)));

        orderDetails.ToList().ForEach(i =>
        {
            product = unitOfWork.Repository<Item>().Entities.SingleOrDefault(s => s.Id == i.ItemId);
            i.ItemName = product?.Name;
        });

        return orderDetails.Count > 0 ? await Result<List<SaleResponse>>.SuccessAsync([])
            : await Result<List<SaleResponse>>.FailureAsync("Error");
    }

}
