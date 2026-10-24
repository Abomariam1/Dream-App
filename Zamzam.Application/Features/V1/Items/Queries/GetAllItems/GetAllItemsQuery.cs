using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Items.Queries.GetAllItems;

public record GetAllItemsQuery : IRequest<Result<List<ItemDTO>>>;
internal class GetAllItemsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllItemsQuery, Result<List<ItemDTO>>>
{
    public async Task<Result<List<ItemDTO>>> Handle(GetAllItemsQuery request, CancellationToken cancellationToken)
    {
        var items = unitOfWork.Repository<Item>().Entities
            .Include(x => x.ItemCategory)
            .Where(x => x.IsDeleted != true)
            .ToList().ConvertAll(x => (ItemDTO)x);
        return await Result<List<ItemDTO>>.SuccessAsync(items);
    }
}
