using MediatR;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Sales.Queries;

public record GetOrdersBetweenTwoDatesQuery : IRequest<Result<List<CustomSaleOrderDto>>>
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

internal class GetOrdersBetweenTwoDatesQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetOrdersBetweenTwoDatesQuery, Result<List<CustomSaleOrderDto>>>
{
    public async Task<Result<List<CustomSaleOrderDto>>> Handle(GetOrdersBetweenTwoDatesQuery request, CancellationToken cancellationToken)
    {
        List<CustomSaleOrderDto>? query = [.. unitOfWork.Repository<SaleOrder>().Entities
            .Where(x => x.OrderDate > request.FromDate && x.OrderDate <= request.ToDate)
            .OrderBy(x => x.Customer.Village.City.ArabicName)
            .ThenBy(x => x.Customer.Village.ArabicName)
            .Select(x => new CustomSaleOrderDto
            {
                CustomerName = x.Customer.Name,
                Phone = $"{x.Customer.Phone1} - {x.Customer.Phone2}",
                Address = $"{x.Customer.Address1} - {x.Customer.Address2}",
                Areas = $"{x.Customer.Village.ArabicName},{x.Customer.Village.City.ArabicName},{x.Customer.Village.City.Governorate.ArabicName}",
                OrderDate = x.OrderDate,
                Payed = x.TotalPayed,
                Remanning = x.TotalRemaining
            })];
        return query is not null ? await Result<List<CustomSaleOrderDto>>.SuccessAsync(query)
            : await Result<List<CustomSaleOrderDto>>.FailureAsync("خطاء في تحضير فواتير الشراء");
    }

}
