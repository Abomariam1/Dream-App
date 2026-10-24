using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Seeding;

public record UpdateCustomerInstallmentLastPayment : IRequest<Result<List<int>>>;

internal class UpdateCustomerInstallmentLastPaymentHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateCustomerInstallmentLastPayment, Result<List<int>>>
{
    public async Task<Result<List<int>>> Handle(UpdateCustomerInstallmentLastPayment request, CancellationToken cancellationToken)
    {
        List<int> total = [];

        var custs = unitOfWork.Repository<InstallmentedSaleOrder>().Entities
            .Include(x => x.Customer)
            .Select(x => new { x.CustomerId, x.OrderDate, x.TotalRemaining, x.InstallmentValue })
            .ToList();

        foreach(var cust in custs)
        {
            var inst = unitOfWork.Repository<CustomerInstallment>().Entities
                .Where(x => x.CustomerId == cust.CustomerId)
                .ToList();
            if(inst == null || inst.Count == 0)
            {
                CustomerInstallment instCustomer = new()
                {
                    CustomerId = cust.CustomerId,
                    Balance = cust.TotalRemaining,
                    InstalmentValue = cust.InstallmentValue,
                    LastPayment = cust.OrderDate,
                    CreatedBy = "Mostafa",
                };

                var updatedInst = await unitOfWork.Repository<CustomerInstallment>().AddAsync(instCustomer);
                total.Add(updatedInst.CustomerId);
            }
        }
        var added = await unitOfWork.Save(cancellationToken);
        return await Result<List<int>>.SuccessAsync(total);
    }
}