using MediatR;
using Dream.Application.DTOs.V2.ProducrCategory;
using Dream.Application.Interfaces.Repositories;
using Dream.Shared;

namespace Dream.Application.Features.V2.Category.Query;

public record GetAllCategoriesQuery : IRequest<Result<List<ProductCategoryDto>>>;

internal class GetAllCategoriesHandler(IZamzamDb context) : IRequestHandler<GetAllCategoriesQuery, Result<List<ProductCategoryDto>>>
{
    public async Task<Result<List<ProductCategoryDto>>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = context.ProductCategories.ToList();
        return await Result<List<ProductCategoryDto>>.SuccessAsync(categories.ConvertAll(x => (ProductCategoryDto)x));
    }
}

