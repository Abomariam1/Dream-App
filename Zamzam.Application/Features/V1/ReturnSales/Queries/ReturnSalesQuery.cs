using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.ReturnSales.Queries;

public record ReturnSalesQuery(Guid RepresintativeId, DateTime FromDate) : IRequest<Result<List<ReturnSalesQueryDto>>>;
internal class ReturnSalesQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<ReturnSalesQuery, Result<List<ReturnSalesQueryDto>>>
{
    public async Task<Result<List<ReturnSalesQueryDto>>> Handle(ReturnSalesQuery request, CancellationToken cancellationToken)
    {
        List<ReturnSalesQueryDto> list = [.. unitOfWork.Repository<ReturnSaleOrder>().Entities
            .Include(x => x.OrderDetails)
            .ThenInclude(x => x.Product)
            .Include(x => x.Customer)
            .ThenInclude(x => x.Village)
            .Include(x => x.Employee)
            .Where(x =>
            x.OrderDate.Date >= request.FromDate 
            //&& x.RecipientId == request.RepresintativeId
            )
            .Join( unitOfWork.Repository<SaleOrder>().Entities.
            Where(x => x.EmployeeId == request.RepresintativeId),
            x => x.ContractId,
            o => o.Id,
            (re,so) => new { re,so.Employee})
            .SelectMany(x => x.re.OrderDetails.Select(od => new ReturnSalesQueryDto
            {
                CustomerId = x.re.CustomerId,
                CustomerName = x.re.Customer != null ?  x.re.Customer.Name:"",
                ResoneForReturn = x.re.ReasonForReturn,
                ReturnDate = x.re.OrderDate,
                RecipientId = x.re.EmployeeId,
                RecipientName = x.re.Employee != null ? x.re.Employee.Name : "",
                RepresentativeId = x.Employee.Id,
                RepresentativeName = x.Employee != null ? x.Employee.Name : "",
                VillageId =x.re.Customer != null ? x.re.Customer.VillageId :Guid.Empty,
                VillageName =x.re.Customer!.Village != null ? x.re.Customer.Village.ArabicName : "",
                ProductId = x.re.OrderDetails.Count>0? od.ProductId:Guid.Empty,
                ProductName =x.re.OrderDetails.Count>0? od.Product!.Name:""
            }))];
        return await Result<List<ReturnSalesQueryDto>>.SuccessAsync(list);
    }
}
