using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Customers;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Customers.Queries;

public record GetCustomersContainsNameQuery(string Name) : IRequest<Result<List<CustomerQuery>>>;
internal class GetCustomersContainsNameQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCustomersContainsNameQuery, Result<List<CustomerQuery>>>
{
    public async Task<Result<List<CustomerQuery>>> Handle(GetCustomersContainsNameQuery request, CancellationToken cancellationToken)
    {
        ;
        List<CustomerQuery>? customers = [.. unitOfWork.Repository<Customer>().Entities
            .Include(x => x.Village)
            .Where(x => x.Name.Contains(request.Name))
            .Select(x => new CustomerQuery
            {
                CustomerId = x.Id,
                CustomerName = x.Name,
                Phone = $"{x.Phone1},{x.Phone2}",
                Address = $"{x.Address1} - {x.Address2}",
                NationalCardId = x.NationalCardId,
                Notes = x.Notes ?? "",
                IsBlackList = x.IsBlackList,
                IsProplem = x.IsProplem,
                VillageName = x.Village!.ArabicName ?? ""
            })];
        return await Result<List<CustomerQuery>>.SuccessAsync(customers);
    }
}

