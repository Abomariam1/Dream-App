using MediatR;
using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V1.Category.Query;

public record GetAllCategories : IRequest<Result<List<ProductCategoryDto>>>;

internal class GetAllCategoriesHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllCategories, Result<List<ProductCategoryDto>>>
{
    public async Task<Result<List<ProductCategoryDto>>> Handle(GetAllCategories request, CancellationToken cancellationToken)
    {
        var categories = unitOfWork.Repository<ProductCategory>().GetAll().ConvertAll(x => (ProductCategoryDto)x);

        return await Result<List<ProductCategoryDto>>.SuccessAsync(categories);
    }
}

