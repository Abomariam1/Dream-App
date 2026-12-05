using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.Sales.Queries;

public record GetOrdersByCustomerQuery(Guid CustomerId) : IRequest<Result<List<SaleResponse>>>;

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
        Product? product = new();

        //if(cashResult.Count > 0)
        //    cashResult.ForEach(x => x._orderDetails.ToList()
        //        .ForEach(o => orderDetails.Add((OrderDetailsDto)o)));

        order.ForEach(x => x.OrderDetails.ToList()
            .ForEach(o => orderDetails.Add((OrderDetailsDto)o)));

        orderDetails.ToList().ForEach(i =>
        {
            product = unitOfWork.Repository<Product>().Entities.SingleOrDefault(s => s.Id == i.ProductId);
            i.ProductName = product?.Name;
        });

        return orderDetails.Count > 0 ? await Result<List<SaleResponse>>.SuccessAsync([])
            : await Result<List<SaleResponse>>.FailureAsync("Error");
    }

}
