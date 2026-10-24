using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Installments;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.InstallmentPayment.Queries;

public record CollectorsAddedAndFinshedItemsQuery : IRequest<Result<List<CollectorAddedAndFinshedItemsDto>>>;

internal class CollectorsAddedAndFinshedItemsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<CollectorsAddedAndFinshedItemsQuery, Result<List<CollectorAddedAndFinshedItemsDto>>>
{
    private readonly DateTime _current = DateTime.Now;
    public async Task<Result<List<CollectorAddedAndFinshedItemsDto>>> Handle(CollectorsAddedAndFinshedItemsQuery request, CancellationToken cancellationToken)
    {

        DateTime toDate = DateTime.Now;
        DateTime fromDate = DateTime.Now;
        fromDate = new(_current.AddMonths(-1).Year, _current.AddMonths(-1).Month, 20);
        toDate = new(_current.Year, _current.Month, 20);
        var collectorVillage = unitOfWork.Repository<CollectorVillage>().Entities
            .Include(x => x.Employee);

        var oldCustomers = collectorVillage.Join(
            unitOfWork.Repository<CustomerInstallment>().Entities
                .Include(x => x.Customer)
                .Where(x => x.LastPayment > fromDate && x.LastPayment <= toDate && x.Balance <= 0),
            cv => cv.VillageId,
            ci => ci.Customer.VillageId,
            (cv, ci) => new { cv, ci })
            .GroupBy(grp => new
            {
                grp.cv.CollectorId,
                EmployeeName = grp.cv.Employee.Name
            })
            .Select(nc => new CollectorAddedAndFinshedItemsDto
            {
                EmployeeId = nc.Key.CollectorId,
                EmployeeName = nc.Key.EmployeeName,
                FinishedItemsInstallmentValue = nc.Sum(add => add.ci.InstalmentValue)
            }).DefaultIfEmpty();



        var newCustomers = collectorVillage.Join(
            unitOfWork.Repository<InstallmentedSaleOrder>().Entities
                .Include(x => x.OrderDetails)
                .Include(x => x.Customer)
                .Where(x => x.OrderDate > fromDate && x.OrderDate <= toDate && !x.IsReturned),
            v => v.VillageId,
            newcust => newcust.Customer.VillageId,
            (cv, iso) => new { cv, iso })
            .GroupBy(grp => new
            {
                grp.cv.CollectorId,
                EmployeeName = grp.cv.Employee.Name
            })
            .Select(nc => new CollectorAddedAndFinshedItemsDto
            {
                EmployeeId = nc.Key.CollectorId,
                EmployeeName = nc.Key.EmployeeName,
                AddedItemsCount = nc.Sum(add => add.iso.OrderDetails.Count() > 0 ? add.iso.OrderDetails.Sum(od => od.Quantity) : 0),
                AddedItemsInstallmentValue = nc.Sum(add => add.iso.InstallmentValue),
            }).DefaultIfEmpty();

        var result = oldCustomers.Join(
            newCustomers,
            oc => oc.EmployeeId,
            nc => nc.EmployeeId,
            (oc, nc) => new CollectorAddedAndFinshedItemsDto
            {
                EmployeeName = nc.EmployeeName,
                AddedItemsCount = nc.AddedItemsCount,
                AddedItemsInstallmentValue = nc.AddedItemsInstallmentValue,
                FinishedItemsInstallmentValue = oc.FinishedItemsInstallmentValue
            })
            .ToList();

        return await Result<List<CollectorAddedAndFinshedItemsDto>>.SuccessAsync(result);
    }
}
