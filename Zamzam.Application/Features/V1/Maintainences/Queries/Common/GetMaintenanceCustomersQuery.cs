using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Customers;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Maintainences.Queries.Common;

public record GetMaintenanceCustomersQuery(int VillageId) : IRequest<Result<List<CustomerLiteDto>>>;

public class GetMaintenanceCustomersQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetMaintenanceCustomersQuery, Result<List<CustomerLiteDto>>>
{
    public async Task<Result<List<CustomerLiteDto>>> Handle(GetMaintenanceCustomersQuery request, CancellationToken cancellationToken)
    {
        var customer = unitOfWork.Repository<Maintenance>().Entities
            .Include(x => x.Customer)
            .Where(x => x.Customer!.VillageId == request.VillageId)
            .Select(x => new CustomerLiteDto(x.CustomerId, x.Customer!.Name))
            .ToList();

        return await Result<List<CustomerLiteDto>>.SuccessAsync(customer);
    }
}

