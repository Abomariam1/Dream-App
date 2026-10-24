using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Lite;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CustomerInstallments.Queries;

public record GetCustomerInstallmentByIdQuery(int CustId) : IRequest<Result<CustomerInstallmentLiteDto>>;

internal class GetCustomerInstallmentByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCustomerInstallmentByIdQuery, Result<CustomerInstallmentLiteDto>>
{
    public async Task<Result<CustomerInstallmentLiteDto>> Handle(GetCustomerInstallmentByIdQuery request, CancellationToken cancellationToken)
    {
        CustomerInstallmentLiteDto? custInstall = await unitOfWork.Repository<CustomerInstallment>().Entities
            .Include(x => x.Customer)
            .ThenInclude(x => x!.Village)
            .ThenInclude(x => x!.City)
            .Where(x => x.CustomerId == request.CustId)
            .Select(x => new CustomerInstallmentLiteDto
            {
                CustomerName = x.Customer!.Name,
                Villagename = x.Customer.Village!.ArabicName,
                CityName = x.Customer.Village.City!.ArabicName,
                Balance = x.Balance,
            }).FirstOrDefaultAsync(cancellationToken);

        if(custInstall == null)
            return await Result<CustomerInstallmentLiteDto>.FailureAsync("لم يتم ايجاد العميل");
        return await Result<CustomerInstallmentLiteDto>.SuccessAsync(custInstall);

    }
}
