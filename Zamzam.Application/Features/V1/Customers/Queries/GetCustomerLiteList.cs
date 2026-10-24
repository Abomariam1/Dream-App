using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Customers;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Customers.Queries;

public record GetCustomerLiteList : IRequest<Result<List<CustomerLiteDto>>>;

internal class GetCustomerLiteListHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCustomerLiteList, Result<List<CustomerLiteDto>>>
{
    public async Task<Result<List<CustomerLiteDto>>> Handle(GetCustomerLiteList request, CancellationToken cancellationToken)
    {
        List<CustomerLiteDto>? customers = [..
            unitOfWork.Repository<CustomerInstallment>().Entities
            .Include(x => x.Customer)
            .Select(x => new CustomerLiteDto(x.CustomerId, x.Customer!.Name))];

        return await Result<List<CustomerLiteDto>>.SuccessAsync(customers);
    }
}

