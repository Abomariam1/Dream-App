using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Dream.Application.DTOs.V1.DashBoard;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V1.DashBoard;

public record GetTop10ProductsQuery() : IRequest<Result<List<Top10ProductsDto>>>;

internal class GetTop10ProductsQueryHandler(IUnitOfWork unitOfWork, ILogger<GetTop10ProductsQueryHandler> logger) : IRequestHandler<GetTop10ProductsQuery, Result<List<Top10ProductsDto>>>
{
    public async Task<Result<List<Top10ProductsDto>>> Handle(GetTop10ProductsQuery request, CancellationToken cancellationToken)
    {
        DateTime current = DateTime.Now;
        DateTime from = new(current.Year, 1, 1);
        List<Top10ProductsDto>? top10 = unitOfWork.Repository<SaleOrder>().Entities
            .Include(x => x.OrderDetails)
            .Where(x => x.OrderDate >= from)
            .SelectMany(x => x.OrderDetails)
            .GroupBy(x => x.ProductId)
            .Select(g => new Top10ProductsDto
            {
                ProductName = g.First().Product!.Name,
                QuantitySold = g.Sum(x => x.Quantity)
            })
            .OrderByDescending(x => x.QuantitySold)
            .Take(10)
            .ToList();
        return await Result<List<Top10ProductsDto>>.SuccessAsync(top10);
    }
}
