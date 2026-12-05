using Dream.Application.DTOs.V1.Lite;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.Products.Queries.GetAllProducts;

public record GetAllProductsLiteQuery : IRequest<Result<List<ProductLiteDto>>>;
internal class GetAllProductsLiteQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllProductsLiteQuery, Result<List<ProductLiteDto>>>
{
    public async Task<Result<List<ProductLiteDto>>> Handle(GetAllProductsLiteQuery request, CancellationToken cancellationToken)
    {
        var items = await unitOfWork.Repository<Product>().Entities
        .Where(x => !x.IsDeleted)
        .Select(x => new ProductLiteDto { ProductId = x.Id, ProductName = x.Name, InstallmentValue = x.InstallmentValue })
        .ToListAsync(cancellationToken);
        return items is not null ? await Result<List<ProductLiteDto>>.SuccessAsync(items)
            : await Result<List<ProductLiteDto>>.FailureAsync("فشل في جلب البيانات الاصناف");
    }
}
