using MediatR;
using Zamzam.Application.DTOs.V1.Sales;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Sales.Queries;

public record GetAllInstallmentSaleOrdersQuery : IRequest<Result<List<CustomerInstallmentDto>>>;

internal class GetAllInstallmentSaleOrdersQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetAllInstallmentSaleOrdersQuery, Result<List<CustomerInstallmentDto>>>
{
    public async Task<Result<List<CustomerInstallmentDto>>> Handle(GetAllInstallmentSaleOrdersQuery request, CancellationToken cancellationToken)
    {
        var installmentOrders = await unitOfWork.Repository<InstallmentedSaleOrder>().GetAllAsync();
        var installmentOrdersList = new List<CustomerInstallmentDto>();

        return await Result<List<CustomerInstallmentDto>>.SuccessAsync(installmentOrdersList);
    }
}

