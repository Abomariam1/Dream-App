using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Installments;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CustomerInstallments.Queries;

public record InstallmentsByCustomerQuery(int CustomerInstallmentId) : IRequest<Result<List<InstallmentDto>>>;

internal class InstallmentsByCustomerQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<InstallmentsByCustomerQuery, Result<List<InstallmentDto>>>
{
    public async Task<Result<List<InstallmentDto>>> Handle(InstallmentsByCustomerQuery request, CancellationToken cancellationToken)
    {
        var list = unitOfWork.Repository<Installment>().Entities
            .Include(x => x.Employee)
            .Where(i => i.CustomerInstallmentId == request.CustomerInstallmentId)
            .Select(x => (InstallmentDto)x)
            .ToList();

        return await Result<List<InstallmentDto>>.SuccessAsync(list);

    }
}

