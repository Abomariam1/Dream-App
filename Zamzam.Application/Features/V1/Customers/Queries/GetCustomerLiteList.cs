using Dream.Application.DTOs.V1.Customers;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.Customers.Queries;

public record GetCustomerLiteList : IRequest<Result<List<CustomerLiteDto>>>;

internal class GetCustomerLiteListHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCustomerLiteList, Result<List<CustomerLiteDto>>>
{
    public async Task<Result<List<CustomerLiteDto>>> Handle(GetCustomerLiteList request, CancellationToken cancellationToken)
    {
        List<CustomerLiteDto>? customers = [..
            unitOfWork.Repository<CustomerInstallment>().Entities
            .Include(x => x.Customer)
            .Where(x => !(x.IsDeleted || x.IsFinished))
            .Select(x => new CustomerLiteDto(x.CustomerId, x.Customer!.Name))];

        return await Result<List<CustomerLiteDto>>.SuccessAsync(customers);
    }
}

