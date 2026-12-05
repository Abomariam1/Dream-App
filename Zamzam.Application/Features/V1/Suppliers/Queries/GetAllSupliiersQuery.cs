using MediatR;
using Microsoft.EntityFrameworkCore;
using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V1.Suppliers.Queries;

public record GetAllSupliiersQuery : IRequest<Result<List<SupplierDto>>>;

internal class GetAllSupliiersQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllSupliiersQuery, Result<List<SupplierDto>>>
{
    public async Task<Result<List<SupplierDto>>> Handle(GetAllSupliiersQuery request, CancellationToken cancellationToken)
    {
        List<Supplier>? list = await unitOfWork.Repository<Supplier>().Entities
            .Where(x => x.IsDeleted == false)
            .ToListAsync(cancellationToken: cancellationToken);
        List<SupplierDto>? result = list.ConvertAll(c => (SupplierDto)c);
        return result != null ? await Result<List<SupplierDto>>.SuccessAsync(result)
            : await Result<List<SupplierDto>>.FailureAsync("Error");
    }
}
