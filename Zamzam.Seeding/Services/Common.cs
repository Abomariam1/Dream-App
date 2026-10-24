using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.DTOs.V1.Customers;
using Zamzam.Application.DTOs.V1.Lite;
using Zamzam.Application.DTOs.V1.Sales;
using Zamzam.Application.Features.V1.Customers.Queries;
using Zamzam.Application.Features.V1.Employees.Queries;
using Zamzam.Application.Features.V1.Items.Queries.GetAllItems;
using Zamzam.Application.Features.V1.Master.Commands.Create;
using Zamzam.Application.Features.V1.Sales.Queries;
using Zamzam.Application.Features.V1.Slaves.Commands.Create;
using Zamzam.Application.Features.V1.Villages.Queries.GetAllVillages;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.EF.Context;
using Zamzam.Shared;

namespace Zamzam.Seeding.Services;

public class Common(IMediator mediator, IUnitOfWork unitOfWork, ApplicationDbContext context, ZamzamDbContext zamzamDb)
{
    public List<VillageDto> GetAllVillages()
    {
        Result<List<VillageDto>>? villages = mediator.Send(new GetAllVillagesQuery()).GetAwaiter().GetResult();
        if(villages.Succeeded)
            return villages.Data;
        return [];
    }

    public List<EmployeeLiteDto> GetEmployees()
    {
        Result<List<EmployeeLiteDto>>? employees = mediator.Send(new GetAllEmployeesLite()).GetAwaiter().GetResult();
        if(employees.Succeeded)
            return employees.Data;
        return [];
    }

    public List<ItemDTO> GetItems()
    {
        Result<List<ItemDTO>>? items = mediator.Send(new GetAllItemsQuery()).GetAwaiter().GetResult();
        if(items.Succeeded)
            return items.Data;
        return [];
    }

    public List<CustomerInstallmentDto> GetInstallmentOrders()
    {
        Result<List<CustomerInstallmentDto>>? result = mediator.Send(new GetAllInstallmentSaleOrdersQuery()).GetAwaiter().GetResult();
        return result.Data;
    }

    public List<CustomerLiteDto> GetCustomerLite()
    {
        Result<List<CustomerLiteDto>>? customerList = mediator.Send(new GetCustomerLiteList()).GetAwaiter().GetResult();
        return customerList.Succeeded ? customerList.Data : [];

    }


    public async Task AddToMasterTable()
    {
        for(int i = 21; i < 31; i++)
        {
            var master = await mediator.Send(new MasterCreateCommand($"Master {i}"));
        }
    }

    public async Task AddToSlaveTable()
    {
        List<MasterTable>? masters = await unitOfWork.Repository<MasterTable>().GetAllAsync();

        foreach(var master in masters)
        {
            var slave = await mediator.Send(new SlaveCreateCommand($"Slave {master.Id}", master.EntityId, master.Id));
        }

    }

    public async Task GenerateGuidKey()
    {
        var table = await unitOfWork.Repository<Department>().GetAllAsync();

        table.ForEach(row =>
        {
            row.EntityId = Guid.CreateVersion7();
            row.UpdatedDate = DateTime.Now;
            var result = unitOfWork.Repository<Department>().Update(row);
            Console.WriteLine(result is not null
                ? $"Row {result.EntityId} is updated"
                : $"Row ID {row.Id} is not saved");
        });
        var count = await unitOfWork.Save(new CancellationToken());
    }
    public async Task GenerateGuidKeyContext()
    {
        // Perform a set-based update and await it.
        var rowsUpdated = await context.Set<Village>()
            .ExecuteUpdateAsync(s =>
            {
                s.SetProperty(c => c.EntityId, c => Guid.CreateVersion7());
                s.SetProperty(c => c.UpdatedDate, c => DateTime.Now);
            }, new CancellationToken());

        Console.WriteLine($"{rowsUpdated} Entity rows updated");
    }

    public async Task ModifyGuidKeys()
    {
        // Perform a set-based update and await it.
        var rowsUpdated = await context.Set<SaleOrder>()
            .ExecuteUpdateAsync(s => s.SetProperty(
                v => v.CustomerGuid,
                v => context.Set<Customer>()
                          .Where(c => c.Id == v.CustomerId)
                          .Select(g => g.EntityId)
                          .FirstOrDefault()));

        Console.WriteLine($"{rowsUpdated} Entity rows updated");
    }

    public async Task ModifyOrderIdToCustmerInstallments()
    {
        var rowsUpdated = await context.Set<CustomerInstallment>()
                .ExecuteUpdateAsync(s => s.SetProperty(
    v => v.OrderID,
    v => context.Set<InstallmentedSaleOrder>()
                .Where(c => c.CustomerId == v.CustomerId)
                .Select(g => g.EntityId)
                .FirstOrDefault()));
        Console.WriteLine($"{rowsUpdated} Entity rows updated");
    }
}