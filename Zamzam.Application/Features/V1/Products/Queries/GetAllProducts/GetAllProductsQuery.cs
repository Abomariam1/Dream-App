using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.Products.Queries.GetAllProducts;

public record GetAllProductsQuery : IRequest<Result<List<ProductDTO>>>;
internal class GetAllProductsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllProductsQuery, Result<List<ProductDTO>>>
{
    public async Task<Result<List<ProductDTO>>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var items = unitOfWork.Repository<Product>().Entities
            .Include(x => x.ProductCategory)
            .Where(x => x.IsDeleted != true)
            .ToList().ConvertAll(x => (ProductDTO)x);
        return await Result<List<ProductDTO>>.SuccessAsync(items);
    }
}
