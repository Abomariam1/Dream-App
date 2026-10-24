using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Installments;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.InstallmentPayment.Queries;

public record DelayedQuery : IRequest<Result<List<CustomerDelayed>>>;

internal class DelayedQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<DelayedQuery, Result<List<CustomerDelayed>>>
{
    public async Task<Result<List<CustomerDelayed>>> Handle(DelayedQuery request, CancellationToken cancellationToken)
    {
        var currentDate = DateTime.Now;
        var lastPaymentDate = new DateTime(currentDate.AddMonths(-1).Year, currentDate.AddMonths(-1).Month, 20);
        var installments = unitOfWork.Repository<CustomerInstallment>().Entities
            .Include(cust => cust.Customer)
            .ThenInclude(cust => cust!.Village)
            .Include(cust => cust.Installments)
            .Where(cust => cust.Balance > 0)
            .Where(cust => cust.LastPayment < lastPaymentDate);
        var sales = installments.Join(unitOfWork.Repository<InstallmentedSaleOrder>().Entities
            .Include(sale => sale.OrderDetails)
            .ThenInclude(sale => sale.Item)
            .Include(sale => sale.Employee)
            .Where(x => x.OrderDate < lastPaymentDate)

            , cust => cust.CustomerId,
            sale => sale.CustomerId,
            (cust, sale) => new
            { cust, sale });
        return await Result<List<CustomerDelayed>>.SuccessAsync();
    }
}
