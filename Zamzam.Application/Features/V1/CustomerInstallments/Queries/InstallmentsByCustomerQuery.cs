using Dream.Application.DTOs.V1.Installments;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CustomerInstallments.Queries;

public record InstallmentsByCustomerQuery(Guid ProductInstallmentId) : IRequest<Result<List<InstallmentDto>>>;

internal class InstallmentsByCustomerQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<InstallmentsByCustomerQuery, Result<List<InstallmentDto>>>
{
    public async Task<Result<List<InstallmentDto>>> Handle(InstallmentsByCustomerQuery request, CancellationToken cancellationToken)
    {
        var list = unitOfWork.Repository<Installment>().Entities
            .Include(x => x.Employee)
            .Where(i => i.ProductInstallmentId == request.ProductInstallmentId)
            .Select(x => (InstallmentDto)x)
            .ToList();

        return await Result<List<InstallmentDto>>.SuccessAsync(list);

    }
}

