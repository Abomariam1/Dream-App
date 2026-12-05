using Dream.Application.DTOs.V1.MaintenanceDetails;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.MaintenanceDetails.Queris;

public record GetCustomerMaintenances(Guid CustomerId) : IRequest<Result<List<MaintenanceFullDetailsDto>>>;

internal class GetCustomerMaintenancesHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCustomerMaintenances, Result<List<MaintenanceFullDetailsDto>>>
{
    public async Task<Result<List<MaintenanceFullDetailsDto>>> Handle(GetCustomerMaintenances request, CancellationToken cancellationToken)
    {
        var result = unitOfWork.Repository<Maintenance>().Entities
            .Include(x => x.Customer)
            .Include(it => it.Product)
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
                ProductId = m.ProductId,
                ProductName = m.Product != null ? m.Product.Name : "",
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

