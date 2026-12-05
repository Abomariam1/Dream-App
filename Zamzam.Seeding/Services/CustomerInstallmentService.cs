using Dream.Application.DTOs.V1.Sales;
using Dream.Application.Features.V1.CustomerInstallments.Commands.Create;
using Dream.Application.Features.V1.Seeding;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Seeding.Services;

public class CustomerInstallmentService(IMediator mediator, IUnitOfWork unitOfWork, Common common)
{
    public bool IsInstalled()
    {
        bool succeeded = false;
        List<CustomerInstallmentDto>? orders = common.GetInstallmentOrders();
        orders.ForEach(o =>
        {
            Result<CustomerInstallmentDto>? saved = mediator.Send(new CreateCustomerInstallmentCommand(o.CustomerId, o.Balance, o.InstalmentValue, GetUserIdFromClaims()))
            .GetAwaiter().GetResult();
            Console.WriteLine($"Customer Id => {o.CustomerId} ({o.Balance})");
            succeeded = saved.Succeeded;
            if(!succeeded)
                return;
        });
        return succeeded;
    }


    public void updatedCustomerBalance()
    {
        decimal balance = 0;
        decimal totalRemaining = 0;
        decimal totalPayed = 0;

        var customers = unitOfWork.Repository<CustomerInstallment>().Entities
            .Include(c => c.ProductInstallments);
        foreach(var customer in customers)
        {
            var orders = unitOfWork.Repository<InstallmentedSaleOrder>().Entities
                .Where(o => o.CustomerId == customer.CustomerId);
            balance = totalRemaining = 0;

            foreach(var order in orders)
            {
                totalRemaining += order.TotalRemaining;
            }
            var HasRows = customer.ProductInstallments.Any();
            if(HasRows)
            {
                totalPayed = customer.ProductInstallments.Sum(p => p.InstalmentValue);
                balance = totalRemaining - totalPayed;
                customer.Balance = balance;
                var updated = unitOfWork.Repository<CustomerInstallment>().Update(customer);
                int done = unitOfWork.Save(new CancellationToken()).GetAwaiter().GetResult();
                if(done > 0)
                    Console.WriteLine("Updated");
            }
        }
    }
    public void updatedCustomerLastPayed()
    {
        var result = unitOfWork.Repository<CustomerInstallment>().Entities
            .Where(x => x.LastPayment < new DateTime(2020, 1, 1));
        foreach(var cust in result)
        {
            var sales = unitOfWork.Repository<InstallmentedSaleOrder>().Entities
                .FirstOrDefault(x => x.CustomerId == cust.CustomerId);
            cust.LastPayment = sales.OrderDate;
            var updated = unitOfWork.Repository<CustomerInstallment>().Update(cust);
            int done = unitOfWork.Save(new CancellationToken()).GetAwaiter().GetResult();

        }
    }

    public async Task<bool> UpdateCustomerInstallment()
    {
        Result<int>? result = await mediator.Send(new UpdateInstallmentValu());

        return result.Succeeded;

    }
    public async Task<Result<List<Guid>>> UpdateCustomerInstallmentLastPayment()
    {
        Result<List<Guid>>? result = await mediator.Send(new UpdateCustomerInstallmentLastPayment(GetUserIdFromClaims()));
        if(!File.Exists("CustomerInstallments.txt"))
            File.Create("CustomerInstallments.txt");
        var insts = result.Data;
        foreach(var inst in insts)
        {
            var cust = unitOfWork.Repository<Customer>().Entities
                 .Include(x => x.Village)
                 .FirstOrDefault(x => x.Id == inst);

            File.AppendAllText("CustomerInstallments.txt", $"{cust.Id} -- {cust.Name} -- {cust.Village.ArabicName}\n");
        }

        return result;

    }

    private Guid GetUserIdFromClaims()
    {
        return Guid.Parse("00000000-0000-0000-0000-000000000001");
    }


}

