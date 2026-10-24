using MediatR;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Category.Query;

public record GetAllCategories : IRequest<Result<List<ItemCategoryDto>>>;

internal class GetAllCategoriesHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllCategories, Result<List<ItemCategoryDto>>>
{
    public async Task<Result<List<ItemCategoryDto>>> Handle(GetAllCategories request, CancellationToken cancellationToken)
    {
        var categories = unitOfWork.Repository<ItemCategory>().GetAll().ConvertAll(x => (ItemCategoryDto)x);

        return await Result<List<ItemCategoryDto>>.SuccessAsync(categories);
    }
}

