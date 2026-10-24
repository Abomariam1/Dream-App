using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Customers;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Sales.Queries;

public record GetOrderdCustomers : IRequest<Result<List<CustomerDto>>>;

internal class GetOrderdCustomersHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetOrderdCustomers, Result<List<CustomerDto>>>
{
    public async Task<Result<List<CustomerDto>>> Handle(GetOrderdCustomers request, CancellationToken cancellationToken)
    {
        var customers = unitOfWork.Repository<SaleOrder>().Entities
            .Include(c => c.Customer)
            .Where(x => !x.IsReturned && !x.IsDeleted)
            .Select(s => s.Customer)
            .Cast<CustomerDto>()
            .ToList();
        if(customers != null)
            return await Result<List<CustomerDto>>.SuccessAsync(customers);
        else
            return await Result<List<CustomerDto>>.FailureAsync("فشل في جلب البيانات");
    }
}
