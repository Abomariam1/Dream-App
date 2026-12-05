using Dream.Application.DTOs.V1.Installments;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.InstallmentPayment.Queries;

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
            .Include(cust => cust.ProductInstallments)
            .ThenInclude(prod => prod.Installments)
            .Where(cust => cust.Balance > 0)
            .Where(cust => cust.LastPayment < lastPaymentDate);
        var sales = installments.Join(unitOfWork.Repository<InstallmentedSaleOrder>().Entities
            .Include(sale => sale.OrderDetails)
            .ThenInclude(sale => sale.Product)
            .Include(sale => sale.Employee)
            .Where(x => x.OrderDate < lastPaymentDate)

            , cust => cust.CustomerId,
            sale => sale.CustomerId,
            (cust, sale) => new
            { cust, sale });
        return await Result<List<CustomerDelayed>>.SuccessAsync();
    }
}
