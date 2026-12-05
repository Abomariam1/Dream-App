using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.Suppliers.Queries;

public record GetSupplierByIdQuery(Guid Id) : IRequest<Result<SupplierDto>>;

internal class GetSupplierByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetSupplierByIdQuery, Result<SupplierDto>>
{
    public async Task<Result<SupplierDto>> Handle(GetSupplierByIdQuery request, CancellationToken cancellationToken)
    {
        Supplier? supplier = await unitOfWork.Repository<Supplier>().Entities
            .Where(x => x.Id == request.Id).FirstOrDefaultAsync(cancellationToken: cancellationToken);
        return supplier != null ? await Result<SupplierDto>.SuccessAsync((SupplierDto)supplier)
            : await Result<SupplierDto>.FailureAsync("Error");

    }
}

