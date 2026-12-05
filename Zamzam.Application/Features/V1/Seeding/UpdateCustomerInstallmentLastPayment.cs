using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.Seeding;

public record UpdateCustomerInstallmentLastPayment(Guid UpdatedBy) : IRequest<Result<List<Guid>>>;

internal class UpdateCustomerInstallmentLastPaymentHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateCustomerInstallmentLastPayment, Result<List<Guid>>>
{
    public async Task<Result<List<Guid>>> Handle(UpdateCustomerInstallmentLastPayment request, CancellationToken cancellationToken)
    {
        List<Guid> total = [];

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
                    CreatedBy = request.UpdatedBy,
                };

                var updatedInst = await unitOfWork.Repository<CustomerInstallment>().AddAsync(instCustomer);
                total.Add(updatedInst.CustomerId);
            }
        }
        var added = await unitOfWork.Save(cancellationToken);
        return await Result<List<Guid>>.SuccessAsync(total);
    }
}