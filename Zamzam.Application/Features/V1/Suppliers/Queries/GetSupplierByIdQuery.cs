using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Suppliers.Queries;

public record GetSupplierByIdQuery(int Id) : IRequest<Result<SupplierDto>>;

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

