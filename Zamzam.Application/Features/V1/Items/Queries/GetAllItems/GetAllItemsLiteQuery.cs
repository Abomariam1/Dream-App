using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Lite;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Items.Queries.GetAllItems;

public record GetAllItemsLiteQuery : IRequest<Result<List<ProductLiteDto>>>;
internal class GetAllItemsLiteQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllItemsLiteQuery, Result<List<ProductLiteDto>>>
{
    public async Task<Result<List<ProductLiteDto>>> Handle(GetAllItemsLiteQuery request, CancellationToken cancellationToken)
    {
        var items = await unitOfWork.Repository<Item>().Entities
        .Where(x => !x.IsDeleted)
        .Select(x => new ProductLiteDto { ItemId = x.Id, ItemName = x.Name, InstallmentValue = x.InstallmentValue })
        .ToListAsync(cancellationToken);
        return items is not null ? await Result<List<ProductLiteDto>>.SuccessAsync(items)
            : await Result<List<ProductLiteDto>>.FailureAsync("فشل في جلب البيانات الاصناف");
    }
}
