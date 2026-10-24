using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.ReturnSales.Queries;

public record ReturnSalesQuery(int RepresintativeId, DateTime FromDate) : IRequest<Result<List<ReturnSalesQueryDto>>>;
internal class ReturnSalesQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<ReturnSalesQuery, Result<List<ReturnSalesQueryDto>>>
{
    public async Task<Result<List<ReturnSalesQueryDto>>> Handle(ReturnSalesQuery request, CancellationToken cancellationToken)
    {
        List<ReturnSalesQueryDto> list = [.. unitOfWork.Repository<ReturnSaleOrder>().Entities
            .Include(x => x.OrderDetails)
            .ThenInclude(x => x.Item)
            .Include(x => x.Customer)
            .ThenInclude(x => x.Village)
            .Include(x => x.Employee)
            .Where(x =>
            x.OrderDate.Date >= request.FromDate &&
            x.EmployeeId == request.RepresintativeId)
            .Select(x => new ReturnSalesQueryDto
            {
                CustomerId = x.CustomerId,
                CustomerName = x.Customer != null ?  x.Customer.Name:"",
                ResoneForReturn = x.ReasonForReturn,
                ReturnDate = x.OrderDate,
                EmployeeId = x.EmployeeId,
                EmployeeName = x.Employee != null ? x.Employee.Name : "",
                VillageId =x.Customer != null ? x.Customer.VillageId :0,
                VillageName =x.Customer!.Village != null ? x.Customer.Village.ArabicName : "",
                ItemId = x.OrderDetails.Count>0? x.OrderDetails.FirstOrDefault()!.ItemId:0,
                ItemName =x.OrderDetails.Count>0? x.OrderDetails.FirstOrDefault()!.Item!.Name:""
            })];
        return await Result<List<ReturnSalesQueryDto>>.SuccessAsync(list);
    }
}
