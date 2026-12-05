using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.Purchases.Queries;

public record GetPurchaseByIdQuery(int invId) : IRequest<Result<PurchaseDto>>;

internal class GetPurchaseByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetPurchaseByIdQuery, Result<PurchaseDto>>
{
    public async Task<Result<PurchaseDto>> Handle(GetPurchaseByIdQuery request, CancellationToken cancellationToken)
    {
        PurchaseOrder? result = unitOfWork.Repository<PurchaseOrder>().Entities
            .Where(x => x.IsDeleted == false)
            .Include(x => x.OrderDetails)
            .FirstOrDefault(d => d.InvoiceNumber == request.invId);

        result?.OrderDetails.ToList().ForEach(x =>
        x.Product = unitOfWork.Repository<Product>().Entities
        .SingleOrDefault(s => s.Id == x.ProductId));
        if(result == null)
            return await Result<PurchaseDto>.FailureAsync("لم يتم ايجاد الفاتورة");
        PurchaseDto dto = (PurchaseDto)result;
        return await Result<PurchaseDto>.SuccessAsync(dto);
    }
}
