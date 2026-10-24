using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.MaintenanceDetails;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.MaintenanceDetails.Queris;

public record GetCustomerMaintenances(int CustomerId) : IRequest<Result<List<MaintenanceFullDetailsDto>>>;

internal class GetCustomerMaintenancesHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCustomerMaintenances, Result<List<MaintenanceFullDetailsDto>>>
{
    public async Task<Result<List<MaintenanceFullDetailsDto>>> Handle(GetCustomerMaintenances request, CancellationToken cancellationToken)
    {
        var result = unitOfWork.Repository<Maintenance>().Entities
            .Include(x => x.Customer)
            .Include(it => it.Item)
            .Where(x => x.CustomerId == request.CustomerId)
            .Join(unitOfWork.Repository<MaintenanceDetail>().Entities
            .Include(x => x.Candle)
            .Include(x => x.Employee),
            x => x.Id,
            x => x.MaintenanceId,
            (m, d) => new MaintenanceFullDetailsDto
            {
                MaintenanceId = m.Id,
                CustomerId = m.CustomerId,
                CustomerName = m.Customer != null ? m.Customer.Name : "",
                ItemId = m.ItemId,
                ItemName = m.Item != null ? m.Item.Name : "",
                CandleId = d.CandleId,
                CandleName = d.Candle != null ? d.Candle.CandleName : "",
                EmployeeId = d.EmployeeId,
                EmployeeName = d.Employee != null ? d.Employee.Name : "",
                MaintenanceDate = d.MaintenanceDate,
                Price = d.Price,
                Quantity = d.Quantity
            })
            .ToList();

        return await Result<List<MaintenanceFullDetailsDto>>.SuccessAsync(result);

    }
}

