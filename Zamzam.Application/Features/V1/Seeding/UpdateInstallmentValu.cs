using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Seeding;

public record UpdateInstallmentValu : IRequest<Result<int>>;

internal class UpdateInstallmentValuHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateInstallmentValu, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateInstallmentValu request, CancellationToken cancellationToken)
    {
        try
        {
            decimal value = 0;
            int updt = 0;

            List<CustomerInstallment>? Installments = await unitOfWork.Repository<CustomerInstallment>().GetAllAsync();

            foreach(CustomerInstallment installment in Installments)
            {
                var orders = unitOfWork.Repository<InstallmentedSaleOrder>().Entities
                    .Include(x => x.OrderDetails)
                    .Where(x => x.CustomerId == installment.CustomerId).ToList();
                if(orders.Count != 0)
                {
                    value = 0;
                    installment.InstalmentValue = 0;
                    foreach(var order in orders)
                    {
                        order.InstallmentValue = 0;

                        orders.ToList().ForEach(s =>
                        {
                            s.OrderDetails.ToList().ForEach(d =>
                            {
                                if(d.TotalPrice < 1250)
                                    value += 100;
                                else if(d.TotalPrice >= 1250 && d.TotalPrice < 1700)
                                    value += 150;
                                else if(d.TotalPrice >= 1700 && d.TotalPrice < 2000)
                                    value += 200;
                                else if(d.TotalPrice >= 2000 && d.TotalPrice < 4600)
                                    value += 300;
                                else
                                    value += 400;
                            });
                        });
                        installment.InstalmentValue = value;
                        order.InstallmentValue = value;
                        CustomerInstallment? updated = await unitOfWork.Repository<CustomerInstallment>().UpdateAsync(installment);
                        InstallmentedSaleOrder? sale = await unitOfWork.Repository<InstallmentedSaleOrder>().UpdateAsync(order);
                        Console.WriteLine(installment.InstalmentValue.ToString());

                    }

                    updt += await unitOfWork.Save(cancellationToken);
                }
                ;

            }
            return await Result<int>.SuccessAsync(updt);
        } catch(Exception ex)
        {
            Console.WriteLine($"{ex.Message} {Environment.NewLine}{ex.InnerException?.Message}");
            return await Result<int>.FailureAsync();
        }
    }
}

